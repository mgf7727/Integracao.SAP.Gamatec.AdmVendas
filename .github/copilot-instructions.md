File: .github\copilot-instructions.md
# Copilot Instructions — Integracao SAP

## Contexto da Solucao

> **IMPORTANTE**: Antes de qualquer tarefa, leia o arquivo `docs/context.md` para entender a solucao completa, regras, padroes e estado atual do projeto. Este arquivo e a **memoria persistente** entre sessoes.

## Regras Fundamentais

- **Idioma**: Portugues do Brasil (pt-BR), encoding UTF-8, fuso horario de Brasilia (UTC-3)
- **Nomenclatura de codigo**: Identificadores (metodos, variaveis, classes, propriedades) em portugues **SEM** acento
- **Textos para humanos**: Comentarios, documentacao, mensagens de erro e logs em portugues **COM** acento
- **Framework**: .NET 8.0 — ASP.NET Core Web API
- **Documentacao**: Sempre atualizar `docs/context.md` apos alteracoes significativas — documentacao desatualizada e considerada bug critico

## Regras de Git e Versionamento

- **Commit obrigatorio**: toda sessao com alteracoes DEVE terminar com commit local + push remoto (nunca apenas local)
- **Build antes de commit**: projeto DEVE compilar sem erros antes de qualquer commit
- **Formato de commit**: `tipo(escopo): descricao em portugues com acento`
- **Historico**: atualizar a Secao 16 do `docs/context.md` com cada commit (data, hash, tipo, descricao)

## Regras de Seguranca

- **Nunca** expor credenciais, senhas, tokens ou chaves de API no repositorio
- **Nunca** commitar codigo que nao compila
- **Nunca** alterar sem ler o arquivo antes (para evitar regressoes)
- **Alteracoes minimas**: nao refatorar fora do escopo sem aprovacao do usuario

## User Preferences

- Fluxo de commits: ao final de cada sessao, fornecer a mensagem de commit semantica para o usuario colar no Git Changes do Visual Studio 2026. Sempre avisar que a sessao foi finalizada e apresentar a mensagem de commit.
- Sempre ler `docs/context.md` ao iniciar uma nova sessao de trabalho para restaurar o contexto completo.
- Atualizar versao e data do `context.md` a cada modificacao.

