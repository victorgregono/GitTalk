# ????? Guia de Desenvolvimento - GitTalk

## Ambiente de Desenvolvimento

### Requisitos

- Visual Studio 2025+ ou VS Code + C# Dev Kit
- .NET 10 SDK
- Git 2.30+
- (Opcional) Docker para testes isolados

### Configuração do Ambiente

```bash
# Clone o projeto
git clone <repo-url>
cd GitTalk

# Restore packages
dotnet restore

# Build
dotnet build

# Run
dotnet run --project GitTalk/GitTalk.csproj
```

## Estrutura de Desenvolvimento

### 1. Adicionando Novos Comandos Git

#### Passo 1: Atualizar Interface

```csharp
// GitTalk/Services/Interfaces/IGitService.cs
public interface IGitService
{
    // ...existing methods...
    
    Task<GitOperationResult> NovaOperacaoAsync(string parametro);
}
```

#### Passo 2: Implementar Serviço

```csharp
// GitTalk/Services/GitService.cs
public async Task<GitOperationResult> NovaOperacaoAsync(string parametro)
{
    try
    {
        _logger.LogInformation("Executando nova operação com {Parametro}", parametro);
        
        using var repo = OpenRepository(parametro);
        
        // Sua lógica usando LibGit2Sharp
        // Ex: var result = repo.SomeOperation();
        
        return GitOperationResult.CreateSuccess(
            "Operação completada com sucesso",
            "Detalhes adicionais");
    }
    catch (Exception ex)
    {
        _logger.LogError(ex, "Falha ao executar operação");
        return GitOperationResult.CreateFailure(
            "Falha na operação", 
            ex.Message);
    }
}
```

#### Passo 3: Registrar no MCP Server

```csharp
// GitTalk/MCP/GitMcpServer.cs

private void RegisterTools()
{
    // ...existing tools...
    
    AddTool(
        "git_nova_operacao",
        "Descrição clara da operação",
        new
        {
            type = "object",
            properties = new
            {
                parametro = new
                {
                    type = "string",
                    description = "Descrição do parâmetro"
                }
            },
            required = new[] { "parametro" }
        },
        ExecuteNovaOperacaoAsync);
}

private async Task<object> ExecuteNovaOperacaoAsync(IDictionary<string, object?> args)
{
    var parametro = args["parametro"]?.ToString() 
        ?? throw new ArgumentException("parametro is required");
    
    var result = await _gitService.NovaOperacaoAsync(parametro);
    return FormatResult(result);
}
```

### 2. Adicionando Novos Modelos

```csharp
// GitTalk/Models/NovoModelo.cs
namespace GitTalk.Models;

public sealed record NovoModelo
{
    public string Propriedade1 { get; init; } = string.Empty;
    public int Propriedade2 { get; init; }
    public bool Propriedade3 { get; init; }
    
    // Factory methods se necessário
    public static NovoModelo Create(string prop1, int prop2)
    {
        return new NovoModelo
        {
            Propriedade1 = prop1,
            Propriedade2 = prop2,
            Propriedade3 = true
        };
    }
}
```

### 3. Adicionando Exceções Customizadas

```csharp
// GitTalk/Exceptions/GitExceptions.cs
public class NovaExcecao : GitOperationException
{
    public NovaExcecao(string message) : base(message)
    {
    }

    public NovaExcecao(string message, Exception innerException) 
        : base(message, innerException)
    {
    }
}
```

## Padrões de Código

### Nomenclatura

```csharp
// Classes: PascalCase
public class GitService { }

// Interfaces: I + PascalCase
public interface IGitService { }

// Métodos: PascalCase + Async suffix
public async Task<Result> GetDataAsync() { }

// Parâmetros e variáveis locais: camelCase
public void Method(string userName) 
{
    var localVar = userName;
}

// Constantes: PascalCase
private const int DefaultTimeout = 30;

// Campos privados: _camelCase
private readonly ILogger _logger;
```

### Async/Await

```csharp
// ? Correto
public async Task<GitOperationResult> CommitAsync(string message)
{
    using var repo = OpenRepository(path);
    var result = repo.Commit(message);
    return await Task.FromResult(GitOperationResult.CreateSuccess(...));
}

// ? Evitar
public async Task<GitOperationResult> CommitAsync(string message)
{
    // Sem await, não use async
    return Task.FromResult(result);
}

// ? Melhor
public Task<GitOperationResult> CommitAsync(string message)
{
    using var repo = OpenRepository(path);
    var result = repo.Commit(message);
    return Task.FromResult(GitOperationResult.CreateSuccess(...));
}
```

### Logging

```csharp
// ? Correto - Structured logging
_logger.LogInformation("Cloning repository from {Url} to {Path}", url, path);
_logger.LogError(ex, "Failed to commit in {Path}", path);

// ? Evitar - String interpolation
_logger.LogInformation($"Cloning repository from {url} to {path}");
```

### Error Handling

```csharp
// ? Padrão do projeto
public Task<GitOperationResult> OperationAsync(string param)
{
    try
    {
        // Operação
        return Task.FromResult(GitOperationResult.CreateSuccess(...));
    }
    catch (SpecificException ex)
    {
        _logger.LogError(ex, "Context with {Param}", param);
        return Task.FromResult(GitOperationResult.CreateFailure(...));
    }
    catch (Exception ex)
    {
        _logger.LogError(ex, "Unexpected error");
        return Task.FromResult(GitOperationResult.CreateFailure(...));
    }
}

// ? Não propague exceções não tratadas para o MCP Server
```

### Null Safety

```csharp
// ? Use nullable annotations
public Task<GitOperationResult> Method(string? optionalParam)
{
    var value = optionalParam ?? "default";
}

// ? Null-coalescing assignment
string? value = null;
value ??= "default";

// ? Pattern matching
if (obj is string str && !string.IsNullOrEmpty(str))
{
    // Use str
}
```

### Resource Management

```csharp
// ? Using declaration (.NET 8+)
using var repo = OpenRepository(path);
// Automaticamente disposed no final do scope

// ? Using statement
using (var repo = OpenRepository(path))
{
    // Operations
} // Disposed aqui

// ? Evitar - Não fechar recursos
var repo = OpenRepository(path);
// ...operações
// Vazamento de recursos!
```

## Debugging

### Debug Local

```bash
# Visual Studio: F5
# VS Code: Debug > Start Debugging

# Manual com breakpoints
dotnet run --project GitTalk/GitTalk.csproj
```

### Debug MCP Protocol

Adicione logs temporários:

```csharp
_logger.LogDebug("Request: {Request}", JsonSerializer.Serialize(request));
_logger.LogDebug("Response: {Response}", JsonSerializer.Serialize(response));
```

### Debug LibGit2Sharp

```csharp
// Habilite logs detalhados
GlobalSettings.LogConfiguration = new LogConfiguration
{
    Level = LogLevel.Debug,
    Handler = (level, message) => _logger.LogDebug("[LibGit2] {Message}", message)
};
```

## Testes

### Estrutura de Testes (Futura)

```
GitTalk.Tests/
??? Unit/
?   ??? Services/
?   ?   ??? GitServiceTests.cs
?   ??? MCP/
?       ??? GitMcpServerTests.cs
??? Integration/
?   ??? EndToEndTests.cs
??? Fixtures/
    ??? TestRepositories/
```

### Exemplo de Teste Unitário

```csharp
using Xunit;
using Moq;

public class GitServiceTests
{
    [Fact]
    public async Task InitializeRepository_ValidPath_ReturnsSuccess()
    {
        // Arrange
        var loggerMock = new Mock<ILogger<GitService>>();
        var service = new GitService(loggerMock.Object);
        var testPath = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString());
        
        // Act
        var result = await service.InitializeRepositoryAsync(testPath);
        
        // Assert
        Assert.True(result.Success);
        Assert.Contains("initialized successfully", result.Message);
        
        // Cleanup
        Directory.Delete(testPath, true);
    }
}
```

## Performance

### Profiling

```bash
# Executar com profiler
dotnet run --project GitTalk/GitTalk.csproj --configuration Release

# Usar ferramentas como:
# - dotnet-trace
# - dotnet-counters
# - Visual Studio Profiler
```

### Otimizações

```csharp
// ? Use StringComparison explicitamente
if (mode.Equals("soft", StringComparison.OrdinalIgnoreCase))

// ? Reutilize objetos quando possível
private static readonly JsonSerializerOptions JsonOptions = new()
{
    PropertyNamingPolicy = JsonNamingPolicy.CamelCase
};

// ? Use Span<T> para operações em memória (quando aplicável)
ReadOnlySpan<char> span = stackalloc char[256];
```

## Git Workflow

### Branches

```
main              - Versão de produção
??? develop       - Desenvolvimento ativo
    ??? feature/* - Novas features
    ??? fix/*     - Bug fixes
    ??? refactor/* - Refatorações
```

### Commits

Siga Conventional Commits:

```bash
feat: adiciona comando git_tag
fix: corrige erro ao abrir repositório inválido
docs: atualiza README com novos exemplos
refactor: melhora estrutura do GitMcpServer
test: adiciona testes para GitService
chore: atualiza dependências
```

### Pull Requests

Template:

```markdown
## Descrição
Breve descrição da mudança

## Tipo de mudança
- [ ] Bug fix
- [ ] Nova feature
- [ ] Breaking change
- [ ] Documentação

## Checklist
- [ ] Código segue os padrões do projeto
- [ ] Testes adicionados/atualizados
- [ ] Documentação atualizada
- [ ] Build passa sem erros
```

## Documentação

### XML Documentation

```csharp
/// <summary>
/// Initializes a new Git repository at the specified path.
/// </summary>
/// <param name="path">The path where the repository will be created.</param>
/// <returns>A task representing the async operation with the result.</returns>
/// <exception cref="ArgumentNullException">Thrown when path is null.</exception>
/// <exception cref="GitOperationException">Thrown when initialization fails.</exception>
public async Task<GitOperationResult> InitializeRepositoryAsync(string path)
{
    // Implementation
}
```

## CI/CD (Futuro)

### GitHub Actions Example

```yaml
name: Build and Test

on: [push, pull_request]

jobs:
  build:
    runs-on: ubuntu-latest
    steps:
      - uses: actions/checkout@v4
      - name: Setup .NET
        uses: actions/setup-dotnet@v3
        with:
          dotnet-version: '10.0.x'
      - name: Restore
        run: dotnet restore
      - name: Build
        run: dotnet build --no-restore
      - name: Test
        run: dotnet test --no-build
```

## Recursos Úteis

### Documentação

- [LibGit2Sharp](https://github.com/libgit2/libgit2sharp/wiki)
- [MCP Protocol](https://modelcontextprotocol.io/)
- [.NET 10](https://docs.microsoft.com/dotnet/)

### Ferramentas

- [.NET CLI](https://docs.microsoft.com/dotnet/core/tools/)
- [Git](https://git-scm.com/doc)
- [Visual Studio](https://visualstudio.microsoft.com/)

## Suporte

- ?? Leia a [Arquitetura](ARCHITECTURE.md)
- ?? Veja [Exemplos](EXAMPLES.md)
- ?? Consulte [Quick Start](QUICKSTART.md)
- ?? Reporte issues no GitHub

---

**Happy Coding! ??**

