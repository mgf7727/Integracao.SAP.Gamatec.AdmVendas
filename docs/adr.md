# 🏗️ Decisões Arquiteturais (ADR) — Integração SAP S/4 HANA

> **Architecture Decision Records (ADR)** — Registro de todas as decisões arquiteturais significativas do projeto.
> Cada decisão é numerada, datada e justificada para rastreabilidade futura.

---

## Formato de cada ADR

```
### ADR-XXX: Título da Decisão
- **Data**: AAAA-MM-DD
- **Status**: Proposta | Aceita | Depreciada | Substituída por ADR-XXX
- **Contexto**: O que motivou a decisão
- **Decisão**: O que foi decidido
- **Consequências**: Impactos positivos e negativos
```

---

## ADRs Vigentes

### ADR-001: Usar ERPConnect para conexão SAP

- **Data**: (anterior ao projeto — decisão legada)
- **Status**: ✅ Aceita
- **Contexto**: A aplicação precisa se comunicar com o SAP S/4 HANA via chamadas RFC e leitura de tabelas. Existem opções como SAP .NET Connector (NCo), ERPConnect e APIs OData do SAP.
- **Decisão**: Usar a biblioteca **ERPConnect** (Theobald Software) para todas as comunicações com o SAP.
- **Consequências**:
  - ✅ API simplificada para chamadas RFC e leitura de tabelas
  - ✅ Suporte a .NET 8.0
  - ✅ Documentação extensa do fabricante
  - ⚠️ Dependência de licença comercial (chave `KeyERP`)
  - ⚠️ Acoplamento direto — difícil trocar por outra biblioteca sem refatoração

---

### ADR-002: Usar SQLite para logging local

- **Data**: (anterior ao projeto — decisão legada)
- **Status**: ✅ Aceita
- **Contexto**: A API precisa registrar chamadas para auditoria. Um banco externo adicionaria complexidade de infraestrutura.
- **Decisão**: Usar **SQLite** via Entity Framework Core para armazenar logs locais na tabela `LogApi`.
- **Consequências**:
  - ✅ Zero infraestrutura adicional — arquivo único `DbIntegracaoSAP.db`
  - ✅ EF Core facilita operações CRUD
  - ⚠️ SQLite não suporta bem concorrência alta (lock em escrita)
  - ⚠️ Logs ficam no servidor — sem centralização

---

### ADR-003: Autenticação via JWT com credenciais fixas

- **Data**: (anterior ao projeto — decisão legada)
- **Status**: ⚠️ Aceita (com ressalvas — ver BACKLOG-001)
- **Contexto**: O GAMATEC precisa se autenticar na API. Uma solução simples foi implementada com credenciais fixas no código.
- **Decisão**: Usar **JWT Bearer Authentication** com validação de credenciais hardcoded no `Auth_TokenController`.
- **Consequências**:
  - ✅ Implementação rápida e funcional
  - ✅ Tokens com expiração de 30 minutos
  - 🔴 Credenciais fixas no código fonte — risco de segurança
  - 🔴 Sem suporte a múltiplos usuários dinâmicos
  - 📋 Pendência: BACKLOG-001 para resolver

---

### ADR-004: Variáveis globais estáticas para conexão SAP

- **Data**: (anterior ao projeto — decisão legada)
- **Status**: ⚠️ Aceita (com ressalvas — ver BACKLOG-005)
- **Contexto**: As credenciais SAP precisam ser acessíveis em toda a aplicação. A solução mais simples foi uma classe estática `vg.cs`.
- **Decisão**: Usar **propriedades estáticas públicas** na classe `vg` para armazenar dados de conexão SAP.
- **Consequências**:
  - ✅ Acesso global simplificado
  - 🟡 Não é thread-safe
  - 🟡 Impossibilita testes unitários com mock de configuração
  - 🟡 Não suporta múltiplos ambientes simultaneamente
  - 📋 Pendência: BACKLOG-005 para migrar para `IOptions<SapConfig>`

---

### ADR-005: RFC genérica como facade

- **Data**: (anterior ao projeto — decisão legada)
- **Status**: ✅ Aceita
- **Contexto**: Cada consulta RFC segue o mesmo padrão: abrir conexão, configurar parâmetros, executar, retornar DataTable. Duplicar esse código em cada controller seria insustentável.
- **Decisão**: Criar a classe **`ZSDFV_RFC_GERAL`** como facade que recebe nome da RFC, tabela de retorno, parâmetros obrigatórios e opcionais, centralizando toda a lógica de chamada RFC.
- **Consequências**:
  - ✅ DRY — código de conexão escrito uma vez
  - ✅ Novos endpoints de consulta criados em minutos
  - ✅ Tratamento de erro centralizado
  - ⚠️ Interface por strings (nomes de campos/RFCs) — propenso a erros em tempo de execução

---

### ADR-006: Padrão de nomenclatura bilíngue controlado

- **Data**: 2025-07-10
- **Status**: ✅ Aceita — Regra Pétrea (Seção 2.2 e 2.3 do `context.md`)
- **Contexto**: O time fala português, mas identificadores C# com acentos causam problemas de encoding, interoperabilidade e ferramentas.
- **Decisão**: **Identificadores de código** (métodos, variáveis, classes, propriedades) em português **SEM acento**. **Textos para humanos** (comentários, mensagens, logs, docs, commits) em português **COM acento**.
- **Consequências**:
  - ✅ Código legível para o time sem problemas de encoding
  - ✅ Documentação e mensagens natural para o usuário final
  - ✅ Sem conflitos de encoding em builds e ferramentas
  - ⚠️ Requer disciplina e revisão — fácil esquecer a regra

---

### ADR-007: Documentação como memória persistente para LLMs

- **Data**: 2025-07-10
- **Status**: ✅ Aceita — Regra Pétrea (Seção 2.7 do `context.md`)
- **Contexto**: O projeto utiliza LLMs (GitHub Copilot, Claude, etc.) como assistentes de desenvolvimento. LLMs não possuem memória entre sessões.
- **Decisão**: Manter o arquivo **`docs/context.md`** como fonte única de verdade, atualizado automaticamente a cada sessão. A documentação funciona como "memória persistente" que qualquer LLM pode ler para reconstruir o contexto completo.
- **Consequências**:
  - ✅ Continuidade entre sessões — qualquer LLM retoma do ponto exato
  - ✅ Rastreabilidade de decisões e histórico
  - ✅ Documentação sempre atualizada (regra pétrea)
  - ⚠️ Arquivo pode crescer demais — necessário podar periodicamente

---

## ADRs Futuras (Planejadas)

| # | Título | Quando |
| - | ------ | ------ |
| ADR-008 | Estratégia de migração de credenciais para User Secrets | Sprint 0 |
| ADR-009 | Escolha do framework de testes (xUnit vs NUnit) | Sprint 0 |
| ADR-010 | Padrão de middleware para tratamento de exceções | Sprint 0 |
| ADR-011 | Estratégia de injeção de dependências para camada SAP | Sprint 1 |
| ADR-012 | Política de cache para consultas de tabela | Sprint 2 |

---

> 📅 **Última atualização**: 2025-07-10
> 🔄 **Versão**: 1.0.0
