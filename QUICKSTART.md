# ?? Guia Rápido - GitTalk MCP Server

## Instalação e Configuração em 5 Minutos

### 1. Pré-requisitos
- ? .NET 10 SDK instalado
- ? Visual Studio 2025+, VS Code ou Cursor IDE
- ? Git instalado

### 2. Build do Projeto

```bash
# Clone ou navegue até o diretório do projeto
cd GitTalk

# Restore e build
dotnet restore
dotnet build --configuration Release
```

### 3. Configuração por IDE

#### ?? Visual Studio 2025

1. Abra o arquivo `.vs/MCP/mcp.json` (criar se não existir)
2. Adicione:

```json
{
  "mcpServers": {
    "git-talk": {
      "command": "dotnet",
      "args": ["run", "--project", "caminho\\completo\\GitTalk\\GitTalk.csproj"]
    }
  }
}
```

#### ?? VS Code

1. Instale a extensão MCP
2. Edite `.vscode/mcp.json` (já incluído no projeto)
3. Ajuste o caminho se necessário

#### ?? Cursor IDE

1. Crie/edite `.cursor/mcp.json`
2. Adicione:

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

#### ?? Claude Desktop

1. Localize o arquivo de configuração:
   - **Windows**: `%APPDATA%\Claude\claude_desktop_config.json`
   - **Mac**: `~/Library/Application Support/Claude/claude_desktop_config.json`
   - **Linux**: `~/.config/Claude/claude_desktop_config.json`

2. Adicione:

```json
{
  "mcpServers": {
    "git-talk": {
      "command": "dotnet",
      "args": ["run", "--project", "C:\\caminho\\completo\\GitTalk\\GitTalk.csproj"]
    }
  }
}
```

3. Reinicie o Claude Desktop

### 4. Testando a Instalação

#### Teste Manual

```bash
# Execute o servidor manualmente
dotnet run --project GitTalk/GitTalk.csproj
```

O servidor deve iniciar e aguardar comandos via stdio.

#### Teste no IDE

No seu IDE com MCP configurado, teste com:

```
"Mostre o status do repositório em C:/meus/projetos"
"Liste as branches do repositório atual"
"Crie uma nova branch chamada test/mcp"
```

### 5. Comandos Essenciais

| Comando | Descrição |
|---------|-----------|
| `git_status` | Ver status do repositório |
| `git_add` | Adicionar arquivos para commit |
| `git_commit` | Fazer commit |
| `git_push` | Enviar para remoto |
| `git_pull` | Baixar do remoto |
| `git_branch_list` | Listar branches |
| `git_log` | Ver histórico |

### 6. Exemplos Rápidos de Uso

```plaintext
?? "Inicialize um repositório em C:/projetos/novo-app"
?? "Clone https://github.com/user/repo para C:/projetos/repo"
?? "Adicione todos os arquivos modificados"
?? "Faça commit com mensagem 'feat: adiciona nova feature'"
?? "Envie as alterações para o GitHub"
?? "Mostre os últimos 5 commits"
?? "Crie e mude para a branch feature/login"
```

### 7. Troubleshooting

#### ? Servidor não inicia

```bash
# Verifique se o .NET 10 está instalado
dotnet --version

# Deve mostrar 10.x.x
```

#### ? IDE não encontra os comandos

1. Verifique se o caminho no `mcp.json` está correto
2. Reinicie o IDE
3. Verifique os logs do servidor

#### ? Erro "Repository not found"

- Certifique-se de que o caminho existe
- Verifique se é um repositório Git válido (contém `.git`)
- Use caminhos absolutos

### 8. Publicando para Produção

```bash
# Publish otimizado
dotnet publish GitTalk/GitTalk.csproj \
  -c Release \
  -o ./publish \
  --self-contained true \
  -r win-x64

# Use o executável gerado em ./publish/GitTalk.exe
```

Atualize o `mcp.json` para usar o executável:

```json
{
  "mcpServers": {
    "git-talk": {
      "command": "C:\\caminho\\publish\\GitTalk.exe"
    }
  }
}
```

### 9. Próximos Passos

1. ? Leia o [README.md](README.md) completo
2. ? Veja exemplos práticos em [EXAMPLES.md](EXAMPLES.md)
3. ? Explore todos os comandos disponíveis
4. ? Customize para suas necessidades

### 10. Suporte

- ?? Documentação: [README.md](README.md)
- ?? Exemplos: [EXAMPLES.md](EXAMPLES.md)
- ?? Changelog: [CHANGELOG.md](CHANGELOG.md)
- ?? Issues: Abra uma issue no repositório

---

**?? Pronto! Seu servidor MCP Git está configurado!**

Agora você pode usar linguagem natural para executar comandos Git em qualquer IDE compatível com MCP.

