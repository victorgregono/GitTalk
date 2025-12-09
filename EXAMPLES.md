# Exemplos de Uso - GitTalk MCP Server

## ?? Exemplos Práticos

### 1. Workflow Básico de Desenvolvimento

#### Cenário: Criar um projeto novo e fazer o primeiro commit

```plaintext
Você: "Inicialize um repositório git em C:/projetos/meu-app"
Assistente: Executando git_init...
? Repositório inicializado com sucesso

Você: "Mostre o status do repositório"
Assistente: Executando git_status...
? Branch: master, Limpo: true, Nenhuma alteração

Você: "Adicione todos os arquivos para commit"
Assistente: Executando git_add com ["*"]...
? Todos os arquivos foram adicionados ao staging

Você: "Faça um commit com a mensagem 'Initial commit'"
Assistente: Executando git_commit...
? Commit criado com sucesso (SHA: abc123...)
```

### 2. Trabalhando com Branches

#### Cenário: Criar feature branch, desenvolver e fazer merge

```plaintext
Você: "Crie uma nova branch chamada feature/login e mude para ela"
Assistente: Executando git_branch_create...
? Branch 'feature/login' criada e checkout realizado

Você: "Liste todas as branches"
Assistente: Executando git_branch_list...
? Branches encontradas:
  - master
  * feature/login (atual)

Você: "Adicione as alterações e faça commit"
Assistente: Executando git_add e git_commit...
? Commit realizado com sucesso

Você: "Volte para a branch master e faça merge da feature/login"
Assistente: 
1. Executando git_checkout para master...
? Mudado para master
2. Executando git_merge...
? Merge completado com sucesso
```

### 3. Sincronização com Repositório Remoto

#### Cenário: Clonar, modificar e enviar alterações

```plaintext
Você: "Clone o repositório https://github.com/user/repo.git para C:/projetos/repo"
Assistente: Executando git_clone...
? Repositório clonado com sucesso

Você: "Entre no repositório e mostre o status"
Assistente: Executando git_status...
? Branch: main, 5 arquivos modificados

Você: "Adicione todos os arquivos, faça commit com mensagem 'Update files' e envie para o GitHub"
Assistente:
1. Executando git_add...
? 5 arquivos adicionados
2. Executando git_commit...
? Commit criado (SHA: def456...)
3. Executando git_push...
? Push realizado com sucesso para origin/main
```

### 4. Stash - Salvando Trabalho Temporário

#### Cenário: Precisa mudar de branch mas tem alterações não commitadas

```plaintext
Você: "Tenho alterações não salvas, preciso mudar de branch"
Assistente: Vou salvar suas alterações temporariamente
Executando git_stash...
? Alterações salvas no stash

Você: "Mude para a branch hotfix"
Assistente: Executando git_checkout...
? Mudado para hotfix

Você: "Volte para a branch original e recupere minhas alterações"
Assistente:
1. Executando git_checkout para feature/login...
? Mudado para feature/login
2. Executando git_stash_pop...
? Alterações recuperadas do stash
```

### 5. Visualizando Histórico e Diferenças

#### Cenário: Analisar commits e mudanças

```plaintext
Você: "Mostre os últimos 5 commits"
Assistente: Executando git_log...
? Commits:
1. abc123 - feat: add login feature (2 horas atrás)
2. def456 - fix: correct validation (1 dia atrás)
3. ghi789 - refactor: improve code structure (2 dias atrás)
4. jkl012 - docs: update README (3 dias atrás)
5. mno345 - Initial commit (1 semana atrás)

Você: "Mostre as diferenças não commitadas"
Assistente: Executando git_diff...
? Diferenças encontradas:
[mostra o diff completo]

Você: "Mostre as diferenças que estão no staging"
Assistente: Executando git_diff com staged=true...
? Diferenças no staging:
[mostra o diff staged]
```

### 6. Trabalhando com Múltiplos Remotos

#### Cenário: Adicionar upstream e sincronizar

```plaintext
Você: "Adicione um remoto chamado upstream apontando para https://github.com/original/repo.git"
Assistente: Executando git_remote_add...
? Remoto 'upstream' adicionado com sucesso

Você: "Busque as alterações do upstream"
Assistente: Executando git_fetch...
? Alterações buscadas de upstream

Você: "Faça merge do upstream/main na branch atual"
Assistente: 
1. Executando git_merge...
? Merge de upstream/main completado
```

### 7. Reset - Desfazendo Alterações

#### Cenário: Desfazer commits ou alterações

```plaintext
Você: "Desfaça o último commit mas mantenha as alterações"
Assistente: Executando git_reset com mode='soft'...
? Reset soft realizado, alterações mantidas no staging

Você: "Na verdade, descarte todas as alterações"
Assistente: ?? ATENÇÃO: Isso vai descartar todas as alterações!
Executando git_reset com mode='hard'...
? Reset hard realizado, todas as alterações descartadas
```

### 8. Fluxo Git Flow Completo

#### Cenário: Processo completo de feature

```plaintext
Você: "Quero criar uma nova feature seguindo Git Flow"
Assistente: Vou te ajudar com o processo completo:

1. Criando branch de feature...
   Executando git_branch_create com 'feature/nova-funcionalidade'...
   ? Branch criada e checkout realizado

2. Após desenvolvimento, você me diz: "Terminei a feature"
   
3. Adicionando alterações...
   Executando git_add com ["*"]...
   ? Alterações adicionadas

4. Commitando...
   Executando git_commit...
   ? Commit realizado

5. Voltando para develop...
   Executando git_checkout 'develop'...
   ? Mudado para develop

6. Fazendo merge...
   Executando git_merge 'feature/nova-funcionalidade'...
   ? Merge completado

7. Enviando para remoto...
   Executando git_push...
   ? Push realizado
```

## ?? Casos de Uso Avançados

### Resolver Conflitos de Merge

```plaintext
Você: "Faça merge da branch feature/x"
Assistente: Executando git_merge...
?? Conflitos detectados nos seguintes arquivos:
- src/main.cs
- src/config.json

Você: "Mostre as diferenças"
Assistente: Executando git_diff...
[mostra os conflitos]

Você (após resolver): "Adicione os arquivos resolvidos e complete o merge"
Assistente:
1. Executando git_add...
? Arquivos adicionados
2. Executando git_commit...
? Merge completado
```

### Sincronização Bidirecional

```plaintext
Você: "Sincronize com o repositório remoto (pull e push)"
Assistente:
1. Buscando alterações remotas...
   Executando git_pull...
   ? Pull realizado (2 novos commits)

2. Enviando alterações locais...
   Executando git_push...
   ? Push realizado com sucesso

? Repositório sincronizado completamente
```

### Criar Release

```plaintext
Você: "Crie uma release versão 1.0.0"
Assistente: Vou criar a release seguindo as melhores práticas:

1. Criando branch release...
   Executando git_branch_create 'release/1.0.0'...
   ? Branch criada

2. Após ajustes, você diz: "Finalize a release"

3. Commitando versão...
   Executando git_commit 'chore: bump version to 1.0.0'...
   ? Commit realizado

4. Merge para main...
   Executando git_checkout 'main'...
   Executando git_merge 'release/1.0.0'...
   ? Merge para main completado

5. Merge para develop...
   Executando git_checkout 'develop'...
   Executando git_merge 'release/1.0.0'...
   ? Merge para develop completado
```

## ?? Dicas e Truques

### 1. Verificar antes de Commit

```plaintext
Você: "Antes de commitar, mostre o status e as diferenças"
Assistente:
1. Status atual...
   ? 3 arquivos modificados, 1 novo arquivo
2. Diferenças...
   [mostra diff completo]

Você: "Ok, pode commitar tudo"
```

### 2. Commit com Mensagem Semântica

```plaintext
Você: "Faça um commit seguindo Conventional Commits"
Assistente: Claro! Que tipo de mudança foi feita?
- feat: Nova funcionalidade
- fix: Correção de bug
- docs: Documentação
- refactor: Refatoração
- test: Testes

Você: "Foi uma nova funcionalidade de autenticação"
Assistente: Executando git_commit com 'feat: add authentication system'...
? Commit realizado
```

### 3. Exploração de Repositório

```plaintext
Você: "Me dê um overview completo do repositório"
Assistente:
1. Status: ? Limpo, nenhuma alteração
2. Branch atual: main
3. Branches disponíveis: main, develop, feature/x
4. Últimos 3 commits:
   - abc123: feat: add feature
   - def456: fix: correct bug
   - ghi789: docs: update readme
5. Remotos configurados:
   - origin: https://github.com/user/repo.git
```

## ?? Troubleshooting

### Problema: "Repositório não encontrado"

```plaintext
Você: "Mostre o status do C:/wrong/path"
Assistente: ? Erro: Repositório Git não encontrado em C:/wrong/path
Certifique-se de que:
1. O caminho está correto
2. É um repositório Git (contém .git)
3. Você tem permissões de acesso
```

### Problema: "Branch já existe"

```plaintext
Você: "Crie a branch feature/login"
Assistente: ? Erro: Branch 'feature/login' já existe
Opções:
1. Use 'git_checkout' para mudar para ela
2. Escolha outro nome para a nova branch
```

---

**?? Dica**: Você pode combinar múltiplas operações em uma única solicitação usando linguagem natural!

