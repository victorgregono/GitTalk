using System;
using System.Diagnostics;
using System.IO;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;

namespace GitTalk.Tools;

internal static class McpTester
{
    private sealed record McpRequest(
        string jsonrpc,
        int id,
        string method,
        object? @params = null
    );

    public static async Task Main(string[] args)
    {
        Console.WriteLine("=== GitTalk MCP Server Tester ===\n");

        var testRepositoryPath = args.Length > 0
            ? args[0]
            : Path.Combine(Path.GetTempPath(), "test-git-repo");

        Console.WriteLine($"Test repository path: {testRepositoryPath}\n");

        var serverProcess = await StartServerAsync();

        try
        {
            await TestInitialize(serverProcess);
            await TestInitRepository(serverProcess, testRepositoryPath);
            await TestGetStatus(serverProcess, testRepositoryPath);
            await TestListTools(serverProcess);

            Console.WriteLine("\n? Todos os testes passaram!");
        }
        finally
        {
            if (!serverProcess.HasExited)
            {
                try { serverProcess.Kill(entireProcessTree: true); } catch { /* ignore */ }
            }

            serverProcess.Dispose();

            if (Directory.Exists(testRepositoryPath))
            {
                Directory.Delete(testRepositoryPath, true);
            }
        }
    }

    private static async Task<Process> StartServerAsync()
    {
        // Primeiro, faz o build do projeto para garantir que temos o DLL atualizado
        Console.WriteLine("[tester] Building servidor...");
        
        var projectRoot = Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "..", "..", ".."));
        Console.WriteLine($"[tester] Project root: {projectRoot}");
        
        var buildProcess = Process.Start(new ProcessStartInfo
        {
            FileName = "dotnet",
            Arguments = "build --configuration Release",
            WorkingDirectory = projectRoot,
            UseShellExecute = false,
            RedirectStandardOutput = true,
            RedirectStandardError = true,
            CreateNoWindow = true
        });

        if (buildProcess != null)
        {
            await buildProcess.WaitForExitAsync();
            if (buildProcess.ExitCode != 0)
            {
                var stderr = await buildProcess.StandardError.ReadToEndAsync();
                throw new InvalidOperationException($"Falha ao compilar o projeto. ExitCode={buildProcess.ExitCode}\n{stderr}");
            }
        }

        Console.WriteLine("[tester] Build concluído com sucesso");

        // Localiza o DLL compilado - está no diretório do projeto GitTalk
        var dllPath = Path.Combine(projectRoot, "bin", "Release", "net10.0", "GitTalk.dll");
        
        Console.WriteLine($"[tester] Procurando DLL em: {dllPath}");

        if (!File.Exists(dllPath))
        {
            // Tenta o caminho Debug se Release não existir
            dllPath = Path.Combine(projectRoot, "bin", "Debug", "net10.0", "GitTalk.dll");
            Console.WriteLine($"[tester] Tentando caminho Debug: {dllPath}");
            
            if (!File.Exists(dllPath))
            {
                throw new FileNotFoundException($"DLL do servidor não encontrado. Tentou:\n" +
                    $"  Release: {Path.Combine(projectRoot, "bin", "Release", "net10.0", "GitTalk.dll")}\n" +
                    $"  Debug: {dllPath}");
            }
        }

        Console.WriteLine($"[tester] Iniciando servidor de: {dllPath}");

        var serverProcess = new Process
        {
            StartInfo = new ProcessStartInfo
            {
                FileName = "dotnet",
                Arguments = $"\"{dllPath}\" --server",
                UseShellExecute = false,
                RedirectStandardInput = true,
                RedirectStandardOutput = true,
                RedirectStandardError = true,
                CreateNoWindow = true
            },
            EnableRaisingEvents = true
        };

        // Captura saída de erro para diagnóstico
        serverProcess.ErrorDataReceived += (s, e) =>
        {
            if (!string.IsNullOrEmpty(e.Data))
            {
                Console.Error.WriteLine("[server-err] " + e.Data);
            }
        };

        serverProcess.Start();
        serverProcess.BeginErrorReadLine();

        // Aguarda o servidor iniciar
        await Task.Delay(2000);

        if (serverProcess.HasExited)
        {
            throw new InvalidOperationException($"Servidor não inicializou. ExitCode={serverProcess.ExitCode}");
        }

        serverProcess.StandardInput.AutoFlush = true;

        Console.WriteLine("[tester] Servidor iniciado com sucesso\n");

        return serverProcess;
    }

    private static async Task<string> SendRequest(Process process, McpRequest request)
    {
        if (process == null) throw new ArgumentNullException(nameof(process));
        if (process.HasExited)
            throw new InvalidOperationException($"Processo não está disponível. ExitCode={process.ExitCode}");

        var json = JsonSerializer.Serialize(request, new JsonSerializerOptions
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase
        });

        Console.WriteLine($"[tester] Enviando: {json}");

        try
        {
            await process.StandardInput.WriteLineAsync(json);

            // Aguarda resposta com timeout
            using var cts = new CancellationTokenSource(TimeSpan.FromSeconds(10));
            var response = await process.StandardOutput.ReadLineAsync(cts.Token);
            
            if (string.IsNullOrEmpty(response))
            {
                if (process.HasExited)
                    throw new IOException($"Processo encerrou-se. ExitCode={process.ExitCode}");
                throw new IOException("Nenhuma resposta recebida do servidor");
            }

            Console.WriteLine($"[tester] Recebido: {response}");
            return response;
        }
        catch (OperationCanceledException)
        {
            if (process.HasExited)
                throw new TimeoutException($"Processo encerrou-se durante a requisição. ExitCode={process.ExitCode}");
            throw new TimeoutException("Timeout aguardando resposta do servidor MCP.");
        }
        catch (IOException ex)
        {
            throw new IOException($"Falha na comunicação com o processo. HasExited={process.HasExited}", ex);
        }
    }

    private static async Task TestInitialize(Process process)
    {
        Console.WriteLine("?? Teste 1: Initialize");

        var request = new McpRequest(
            jsonrpc: "2.0",
            id: 1,
            method: "initialize",
            @params: new { protocolVersion = "2024-11-05" }
        );

        var response = await SendRequest(process, request);
        Console.WriteLine($"? Initialize: {response}\n");
    }

    private static async Task TestInitRepository(Process process, string path)
    {
        Console.WriteLine("?? Teste 2: Init Repository");

        var request = new McpRequest(
            jsonrpc: "2.0",
            id: 2,
            method: "tools/call",
            @params: new
            {
                name = "git_init",
                arguments = new { path }
            }
        );

        var response = await SendRequest(process, request);
        Console.WriteLine($"? Init Repository: {response}\n");
    }

    private static async Task TestGetStatus(Process process, string path)
    {
        Console.WriteLine("?? Teste 3: Get Status");

        var request = new McpRequest(
            jsonrpc: "2.0",
            id: 3,
            method: "tools/call",
            @params: new
            {
                name = "git_status",
                arguments = new { repositoryPath = path }
            }
        );

        var response = await SendRequest(process, request);
        Console.WriteLine($"? Get Status: {response}\n");
    }

    private static async Task TestListTools(Process process)
    {
        Console.WriteLine("?? Teste 4: List Tools");

        var request = new McpRequest(
            jsonrpc: "2.0",
            id: 4,
            method: "tools/list"
        );

        var response = await SendRequest(process, request);
        Console.WriteLine($"? List Tools: {response}\n");
    }
}
