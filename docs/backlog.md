# 📋 Backlog de Melhorias — Integração SAP S/4 HANA

> **Este arquivo contém o backlog priorizado de melhorias do projeto.**
> Cada item possui critérios de aceite, estimativa de esforço e dependências.
> Referenciado pelo `context.md` (Seção 15).

---

## 📌 Legenda

| Símbolo | Significado |
| ------- | ----------- |
| 🔴 | Prioridade CRÍTICA — risco de segurança ou indisponibilidade |
| 🟠 | Prioridade ALTA — impacta qualidade ou manutenibilidade |
| 🟡 | Prioridade MÉDIA — melhoria significativa |
| 🟢 | Prioridade BAIXA — desejável, sem urgência |
| ⬜ | Não iniciado |
| 🔵 | Em progresso |
| ✅ | Concluído |

---

## Sprint 0 — Fundação (Pré-requisitos)

> Itens que devem ser concluídos ANTES de qualquer melhoria funcional.

### BACKLOG-001 🔴 Remover credenciais hardcoded do `Auth_TokenController`

- **Status**: ⬜ Não iniciado
- **Arquivo(s)**: `SAP/Controllers/Auth_TokenController.cs`
- **Problema**: Usuário e senha fixos no código fonte (linhas 72 e 103). Qualquer pessoa com acesso ao repositório conhece as credenciais.
- **Solução proposta**: Migrar credenciais para User Secrets (desenvolvimento) e variáveis de ambiente (produção). Implementar validação contra banco de dados ou Identity Provider.
- **Critérios de aceite**:
  - [ ] Nenhuma credencial visível no código fonte
  - [ ] Validação de credenciais via configuração externa
  - [ ] Endpoint `/api/Auth_Token` continua funcionando
  - [ ] Build sem erros
- **Esforço estimado**: 2h
- **Dependências**: Nenhuma
- **Risco se não feito**: 🔴 Exposição de credenciais em repositório público

---

### BACKLOG-002 🔴 Remover credenciais SAP do `appsettings.json`

- **Status**: ⬜ Não iniciado
- **Arquivo(s)**: `SAP/appsettings.json`
- **Problema**: Senhas SAP de todos os ambientes (PRD, QAS, DEV, ECC) estão em texto puro no arquivo de configuração que é versionado no Git.
- **Solução proposta**: Mover credenciais sensíveis para User Secrets (`secrets.json`). Manter no `appsettings.json` apenas dados não-sensíveis (IP, SN, Client, Language). Para produção, usar variáveis de ambiente ou Azure Key Vault.
- **Critérios de aceite**:
  - [ ] Campos `Password`, `SecurityKey` e `KeyAPI` removidos do `appsettings.json`
  - [ ] User Secrets configurados para desenvolvimento
  - [ ] Documentação de como configurar credenciais em cada ambiente
  - [ ] Aplicação continua funcionando normalmente
- **Esforço estimado**: 2h
- **Dependências**: Nenhuma
- **Risco se não feito**: 🔴 Vazamento de credenciais SAP de produção

---

### BACKLOG-003 🟠 Criar projeto de testes unitários

- **Status**: ✅ Concluído (2025-07-10)
- **Arquivo(s)**: `SAP.Tests/SAP.Tests.csproj`, `SAP.Tests/Unit/Validators/ValidaJsonTests.cs`, `SAP.Tests/Unit/Helpers/ConvertStringToJsonTests.cs`
- **Problema**: A solução não possuía nenhum teste automatizado. Qualquer alteração podia introduzir regressões não detectadas.
- **Solução implementada**: Projeto xUnit (.NET 8.0) criado com 15 testes unitários cobrindo `ValidaJson` (7 testes) e `ConvertStringToJson` (8 testes).
- **Critérios de aceite**:
  - [x] Projeto `SAP.Tests` criado e referenciado na solução
  - [x] Mínimo de 10 testes unitários cobrindo `ValidaJson` e `ConvertStringToJson` (15 criados)
  - [x] Todos os testes passando
  - [x] Build da solução sem erros
- **Esforço estimado**: 4h
- **Dependências**: Nenhuma
- **Risco se não feito**: 🟠 Regressões silenciosas em cada alteração

---

### BACKLOG-004 🟠 Implementar middleware de tratamento global de exceções

- **Status**: ⬜ Não iniciado
- **Arquivo(s)**: Novo `SAP/Middleware/TratamentoExcecaoMiddleware.cs`, `SAP/Startup.cs`
- **Problema**: Exceções não tratadas podem retornar stack traces ao cliente, expondo detalhes internos.
- **Solução proposta**: Criar middleware que capture todas as exceções não tratadas, logue o erro completo e retorne ao cliente apenas uma mensagem genérica com o status code apropriado.
- **Critérios de aceite**:
  - [ ] Middleware registrado no pipeline
  - [ ] Exceções logadas com stack trace completo
  - [ ] Cliente recebe JSON padronizado sem detalhes internos
  - [ ] Endpoints existentes não afetados
- **Esforço estimado**: 3h
- **Dependências**: Nenhuma

---

## Sprint 1 — Arquitetura e Qualidade

### BACKLOG-005 🟡 Substituir `vg.cs` por Options Pattern (`IOptions<SapConfig>`)

- **Status**: ⬜ Não iniciado
- **Arquivo(s)**: `SAP/SAPERPConnect/vg.cs`, `SAP/Startup.cs`, todos os arquivos em `SAPERPConnect/RFCs/` e `SAPERPConnect/Tables/`
- **Problema**: Propriedades estáticas não são thread-safe e dificultam testes unitários e multi-tenancy.
- **Solução proposta**: Criar classe `SapConfig` com as propriedades de conexão. Registrar via `IOptions<SapConfig>` no DI container. Injetar nos serviços que precisam.
- **Critérios de aceite**:
  - [ ] Classe `SapConfig` criada
  - [ ] `IOptions<SapConfig>` injetado via DI
  - [ ] `vg.cs` removido ou depreciado
  - [ ] Todos os endpoints funcionando
  - [ ] Testes passando
- **Esforço estimado**: 6h
- **Dependências**: BACKLOG-003 (testes para validar)

---

### BACKLOG-006 🟡 Implementar Dependency Injection na camada SAP

- **Status**: ⬜ Não iniciado
- **Arquivo(s)**: `SAPERPConnect/RFCs/`, `SAPERPConnect/Tables/`, `SAP/Startup.cs`
- **Problema**: Classes SAP usam métodos estáticos, impossibilitando injeção de dependências e testes com mocks.
- **Solução proposta**: Criar interfaces (`ISapRfcServico`, `ISapTabelaServico`) e implementações concretas. Registrar no DI container. Injetar nos controllers.
- **Critérios de aceite**:
  - [ ] Interfaces criadas
  - [ ] Implementações registradas no DI
  - [ ] Controllers usando injeção de construtor
  - [ ] Testes com mocks possíveis
- **Esforço estimado**: 8h
- **Dependências**: BACKLOG-005

---

### BACKLOG-007 🟡 Implementar health checks

- **Status**: ⬜ Não iniciado
- **Arquivo(s)**: `SAP/Startup.cs`, novo `SAP/HealthChecks/SapHealthCheck.cs`
- **Problema**: Não há como verificar programaticamente se a API e suas dependências (SAP, SQLite) estão saudáveis.
- **Solução proposta**: Adicionar `Microsoft.AspNetCore.Diagnostics.HealthChecks` com verificação de conectividade SAP e SQLite.
- **Critérios de aceite**:
  - [ ] Endpoint `/health` retornando status
  - [ ] Check de conectividade SAP
  - [ ] Check de conectividade SQLite
- **Esforço estimado**: 3h
- **Dependências**: Nenhuma

---

## Sprint 2 — Observabilidade e Resiliência

### BACKLOG-008 🟢 Implementar logging estruturado com Serilog

- **Status**: ⬜ Não iniciado
- **Problema**: Logging atual usa `Console.WriteLine` e `ILogger` básico sem correlação ou formato estruturado.
- **Solução proposta**: Adicionar Serilog com sinks para console (JSON) e arquivo rotativo. Incluir `CorrelationId` em todas as requisições.
- **Esforço estimado**: 4h
- **Dependências**: BACKLOG-004

---

### BACKLOG-009 🟢 Implementar Polly para resiliência em chamadas SAP

- **Status**: ⬜ Não iniciado
- **Problema**: Falhas transitórias na conexão SAP causam erro imediato sem retry.
- **Solução proposta**: Usar Polly com políticas de retry (3 tentativas com backoff exponencial) e circuit breaker.
- **Esforço estimado**: 4h
- **Dependências**: BACKLOG-006

---

### BACKLOG-010 🟢 Implementar versionamento de API

- **Status**: ⬜ Não iniciado
- **Problema**: Alterações em endpoints podem quebrar integrações existentes do GAMATEC.
- **Solução proposta**: Usar `Asp.Versioning.Http` para versionamento por URL (`/api/v1/`, `/api/v2/`).
- **Esforço estimado**: 4h
- **Dependências**: Nenhuma

---

### BACKLOG-011 🟢 Implementar rate limiting

- **Status**: ⬜ Não iniciado
- **Problema**: Sem controle de taxa de requisições, a API pode ser sobrecarregada.
- **Solução proposta**: Usar `Microsoft.AspNetCore.RateLimiting` com política fixa por IP/usuário.
- **Esforço estimado**: 2h
- **Dependências**: Nenhuma

---

### BACKLOG-012 🟢 Implementar cache para consultas de tabelas SAP

- **Status**: ⬜ Não iniciado
- **Problema**: Consultas a tabelas de configuração (TAB_xxx) acessam o SAP a cada requisição, mesmo para dados que raramente mudam.
- **Solução proposta**: Usar `IMemoryCache` com TTL configurável por tipo de consulta.
- **Esforço estimado**: 4h
- **Dependências**: BACKLOG-006

---

## 📊 Resumo do Backlog

| Sprint | Itens | Esforço Total | Foco |
| ------ | ----- | ------------- | ---- |
| Sprint 0 | BACKLOG-001 a 004 | ~11h | Segurança e fundação |
| Sprint 1 | BACKLOG-005 a 007 | ~17h | Arquitetura e qualidade |
| Sprint 2 | BACKLOG-008 a 012 | ~18h | Observabilidade e resiliência |

---

> 📅 **Última atualização**: 2025-07-10
> 🔄 **Versão**: 1.0.0
