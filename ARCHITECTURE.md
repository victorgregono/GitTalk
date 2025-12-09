# ??? Arquitetura do GitTalk MCP Server

## Visão Geral

GitTalk é um servidor MCP (Model Context Protocol) implementado em C# 14 / .NET 10 que permite executar comandos Git através de linguagem natural. O projeto segue princípios SOLID e práticas modernas de desenvolvimento.

## Estrutura do Projeto

```
GitTalk/
??? Models/                      # Modelos de dados (Records)
?   ??? GitOperationResult.cs    # Resultado de operações Git
?   ??? GitStatusInfo.cs         # Informações de status
?   ??? CommitInfo.cs            # Informações de commit
?   ??? BranchInfo.cs            # Informações de branch
??? Services/
?   ??? Interfaces/
?   ?   ??? IGitService.cs       # Contrato do serviço Git
?   ??? GitService.cs            # Implementação com LibGit2Sharp
??? MCP/
?   ??? GitMcpServer.cs          # Servidor MCP com protocolo stdio
??? Exceptions/
?   ??? GitExceptions.cs         # Exceções customizadas
??? Program.cs                   # Entry point com DI
??? appsettings.json             # Configurações
??? GitTalk.csproj               # Arquivo do projeto
```

## Camadas da Aplicação

### 1. Models Layer

**Responsabilidade**: Definir contratos de dados imutáveis

```csharp
public sealed record GitOperationResult
{
    public bool Success { get; init; }
    public string Message { get; init; } = string.Empty;
    public string? Details { get; init; }
    public Dictionary<string, object>? Metadata { get; init; }
}
```

**Características**:
- ? Immutability com `record`
- ? Nullable reference types
- ? Init-only properties
- ? Factory methods para criação consistente

### 2. Services Layer

**Responsabilidade**: Lógica de negócio e integração com LibGit2Sharp

#### Interface (`IGitService`)

```csharp
public interface IGitService
{
    Task<GitOperationResult> InitializeRepositoryAsync(string path);
    Task<GitOperationResult> CloneRepositoryAsync(string url, string localPath, string? branch = null);
    Task<GitStatusInfo> GetStatusAsync(string repositoryPath);
    // ... outros métodos
}
```

**Princípios**:
- ? **Dependency Inversion**: Depende de abstrações
- ? **Interface Segregation**: Interface coesa e focada
- ? **Async/Await**: Todas as operações são assíncronas

#### Implementação (`GitService`)

```csharp
public sealed class GitService : IGitService
{
    private readonly ILogger<GitService> _logger;

    public GitService(ILogger<GitService> logger)
    {
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }
    
    // Implementação dos métodos...
}
```

**Características**:
- ? **Single Responsibility**: Cada método faz uma coisa
- ? **Error Handling**: Try-catch apropriados
- ? **Logging**: Logging estruturado com ILogger
- ? **Resource Management**: Using statements para Repository
- ? **Sealed Class**: Não permite herança desnecessária

### 3. MCP Layer

**Responsabilidade**: Protocolo de comunicação MCP via stdio

```csharp
public sealed class GitMcpServer
{
    private readonly IGitService _gitService;
    private readonly ILogger<GitMcpServer> _logger;
    
    public async Task RunAsync(CancellationToken cancellationToken = default)
    {
        // Implementação do protocolo MCP
    }
}
```

**Protocolo MCP Implementado**:

1. **Initialize**: Handshake inicial
2. **tools/list**: Lista ferramentas disponíveis
3. **tools/call**: Executa ferramenta específica

**Formato de Mensagem**:

```json
{
  "jsonrpc": "2.0",
  "id": 1,
  "method": "tools/call",
  "params": {
    "name": "git_status",
    "arguments": {
      "repositoryPath": "/path/to/repo"
    }
  }
}
```

### 4. Exceptions Layer

**Responsabilidade**: Exceções customizadas e tipadas

```csharp
public class GitOperationException : Exception
{
    // Base exception para operações Git
}

public class RepositoryNotFoundException : GitOperationException
{
    // Repositório não encontrado
}

public class InvalidRepositoryException : GitOperationException
{
    // Repositório inválido
}
```

**Hierarquia**:
```
Exception
??? GitOperationException
    ??? RepositoryNotFoundException
    ??? InvalidRepositoryException
```

## Padrões de Design Implementados

### 1. Dependency Injection (DI)

```csharp
builder.Services.AddSingleton<IGitService, GitService>();
builder.Services.AddSingleton<GitMcpServer>();
```

**Benefícios**:
- ? Testabilidade
- ? Baixo acoplamento
- ? Inversão de controle

### 2. Factory Pattern

```csharp
public static GitOperationResult CreateSuccess(string message, ...)
{
    return new GitOperationResult { ... };
}

public static GitOperationResult CreateFailure(string message, ...)
{
    return new GitOperationResult { ... };
}
```

**Benefícios**:
- ? Criação consistente
- ? Validação centralizada
- ? API limpa

### 3. Strategy Pattern (Implícito)

```csharp
private readonly Dictionary<string, ToolDefinition> _tools;

private sealed record ToolDefinition(
    string Name,
    string Description,
    object InputSchema,
    Func<IDictionary<string, object?>, Task<object>> Handler
);
```

**Benefícios**:
- ? Extensibilidade
- ? Adicionar comandos sem modificar código existente
- ? Open/Closed Principle

### 4. Repository Pattern (via LibGit2Sharp)

```csharp
private Repository OpenRepository(string path)
{
    try
    {
        if (!Directory.Exists(path))
            throw new Exceptions.RepositoryNotFoundException(path);
        
        return new Repository(path);
    }
    catch { ... }
}
```

## Princípios SOLID

### ? Single Responsibility Principle (SRP)

- `GitService`: Operações Git
- `GitMcpServer`: Protocolo MCP
- `Models`: Contratos de dados
- Cada classe tem uma única razão para mudar

### ? Open/Closed Principle (OCP)

```csharp
// Adicionar novo comando:
AddTool("git_new_command", "Description", schema, ExecuteNewCommandAsync);

private async Task<object> ExecuteNewCommandAsync(IDictionary<string, object?> args)
{
    // Implementação
}
```

Extensível (adicionar) sem modificar (alterar código existente)

### ? Liskov Substitution Principle (LSP)

```csharp
IGitService service = new GitService(logger);
// Pode ser substituído por qualquer implementação de IGitService
```

### ? Interface Segregation Principle (ISP)

```csharp
public interface IGitService
{
    // Interface coesa focada em operações Git
    // Nenhum cliente é forçado a depender de métodos que não usa
}
```

### ? Dependency Inversion Principle (DIP)

```csharp
public sealed class GitMcpServer
{
    private readonly IGitService _gitService;  // Depende de abstração
    // Não depende de GitService concreto
}
```

## Fluxo de Execução

```
IDE/Cliente
    ? (MCP JSON via stdio)
GitMcpServer.RunAsync()
    ? (Deserializa request)
HandleRequestAsync()
    ? (Identifica tool)
ExecuteGit*Async()
    ? (Chama serviço)
GitService.*Async()
    ? (LibGit2Sharp)
Repositório Git
    ? (Retorna resultado)
GitOperationResult
    ? (Serializa response)
MCP JSON Response
    ? (stdio)
IDE/Cliente
```

## Tecnologias e Bibliotecas

| Tecnologia | Versão | Propósito |
|-----------|--------|-----------|
| .NET | 10.0 | Framework base |
| C# | 14.0 | Linguagem |
| LibGit2Sharp | 0.30.0 | Operações Git |
| Microsoft.Extensions.Logging | 9.0.0 | Logging |
| Microsoft.Extensions.Hosting | 9.0.0 | DI e Hosting |

## Boas Práticas Implementadas

### ? Código

- Nullable reference types habilitado
- Implicit usings para reduzir verbosidade
- Sealed classes onde apropriado
- Const e readonly onde aplicável
- Pattern matching moderno
- Records para immutability

### ? Async/Await

```csharp
public async Task<GitOperationResult> CommitAsync(...)
{
    // Todas as operações são assíncronas
    // Mesmo que LibGit2Sharp seja síncrono
    // Preparado para futuras melhorias
}
```

### ? Error Handling

```csharp
try
{
    // Operação
}
catch (SpecificException ex)
{
    _logger.LogError(ex, "Context");
    return GitOperationResult.CreateFailure(...);
}
```

### ? Logging Estruturado

```csharp
_logger.LogInformation("Cloning repository from {Url} to {Path}", url, localPath);
```

### ? Resource Management

```csharp
using var repo = OpenRepository(repositoryPath);
// Automatically disposed
```

## Extensibilidade

### Adicionar Novo Comando

1. Adicione método em `IGitService`:

```csharp
Task<GitOperationResult> NewOperationAsync(string param);
```

2. Implemente em `GitService`:

```csharp
public async Task<GitOperationResult> NewOperationAsync(string param)
{
    try
    {
        // Implementação
        return GitOperationResult.CreateSuccess("...");
    }
    catch (Exception ex)
    {
        return GitOperationResult.CreateFailure("...", ex.Message);
    }
}
```

3. Registre em `GitMcpServer`:

```csharp
AddTool("git_new_operation", "Description",
    new { /* schema */ },
    ExecuteNewOperationAsync);

private async Task<object> ExecuteNewOperationAsync(IDictionary<string, object?> args)
{
    var param = args["param"]?.ToString() ?? throw new ArgumentException("param is required");
    var result = await _gitService.NewOperationAsync(param);
    return FormatResult(result);
}
```

## Performance

- ? Async I/O para não bloquear threads
- ? Using statements para liberar recursos
- ? Minimal allocations com records
- ? Streaming JSON para stdio

## Segurança

- ? Input validation em todos os comandos
- ? Exception handling apropriado
- ? Não expõe stack traces para clientes
- ? Logging de erros para debugging

## Testabilidade

```csharp
// Mock IGitService para testes
public class MockGitService : IGitService
{
    public Task<GitOperationResult> InitializeRepositoryAsync(string path)
    {
        return Task.FromResult(GitOperationResult.CreateSuccess("Mock success"));
    }
    // ... outros métodos
}

// Use em testes
var mockService = new MockGitService();
var server = new GitMcpServer(mockService, logger);
```

## Próximas Melhorias

- [ ] Adicionar testes unitários
- [ ] Adicionar testes de integração
- [ ] Implementar métricas
- [ ] Adicionar health checks
- [ ] Suporte a configuração externa
- [ ] Rate limiting para proteção
- [ ] Cache de operações frequentes

---

**Desenvolvido seguindo Clean Code e SOLID principles** ??

