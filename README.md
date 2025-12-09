# GitTalk - MCP Git Server

?? **Servidor MCP (Model Context Protocol) avançado para operações Git em C#**

GitTalk permite que você execute comandos Git usando linguagem natural através de assistentes AI compatíveis com MCP, como Claude, GitHub Copilot, e outros IDEs modernos.

## ?? Características

- ? **Operações Git Completas**: Suporte a todas as operações Git essenciais
- ? **LibGit2Sharp**: Usa a biblioteca nativa LibGit2Sharp (sem dependências externas)
- ? **Model Context Protocol**: Integração completa com MCP
- ? **Clean Code**: Código limpo seguindo padrões SOLID e boas práticas
- ? **Async/Await**: Operações assíncronas para melhor performance
- ? **Logging**: Sistema de logging completo
- ? **Type-Safe**: Tipagem forte com C# 14 e .NET 10
- ? **Error Handling**: Tratamento robusto de erros com exceções customizadas

## ?? Pré-requisitos

- .NET 10.0 SDK ou superior
- IDE compatível com MCP:
  - Visual Studio 2025+
  - VS Code com extensão MCP
  - Cursor IDE
  - Claude Desktop
  - Qualquer editor com suporte a MCP

## ?? Instalação

### 1. Clone e Build

```bash
git clone <seu-repositorio>
cd GitTalk
dotnet restore
dotnet build
```

### 2. Configuração no Visual Studio

Adicione ao seu `settings.json` do VS Code ou arquivo de configuração do IDE:

```json
{
  "mcpServers": {
    "git-talk": {
      "command": "dotnet",
      "args": ["run", "--project", "caminho/para/GitTalk/GitTalk.csproj"],
      "type": "stdio"
    }
  }
}
```

### 3. Configuração no Claude Desktop

Edite `~/Library/Application Support/Claude/claude_desktop_config.json` (Mac) ou `%APPDATA%\Claude\claude_desktop_config.json` (Windows):

```json
{
  "mcpServers": {
    "git-talk": {
      "command": "dotnet",
      "args": ["run", "--project", "C:/caminho/para/GitTalk/GitTalk.csproj"]
    }
  }
}
```

### 4. Configuração no Cursor IDE

No arquivo de configuração do Cursor (`.cursor/mcp.json`):

```json
{
  "mcpServers": {
    "git-talk": {
      "command": "dotnet",
      "args": ["run", "--project", "./GitTalk/GitTalk.csproj"]
    }
  }
}
```

## ?? Comandos Disponíveis

### Inicialização e Clonagem

#### `git_init`
Inicializa um novo repositório Git
```json
{
  "path": "/caminho/para/novo/repositorio"
}
```

#### `git_clone`
Clona um repositório remoto
```json
{
  "url": "https://github.com/usuario/repo.git",
  "localPath": "/caminho/local",
  "branch": "main" // opcional
}
```

### Status e Informações

#### `git_status`
Obtém o status atual do repositório
```json
{
  "repositoryPath": "/caminho/do/repositorio"
}
```

#### `git_log`
Visualiza o histórico de commits
```json
{
  "repositoryPath": "/caminho/do/repositorio",
  "count": 10 // opcional, padrão: 10
}
```

#### `git_diff`
Mostra as diferenças no código
```json
{
  "repositoryPath": "/caminho/do/repositorio",
  "staged": false // opcional, padrão: false
}
```

### Staging e Commits

#### `git_add`
Adiciona arquivos ao staging
```json
{
  "repositoryPath": "/caminho/do/repositorio",
  "files": ["arquivo1.cs", "arquivo2.cs"] // ou ["*"] para todos
}
```

#### `git_commit`
Cria um novo commit
```json
{
  "repositoryPath": "/caminho/do/repositorio",
  "message": "Mensagem do commit",
  "author": "Nome do Autor", // opcional
  "email": "email@example.com" // opcional
}
```

### Branches

#### `git_branch_create`
Cria uma nova branch
```json
{
  "repositoryPath": "/caminho/do/repositorio",
  "branchName": "feature/nova-funcionalidade",
  "checkout": true // opcional, padrão: false
}
```

#### `git_checkout`
Muda para outra branch
```json
{
  "repositoryPath": "/caminho/do/repositorio",
  "branchName": "develop"
}
```

#### `git_branch_list`
Lista todas as branches
```json
{
  "repositoryPath": "/caminho/do/repositorio",
  "includeRemote": true // opcional, padrão: false
}
```

#### `git_merge`
Faz merge de uma branch
```json
{
  "repositoryPath": "/caminho/do/repositorio",
  "branchName": "feature/branch"
}
```

### Sincronização

#### `git_push`
Envia commits para o remoto
```json
{
  "repositoryPath": "/caminho/do/repositorio",
  "remote": "origin", // opcional, padrão: origin
  "branch": "main" // opcional, padrão: branch atual
}
```

#### `git_pull`
Puxa alterações do remoto
```json
{
  "repositoryPath": "/caminho/do/repositorio",
  "remote": "origin", // opcional
  "branch": "main" // opcional
}
```

#### `git_fetch`
Busca alterações do remoto sem merge
```json
{
  "repositoryPath": "/caminho/do/repositorio",
  "remote": "origin" // opcional, padrão: origin
}
```

#### `git_remote_add`
Adiciona um novo remoto
```json
{
  "repositoryPath": "/caminho/do/repositorio",
  "name": "upstream",
  "url": "https://github.com/usuario/repo.git"
}
```

### Stash

#### `git_stash`
Salva alterações temporariamente
```json
{
  "repositoryPath": "/caminho/do/repositorio",
  "message": "WIP: trabalhando em feature" // opcional
}
```

#### `git_stash_pop`
Aplica e remove o stash mais recente
```json
{
  "repositoryPath": "/caminho/do/repositorio"
}
```

### Reset

#### `git_reset`
Reseta o HEAD para um estado específico
```json
{
  "repositoryPath": "/caminho/do/repositorio",
  "mode": "mixed", // soft, mixed ou hard
  "commit": "abc123" // opcional, SHA do commit
}
```

## ?? Usando com Linguagem Natural

Com o MCP Server rodando, você pode usar linguagem natural nos IDEs compatíveis:

### Exemplos no Claude/Copilot:

```
"Inicialize um repositório git em /meu/projeto"
"Clone o repositório https://github.com/usuario/repo.git para /projetos/repo"
"Mostre o status do repositório em /projetos/repo"
"Adicione todos os arquivos modificados para commit"
"Faça um commit com a mensagem 'feat: adiciona nova funcionalidade'"
"Crie uma nova branch chamada feature/login"
"Faça merge da branch develop na atual"
"Envie as alterações para o GitHub"
"Mostre os últimos 20 commits"
"Mostre as diferenças no código staged"
```

## ??? Arquitetura

```
GitTalk/
??? Models/                      # Modelos de dados
?   ??? GitOperationResult.cs    # Resultado de operações
?   ??? GitStatusInfo.cs         # Informações de status
?   ??? CommitInfo.cs            # Informações de commit
?   ??? BranchInfo.cs            # Informações de branch
??? Services/
?   ??? Interfaces/
?   ?   ??? IGitService.cs       # Interface do serviço Git
?   ??? GitService.cs            # Implementação com LibGit2Sharp
??? MCP/
?   ??? GitMcpServer.cs          # Servidor MCP
??? Exceptions/
?   ??? GitExceptions.cs         # Exceções customizadas
??? Program.cs                   # Entry point
```

## ?? Padrões de Código

- **SOLID Principles**: Cada classe tem uma responsabilidade única
- **Dependency Injection**: Injeção de dependências com Microsoft.Extensions
- **Async/Await**: Todas operações são assíncronas
- **Error Handling**: Exceções customizadas e tratamento adequado
- **Logging**: Logging estruturado com ILogger
- **Records**: Uso de records para modelos imutáveis
- **Nullable Reference Types**: Segurança contra null reference

## ?? Testes

```bash
# Executar o servidor
dotnet run --project GitTalk/GitTalk.csproj

# Build
dotnet build

# Publish para distribuição
dotnet publish -c Release -o ./publish
```

## ?? Logs

Os logs são exibidos no console com diferentes níveis:
- **Information**: Operações normais
- **Warning**: Avisos
- **Error**: Erros capturados
- **Debug**: Informações de debug (modo desenvolvimento)

## ?? Contribuindo

1. Fork o projeto
2. Crie uma branch para sua feature (`git checkout -b feature/AmazingFeature`)
3. Commit suas mudanças (`git commit -m 'feat: Add some AmazingFeature'`)
4. Push para a branch (`git push origin feature/AmazingFeature`)
5. Abra um Pull Request

## ?? Licença

Este projeto está sob a licença MIT. Veja o arquivo `LICENSE` para mais detalhes.

## ?? Agradecimentos

- [LibGit2Sharp](https://github.com/libgit2/libgit2sharp) - Bindings .NET para libgit2
- [Model Context Protocol](https://modelcontextprotocol.io/) - Protocolo MCP
- Comunidade .NET

## ?? Suporte

Para questões e suporte:
- Abra uma issue no GitHub
- Consulte a documentação do MCP
- Verifique os logs do servidor

---

**Desenvolvido com ?? e Clean Code em C# 14 / .NET 10**
