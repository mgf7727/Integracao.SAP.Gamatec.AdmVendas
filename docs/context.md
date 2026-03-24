# 📋 Context.md — Integração SAP S/4 HANA

> **Este arquivo é o ponto de entrada para qualquer LLM (Large Language Model) que precise entender, manter ou evoluir esta solução.**
> Sempre que iniciar uma nova sessão, peça para a LLM ler este arquivo primeiro.

---

## 📌 Índice

1. [Visão Geral da Solução](#1-visão-geral-da-solução)
2. [Regras Pétreas (Imutáveis)](#2-regras-pétreas-imutáveis)
3. [Arquitetura e Estrutura do Projeto](#3-arquitetura-e-estrutura-do-projeto)
4. [Camadas e Responsabilidades](#4-camadas-e-responsabilidades)
5. [Padrões e Convenções de Código](#5-padrões-e-convenções-de-código)
6. [Tecnologias e Dependências](#6-tecnologias-e-dependências)
7. [Ambientes SAP](#7-ambientes-sap)
8. [Autenticação e Segurança](#8-autenticação-e-segurança)
9. [Catálogo de APIs (Controllers)](#9-catálogo-de-apis-controllers)
10. [Modelos de Dados](#10-modelos-de-dados)
11. [Banco de Dados Local](#11-banco-de-dados-local)
12. [Fluxo de Dados](#12-fluxo-de-dados)
13. [Guia de Desenvolvimento (DDD, Clean Code, Padrões)](#13-guia-de-desenvolvimento)
14. [Guia de Testes (TDD)](#14-guia-de-testes-tdd)
15. [Pendências e Melhorias](#15-pendências-e-melhorias)
16. [Histórico de Commits](#16-histórico-de-commits)
17. [Troubleshooting](#17-troubleshooting)
18. [Referências](#18-referências)

---

## 1. Visão Geral da Solução

| Campo               | Valor                                                        |
| ------------------- | ------------------------------------------------------------ |
| **Nome**            | Integração SAP S/4 HANA — GAMATEC Adm. Vendas               |
| **Solução (.sln)**  | `Integracao.SAP.Gamatec.AdmVendas.sln`                       |
| **Projeto (.csproj)** | `SAP\SAP.csproj`                                           |
| **Tipo**            | ASP.NET Core Web API                                         |
| **Framework**       | .NET 8.0                                                     |
| **Empresa**         | Eternit S.A.                                                 |
| **Consumidor**      | Sistema GAMATEC                                              |
| **Propósito**       | API REST intermediária que conecta o sistema GAMATEC ao SAP S/4 HANA via chamadas RFC e leitura direta de tabelas SAP, utilizando a biblioteca ERPConnect. |
| **Versão Atual**    | V4.0.01                                                      |
| **Repositório**     | `https://github.com/mgf7727/Integracao.SAP.Gamatec.AdmVendas` |
| **Branch Principal**| `master`                                                     |
| **Responsável**     | Marcelo Fonseca (`marcelo.fonseca@eternit.com.br`)           |

### Descrição Funcional

A solução expõe endpoints REST que permitem ao sistema GAMATEC:

- **Consultar dados mestres do SAP** (clientes, produtos, materiais, centros, depósitos, etc.)
- **Consultar tabelas de configuração** (condições de pagamento, organização de vendas, canais de distribuição, etc.)
- **Gerenciar pedidos** (criar, ler, atualizar e excluir pedidos no SAP)
- **Gerenciar clientes** (criar e atualizar dados cadastrais de clientes)
- **Consultar dados financeiros** (duplicatas, faturamento, crédito, comissões)
- **Registrar operações de cartão** (integração com Cielo)
- **Consultar dados fiscais** (ICMS, IPI, substituição tributária, MVA, DIFAL)

---

## 2. Regras Pétreas (Imutáveis)

> ⚠️ **Estas regras são ABSOLUTAS e NÃO podem ser alteradas sob nenhuma circunstância.**

### 2.1 Idioma e Localização

| Regra | Descrição |
| ----- | --------- |
| **Idioma principal** | Português do Brasil (pt-BR) |
| **Fuso horário** | América/São Paulo (UTC-3) — Horário de Brasília |
| **Encoding** | UTF-8 (sempre) |
| **Cultura .NET** | `pt-BR` |
| **Formato de data** | `dd/MM/yyyy` ou `dd/MM/yyyy HH:mm:ss` |
| **Separador decimal** | Vírgula (`,`) |
| **Separador de milhar** | Ponto (`.`) |

### 2.2 Nomenclatura de Código

| Elemento | Regra | Exemplo |
| -------- | ----- | ------- |
| **Nomes de métodos** | Português **SEM** acento | `ConsultarCliente()`, `CriarPedido()` |
| **Nomes de variáveis** | Português **SEM** acento | `codigoCliente`, `dataPedido` |
| **Nomes de classes** | Português **SEM** acento (PascalCase) | `ControlePedido`, `ServicoCliente` |
| **Nomes de propriedades** | Português **SEM** acento (PascalCase) | `NomeProduto`, `CodigoMaterial` |
| **Nomes de parâmetros** | Português **SEM** acento (camelCase) | `codigoEmpresa`, `numeroDocumento` |
| **Nomes de constantes** | Português **SEM** acento (UPPER_SNAKE_CASE) | `TAMANHO_MAXIMO_CAMPO` |
| **Comentários** | Português **COM** acento | `// Valida o código do cliente` |
| **Documentação XML** | Português **COM** acento | `/// <summary>Consulta cliente pelo código</summary>` |
| **Mensagens de erro** | Português **COM** acento | `"O preenchimento do campo é obrigatório."` |
| **Mensagens de log** | Português **COM** acento | `"Token inválido..."` |
| **Textos de UI/Swagger** | Português **COM** acento | `"APIs de integração com SAP"` |
| **Commits** | Português **COM** acento (semântico) | `feat: adiciona endpoint de consulta de duplicatas` |

### 2.3 Regra de Ouro da Nomenclatura

> **Tudo que é IDENTIFICADOR no código (compilado pelo C#) → SEM acento.**
> **Tudo que é TEXTO para humanos (comentários, mensagens, docs) → COM acento.**

### 2.4 Padrão de Commits (Semântico)

Formato: `tipo(escopo): descrição`

| Tipo | Uso |
| ---- | --- |
| `feat` | Nova funcionalidade |
| `fix` | Correção de bug |
| `docs` | Alteração em documentação |
| `style` | Formatação (sem alterar lógica) |
| `refactor` | Refatoração de código |
| `test` | Adição ou correção de testes |
| `chore` | Tarefas de manutenção |
| `perf` | Melhoria de performance |
| `ci` | Configuração de CI/CD |
| `build` | Alterações no sistema de build |

### 2.5 Regras Técnicas Imutáveis

- **Target Framework**: .NET 8.0 (atualizar somente quando houver LTS mais recente)
- **Nullable Reference Types**: Habilitado (`<Nullable>enable</Nullable>`)
- **Implicit Usings**: Habilitado (`<ImplicitUsings>enable</ImplicitUsings>`)
- **Documentação XML**: Habilitada (`<GenerateDocumentationFile>true</GenerateDocumentationFile>`)
- **Nunca expor credenciais** em código fonte — usar User Secrets ou variáveis de ambiente
- **Sempre documentar endpoints** com XML comments e Swagger annotations
- **Sempre logar operações** na tabela `LogApi`

### 2.6 Regras de Versionamento e Git (Imutáveis)

> 🔒 **Estas regras são OBRIGATÓRIAS e devem ser seguidas em TODA sessão de trabalho.**

| # | Regra | Descrição |
| - | ----- | --------- |
| 1 | **Commit obrigatório** | Toda sessão que crie ou modifique código/documentação **DEVE** terminar com commit local E push remoto para o GitHub. Nunca deixar alterações apenas locais. |
| 2 | **Push sempre após commit** | O commit local **DEVE** ser seguido de `git push origin <branch>` imediatamente. Código não sincronizado com o remoto é considerado trabalho perdido. |
| 3 | **Formato de commit** | Sempre usar o padrão semântico: `tipo(escopo): descrição em português com acento` (ver seção 2.4). |
| 4 | **Mensagem de commit para o usuário** | Ao finalizar a sessão, a LLM **DEVE** fornecer a mensagem de commit formatada para o usuário colar no Git Changes do Visual Studio. |
| 5 | **Aviso de fim de sessão** | A LLM **DEVE** avisar explicitamente que a sessão foi finalizada antes de apresentar a mensagem de commit. |

### 2.7 Regras de Documentação Viva (Imutáveis)

> 📝 **A documentação NUNCA pode ficar desatualizada. É um artefato vivo.**

| # | Regra | Descrição |
| - | ----- | --------- |
| 1 | **Auto-atualização obrigatória** | Qualquer alteração em código, arquitetura, dependências, endpoints, modelos ou configurações **DEVE** ser refletida imediatamente neste arquivo `context.md`. Documentação desatualizada é considerada um **bug crítico**. |
| 2 | **Histórico de commits** | A Seção 16 (Histórico de Commits) **DEVE** ser atualizada a cada commit com: data, hash resumido, tipo e descrição. |
| 3 | **Pendências atualizadas** | A Seção 15 (Pendências e Melhorias) **DEVE** refletir o estado real do projeto. Itens concluídos devem ser marcados como `✅ Concluído` com a data. |
| 4 | **Versão do context.md** | O campo `Versão do context.md` no rodapé **DEVE** ser incrementado a cada alteração neste arquivo (SemVer: MAJOR.MINOR.PATCH). |
| 5 | **Data de atualização** | O campo `Última atualização` no rodapé **DEVE** conter a data/hora da última modificação no fuso de Brasília. |
| 6 | **Fonte única de verdade** | Este arquivo é a **fonte única de verdade** sobre a solução. Qualquer LLM que leia este arquivo **DEVE** conseguir reconstruir o entendimento completo do estado atual do projeto, incluindo pendências, melhorias e decisões técnicas. |

### 2.8 Regras de Segurança do Processo (Imutáveis)

> 🛡️ **Garantias mínimas de segurança, qualidade e rastreabilidade.**

| # | Regra | Descrição |
| - | ----- | --------- |
| 1 | **Build obrigatório** | Antes de qualquer commit, o projeto **DEVE** compilar com sucesso (`dotnet build` sem erros). Nunca commitar código que não compila. |
| 2 | **Testes antes de commit** | Quando existirem testes no projeto, eles **DEVEM** passar antes de qualquer commit. Nunca commitar com testes falhando. |
| 3 | **Sem dados sensíveis no repositório** | Credenciais, senhas, tokens, chaves de API e connection strings de produção **NUNCA** devem ser commitados. Usar User Secrets, variáveis de ambiente ou Azure Key Vault. |
| 4 | **Revisão antes de alterar** | Antes de modificar qualquer arquivo, a LLM **DEVE** ler o conteúdo atual do arquivo para entender o contexto e evitar regressões. |
| 5 | **Alterações mínimas** | Fazer apenas as modificações necessárias para atingir o objetivo. Não refatorar código que não está no escopo da tarefa sem aprovação explícita do usuário. |
| 6 | **Rastreabilidade** | Toda alteração deve ser rastreável: commit semântico → histórico no context.md → código fonte. Deve ser possível entender o "porquê" de cada mudança. |
| 7 | **Backup mental** | Ao iniciar uma nova sessão, a LLM **DEVE** ler `docs/context.md` para restaurar o contexto completo do projeto. Este arquivo é a "memória persistente" entre sessões. |

### 2.9 Regras de Testes Obrigatórios (Imutáveis)

> 🧪 **Nenhuma alteração de código pode ser considerada concluída sem testes.**

| # | Regra | Descrição |
| - | ----- | --------- |
| 1 | **Testes são obrigatórios** | Toda alteração de código (novo endpoint, refatoração, correção de bug) **DEVE** possuir testes correspondentes no projeto `SAP.Tests`. Código sem teste é considerado **incompleto**. |
| 2 | **Testes antes de commit** | Todos os testes existentes **DEVEM** passar (`dotnet test` sem falhas) antes de qualquer commit. Commitar com testes falhando é **proibido**. |
| 3 | **Cobertura mínima** | Novos métodos públicos **DEVEM** ter pelo menos um teste unitário que valide o caminho feliz (sucesso) e um que valide o caminho de erro (falha esperada). |
| 4 | **Testes de regressão** | Ao corrigir um bug, **DEVE** ser criado um teste que reproduza o cenário do bug antes da correção, garantindo que o problema não retorne. |
| 5 | **Ordem de execução** | O fluxo obrigatório é: `dotnet build` ✅ → `dotnet test` ✅ → `git commit` → `git push`. Nunca pular a etapa de testes. |
| 6 | **Projeto de testes** | Enquanto o projeto `SAP.Tests` não existir, a primeira tarefa de qualquer sprint de código **DEVE** ser criá-lo (BACKLOG-003). Nenhuma melhoria de código pode ser iniciada sem o projeto de testes disponível. |

### 2.10 Regras de Planejamento Antes da Execução (Imutáveis)

> 🎯 **Pensar primeiro, agir depois. Alterações estruturais ou de grande impacto exigem plano formal.**

| # | Regra | Descrição |
| - | ----- | --------- |
| 1 | **Classificação de impacto** | Antes de iniciar qualquer tarefa, a LLM **DEVE** classificar o impacto: **Baixo** (alteração isolada em 1-2 arquivos), **Médio** (alteração em 3+ arquivos ou nova funcionalidade), **Alto** (alteração estrutural, refatoração de arquitetura, mudança de padrão). |
| 2 | **Plano obrigatório para impacto Médio/Alto** | Tarefas de impacto Médio ou Alto **DEVEM** ter um plano de ação documentado ANTES de qualquer alteração no código. O plano deve ser apresentado ao usuário para aprovação. |
| 3 | **Estrutura do plano de ação** | O plano **DEVE** conter: (a) **Objetivo** — o que será feito e por quê; (b) **Arquivos afetados** — lista completa de arquivos que serão criados, modificados ou removidos; (c) **Riscos** — o que pode quebrar; (d) **Testes** — quais testes serão criados/executados para validar; (e) **Rollback** — como reverter caso algo dê errado. |
| 4 | **Aprovação antes de executar** | Para tarefas de impacto Alto, o plano **DEVE** ser aprovado pelo usuário antes da execução. A LLM **NÃO DEVE** iniciar alterações estruturais sem aprovação explícita. |
| 5 | **Execução incremental** | Alterações de impacto Alto **DEVEM** ser executadas em passos incrementais: uma mudança por vez, com build + teste entre cada passo. Nunca aplicar todas as mudanças de uma vez. |
| 6 | **Checkpoint de validação** | Após cada passo incremental: (a) `dotnet build` deve passar; (b) `dotnet test` deve passar; (c) funcionalidades existentes não devem ter regressão. Se qualquer validação falhar, **REVERTER** a última alteração antes de continuar. |
| 7 | **Documentação do plano executado** | Após conclusão de uma tarefa de impacto Alto, o plano executado **DEVE** ser registrado no `docs/adr.md` como decisão arquitetural para rastreabilidade futura. |

---

## 3. Arquitetura e Estrutura do Projeto

```
Integracao.SAP/
├── docs/                              # 📚 Documentação do projeto
│   ├── context.md                     # 🧠 Memória principal (fonte única de verdade)
│   ├── backlog.md                     # 📋 Backlog priorizado de melhorias
│   ├── adr.md                         # 🏗️ Decisões arquiteturais (ADR)
│   ├── seguranca.md                   # 🔒 Guia de segurança e vulnerabilidades
│   └── contribuicao.md                # 📐 Guia de contribuição
├── SAP/                               # 🏗️ Projeto principal (Web API)
│   ├── Controllers/                   # 🎮 Endpoints da API REST
│   │   ├── Auth_TokenController.cs    #     Autenticação JWT
│   │   ├── RFC_xxx_*.cs               #     Endpoints que chamam RFCs SAP
│   │   ├── TAB_xxx_*.cs               #     Endpoints que leem tabelas SAP
│   │   └── ZSY_000_LogApisController  #     Endpoint de log
│   ├── Helpers/                       # 🛠️ Utilitários
│   │   └── ConvertStringToJson.cs     #     Conversão de dados
│   ├── Migrations/                    # 🗃️ Migrations do EF Core (SQLite)
│   ├── Model/                         # 📦 Modelos de dados
│   │   ├── IntegrationDBContext.cs    #     DbContext (EF Core)
│   │   ├── Log.cs                     #     Modelo de log (LogApi)
│   │   ├── Users.cs                   #     Modelo de usuário
│   │   ├── RFC.cs                     #     Modelos RFC (RFCMap, RFCCampoValor)
│   │   ├── OBJReturn.cs               #     Objeto de retorno padrão
│   │   ├── Retorno.cs                 #     Modelo de retorno simples
│   │   ├── MODEL_ZSDFV_RFC_*.cs       #     Modelos específicos de cada RFC
│   │   └── PEDIDO/                    #     Modelos específicos de pedido
│   │       ├── MODEL_ZSDFV_RFC_GET_PEDIDO.cs
│   │       ├── MODEL_ZSDFV_RFC_PUT_PEDIDO.cs
│   │       ├── MODEL_ZSDFV_RFC_UPD_PEDIDO.cs
│   │       └── MODEL_ZSDFV_RFC_DEL_PEDIDO.cs
│   ├── SAPERPConnect/                 # 🔌 Camada de conexão com SAP
│   │   ├── vg.cs                      #     Variáveis globais de conexão
│   │   ├── AppSettings.cs             #     Configurações da aplicação
│   │   ├── RFCs/                      #     Chamadas RFC ao SAP
│   │   │   ├── ZSDFV_RFC_GERAL.cs     #     RFC genérica (leitura de tabelas RFC)
│   │   │   ├── ZSDFV_RFC_GET_*.cs     #     RFCs de leitura (GET)
│   │   │   ├── ZSDFV_RFC_PUT_*.cs     #     RFCs de criação (PUT/POST)
│   │   │   ├── ZSDFV_RFC_UPD_*.cs     #     RFCs de atualização (UPDATE)
│   │   │   ├── ZSDFV_RFC_DEL_*.cs     #     RFCs de exclusão (DELETE)
│   │   │   └── ValidaJson.cs          #     Validação de campos JSON
│   │   └── Tables/                    #     Leitura direta de tabelas SAP
│   │       ├── SAPReadTableGeneral.cs #     Leitor genérico de tabelas
│   │       └── SAPTestTable.cs        #     Tabela de teste
│   ├── Program.cs                     # 🚀 Entry point da aplicação
│   ├── Startup.cs                     # ⚙️ Configuração de serviços e middleware
│   ├── appsettings.json               # 📋 Configurações por ambiente
│   └── SAP.csproj                     # 📦 Arquivo de projeto
├── SAP.Tests/                         # 🧪 Projeto de testes (xUnit)
│   ├── Unit/                          #     Testes unitários
│   │   ├── Helpers/                   #     Testes de ConvertStringToJson
│   │   ├── Validators/                #     Testes de ValidaJson
│   │   └── Models/                    #     Testes de modelos
│   ├── Integration/                   #     Testes de integração
│   │   ├── Controllers/               #     Testes de endpoints
│   │   └── SAPConnect/                #     Testes de conexão SAP (mock)
│   └── SAP.Tests.csproj               # 📦 Arquivo de projeto de testes
└── Integracao.SAP.Gamatec.AdmVendas.sln # 🏠 Arquivo de solução
```

### Convenção de Nomes dos Controllers

| Prefixo | Tipo | Descrição |
| ------- | ---- | --------- |
| `RFC_xxx_` | RFC Call | Chama uma função RFC no SAP |
| `TAB_xxx_` | Table Read | Lê uma tabela diretamente no SAP |
| `Auth_` | Autenticação | Gerencia tokens JWT |
| `ZSY_` | Sistema | Funcionalidades de sistema (log) |

O número `xxx` serve como **código de ordenação** dos endpoints.

---

## 4. Camadas e Responsabilidades

```
┌─────────────────────────────────────────┐
│            GAMATEC (Consumidor)          │
└────────────────┬────────────────────────┘
                 │ HTTP REST + JWT
┌────────────────▼────────────────────────┐
│          Controllers (API REST)          │
│  - Recebe requisições HTTP               │
│  - Valida parâmetros                     │
│  - Retorna JSON                          │
└────────────────┬────────────────────────┘
                 │
┌────────────────▼────────────────────────┐
│        SAPERPConnect (Camada SAP)        │
│  - RFCs/: Chamadas RFC ao SAP            │
│  - Tables/: Leitura direta de tabelas    │
│  - vg.cs: Variáveis globais de conexão   │
│  - ValidaJson: Validação de entrada      │
└────────────────┬────────────────────────┘
                 │ ERPConnect (RFC/BAPI)
┌────────────────▼────────────────────────┐
│           SAP S/4 HANA (ERP)             │
│  - Tabelas: MARA, KNA1, VBAK, etc.      │
│  - RFCs: ZSDFV_RFC_*                     │
└──────────────────────────────────────────┘
```

### Responsabilidade de Cada Camada

| Camada | Responsabilidade | Não Deve |
| ------ | ---------------- | -------- |
| **Controllers** | Receber HTTP, validar entrada, montar parâmetros, retornar JSON | Conectar diretamente ao SAP |
| **SAPERPConnect/RFCs** | Executar chamadas RFC, tratar retornos SAP | Conter lógica de HTTP |
| **SAPERPConnect/Tables** | Ler tabelas SAP via ReadTable | Conter lógica de negócio |
| **Model** | Definir estruturas de dados (DTOs, entidades) | Conter lógica de negócio |
| **Helpers** | Utilitários de conversão e formatação | Conter lógica de negócio |

---

## 5. Padrões e Convenções de Código

### 5.1 Estilo de Código (C#)

```
Indentação:        TABs (padrão Visual Studio)
Encoding:          UTF-8 com BOM
Line ending:       CRLF (Windows)
Chaves:            Nova linha (Allman style)
Namespaces:        SAP.* (raiz do projeto)
```

### 5.2 Padrão de Controller

```csharp
// Convenção existente no projeto:
[Route("api/[controller]")]
[ApiController]
[Authorize(Roles = "Administrator,System")]
public class RFC_xxx_NomeController : ControllerBase
{
    /// <summary>
    /// *** TITULO EM CAIXA ALTA ***
    /// </summary>
    /// <remarks>
    /// Documentação detalhada com tabelas Markdown
    /// </remarks>
    [HttpPost]
    public IActionResult NomeDoMetodo([FromBody] ModeloEntrada entrada)
    {
        // 1. Validar entrada
        // 2. Montar parâmetros para RFC/Tabela
        // 3. Chamar SAPERPConnect
        // 4. Tratar retorno
        // 5. Retornar JSON
    }
}
```

### 5.3 Padrão de Retorno da API

O objeto de retorno padrão é `OBJReturn`:

```csharp
public class OBJReturn
{
    public string DocNumber { get; set; }       // Número do documento (quando aplicável)
    public string Message { get; set; }         // Mensagem de retorno
    public List<string> ErrorMsg { get; set; }  // Lista de erros
    public List<DataTable> Table { get; set; }  // Tabelas de dados retornadas
    public Int32 StCode { get; set; }           // HTTP Status Code
}
```

### 5.4 Padrão de Chamada RFC

```csharp
// 1. Criar lista de campos obrigatórios
List<string> parametrosObrigatorios = new List<string>();
parametrosObrigatorios.Add($"I_CAMPO,{valor}");

// 2. Criar lista de todos os parâmetros
List<string> todoParametros = new List<string>();
todoParametros.Add($"I_CAMPO,{valor},   ");         // sem padding
todoParametros.Add($"I_CAMPO,{valor}, 10");          // com padding left de 10

// 3. Chamar RFC genérica
var retorno = ZSDFV_RFC_GERAL.Get_RFC_Geral_Tabela(
    "ZSDFV_RFC_NOME",           // Nome da RFC
    "E_ZSDFV_TABELA",           // Tabela de retorno
    parametrosObrigatorios,
    todoParametros
);
```

### 5.5 Padrão de Leitura de Tabela SAP

```csharp
// 1. Nome da tabela
string nomeTabela = "NOME_TABELA";

// 2. Campos desejados
List<string> campos = new List<string> { "CAMPO1", "CAMPO2" };

// 3. Filtros
List<string> filtros = new List<string> { "CAMPO1 LIKE '%valor%'" };

// 4. Chamar leitura
var retorno = SAPReadTableGeneral.Get_Table_General(nomeTabela, campos, filtros);
```

---

## 6. Tecnologias e Dependências

### 6.1 Stack Principal

| Tecnologia | Versão | Propósito |
| ---------- | ------ | --------- |
| .NET | 8.0 | Framework base |
| ASP.NET Core | 8.0 | Web API |
| ERPConnect | - | Conexão SAP RFC/BAPI |
| Entity Framework Core | 8.0.20 | ORM (SQLite local) |
| Swashbuckle | 9.0.4 | Swagger/OpenAPI |
| JWT Bearer | 8.0.20 | Autenticação |

### 6.2 Pacotes NuGet

| Pacote | Versão | Uso |
| ------ | ------ | --- |
| `Azure.Identity` | 1.17.1 | Identidade Azure |
| `MessagePack` | 3.1.4 | Serialização binária |
| `Microsoft.AspNetCore.Authentication.JwtBearer` | 8.0.20 | Autenticação JWT |
| `Microsoft.Data.SqlClient` | 6.1.1 | Cliente SQL Server |
| `Microsoft.EntityFrameworkCore` | 8.0.20 | ORM |
| `Microsoft.EntityFrameworkCore.Sqlite` | 8.0.20 | Provider SQLite |
| `Microsoft.EntityFrameworkCore.SqlServer` | 8.0.20 | Provider SQL Server |
| `Microsoft.IdentityModel.JsonWebTokens` | 8.14.0 | Tokens JWT |
| `Swashbuckle.AspNetCore` | 9.0.4 | Swagger |
| `System.Configuration.ConfigurationManager` | 9.0.0 | Configuração |

---

## 7. Ambientes SAP

| Ambiente | Chave Config | IP | System Number | Client | Uso |
| -------- | ------------ | -- | ------------- | ------ | --- |
| **Produção S/4** | `SAP_PRD_S4` | `10.240.51.250` | `00` | `100` | Ambiente produtivo |
| **Qualidade S/4** | `SAP_QAS_S4` | `10.240.51.93` | `00` | `100` | Testes e homologação |
| **Desenvolvimento S/4** | `SAP_DEV_S4` | `10.240.50.57` | `00` | `110` | Desenvolvimento |
| **Qualidade ECC** | `SAP_QAS_ECC` | `10.240.51.93` | `00` | `100` | SAP ECC (legado) |

> O ambiente ativo é definido pela chave `"Ambiente"` no `appsettings.json`.

---

## 8. Autenticação e Segurança

### Fluxo de Autenticação

```
1. Cliente envia POST /api/Auth_Token com credenciais
2. API valida credenciais
3. API gera token JWT com claims (Name, Role)
4. Cliente usa token no header: Authorization: Bearer <token>
5. Endpoints protegidos validam o token automaticamente
```

### Configuração JWT

| Parâmetro | Valor |
| --------- | ----- |
| Issuer | `integracao.net` |
| Algoritmo | HMAC SHA256 |
| Valida Issuer | Sim |
| Valida Audience | Sim |
| Valida Lifetime | Sim |
| Roles | `Administrator`, `System` |

---

## 9. Catálogo de APIs (Controllers)

### 9.1 Autenticação

| Controller | Método | Descrição |
| ---------- | ------ | --------- |
| `Auth_TokenController` | POST | Gera token JWT |

### 9.2 Consultas RFC (RFC_xxx)

| Controller | Código | Descrição |
| ---------- | ------ | --------- |
| `RFC_010_ConsultaGrupoDinamico` | 010 | Grupo dinâmico |
| `RFC_020_ConsultaCondicaoDePagamento` | 020 | Condição de pagamento |
| `RFC_030_ConsultaCFCliente` | 030 | Classificação fiscal do cliente |
| `RFC_040_ConsultaCFMaterial` | 040 | Classificação fiscal do material |
| `RFC_050_ConsultaICMSGeral` | 050 | ICMS geral |
| `RFC_060_ConsultaICMSExcecaoDinamica` | 060 | ICMS exceção dinâmica |
| `RFC_070_ConsultaICMSExcecaoMaterial` | 070 | ICMS exceção por material |
| `RFC_080_ConsultaICMSSubistTributariaGeral` | 080 | ICMS ST geral |
| `RFC_090_ConsultaICMSSubistTributariaDinamica` | 090 | ICMS ST dinâmica |
| `RFC_100_ConsultaICMSSubistTributariaMaterial` | 100 | ICMS ST por material |
| `RFC_110_ConsultaIPIGeral` | 110 | IPI geral |
| `RFC_120_ConsultaIPIDinamica` | 120 | IPI dinâmica |
| `RFC_130_ConsultaIPIMaterial` | 130 | IPI por material |
| `RFC_140_ConsultaHistoricoDePrecoDoCliente` | 140 | Histórico de preço |
| `RFC_400_ConsultaCliente` | 400 | Dados do cliente |
| `RFC_410_ConsultaProduto` | 410 | Dados do produto |
| `RFC_420_ConsultaDuplicatasEmAberto` | 420 | Duplicatas em aberto |
| `RFC_430_ConsultaRegistrosPendentesFaturados` | 430 | Registros pendentes/faturados |
| `RFC_440_ConsultaRegistrosFaturamentoLiquido` | 440 | Faturamento líquido |
| `RFC_450_ConsultaMovimentoDia` | 450 | Movimento do dia |
| `RFC_460_ConsultaFaturamento` | 460 | Faturamento |
| `RFC_470_ConsultaDuplicataMovimentoDia` | 470 | Duplicata movimento dia |
| `RFC_500_Pedido` | 500 | CRUD de pedidos |
| `RFC_510_Cliente` | 510 | Criação de cliente |
| `RFC_520_AtualizaControleDeCredito` | 520 | Atualização controle crédito |
| `RFC_530_RelatorioDeComissaoRepresentantes` | 530 | Relatório de comissão |
| `RFC_540_CartaoCielo` | 540 | Integração Cielo |
| `RFC_550_PedidoRVT` | 550 | Pedido RVT |

### 9.3 Consultas de Tabela (TAB_xxx)

| Controller | Código | Descrição |
| ---------- | ------ | --------- |
| `TAB_010_ConsultaEmpresa` | 010 | Empresas |
| `TAB_020_ConsultaCentro` | 020 | Centros |
| `TAB_030_ConsultaDeposito` | 030 | Depósitos |
| `TAB_040_ConsultaTipoDeOrdemDeVentas` | 040 | Tipos de ordem de venda |
| `TAB_050_ConsultaOrganizacaoDeVendas` | 050 | Organização de vendas |
| `TAB_060_ConsultaEscritorioDeVendas` | 060 | Escritórios de vendas |
| `TAB_070_ConsultaEquipeDeVendas` | 070 | Equipes de vendas |
| `TAB_080_ConsultaAreaControlCredito` | 080 | Área controle crédito |
| `TAB_090_ConsultaCanalDeDistribuicao` | 090 | Canais de distribuição |
| `TAB_100_ConsultaTipoDeMaterial` | 100 | Tipos de material |
| `TAB_110_ConsultaFuncaoParceiro` | 110 | Funções de parceiro |
| `TAB_120_ConsultaGrupoEstatisticoDoCliente` | 120 | Grupo estatístico |
| `TAB_130_ConsultaListaDePreco` | 130 | Lista de preço |
| `TAB_140_ConsultaEsquemaDeCalculoDoCliente` | 140 | Esquema de cálculo |
| `TAB_150_ConsultaGrupoDeCliente` | 150 | Grupo de cliente |
| `TAB_160_ConsultaGrupoDePrecoDoCliente` | 160 | Grupo de preço |
| `TAB_170_ConsultaGrupoSubstFiscal_ICMS_ST` | 170 | Grupo subst. fiscal ICMS ST |
| `TAB_180_ConsultaGrupoDeMercadoria` | 180 | Grupo de mercadoria |
| `TAB_190_ConsultaDireitoFiscal` | 190 | Direito fiscal |
| `TAB_200_ConsultaUnidadeMedida` | 200 | Unidades de medida |
| `TAB_210_ConsultaDomicilioFiscal` | 210 | Domicílio fiscal |
| `TAB_220_ConsultaDomicilioFiscalPorFaixaCEP` | 220 | Domicílio fiscal por CEP |
| `TAB_230_ConsultaListaClienteOrgVdas` | 230 | Lista cliente org. vendas |
| `TAB_240_ConsultaListaFamiliaProduto` | 240 | Família produto/grupo negócio |
| `TAB_250_ConsultaListaMaterialOrgVdas` | 250 | Material org. vendas |
| `TAB_260_ConsultaSetorDeAtividade` | 260 | Setor de atividade |
| `TAB_270_ConsultaReclassificacaoDeClientes` | 270 | Reclassificação clientes |
| `TAB_290_ConsultaCustoMaterial` | 290 | Custo material |
| `TAB_300_ConsultaHistoricoDePrecoPorUF` | 300 | Histórico preço por UF |
| `TAB_310_ConsultaMaiorPrecoPorCliente` | 310 | Maior preço por cliente |
| `TAB_320_ConsultaCondicaoPagamentoOrgOV` | 320 | Condição pagamento org. vendas |
| `TAB_340_ConsultaMotivoDocumentoDeVendas` | 340 | Motivo documento vendas |
| `TAB_350_ConsultaMotivoDoBloqueio` | 350 | Motivo do bloqueio |
| `TAB_360_ConsultaDocumentoDeFaturamento` | 360 | Documento de faturamento |
| `TAB_370_ConsultaListaRegioes` | 370 | Lista de regiões |
| `TAB_380_ConsultaListaTipoDePessoa` | 380 | Tipo de pessoa |
| `TAB_390_ConsultaPercentuaisDeComissao` | 390 | Percentuais de comissão |
| `TAB_400_ConsultaEquipVdsXEscritorio` | 400 | Equipe vendas × escritório |
| `TAB_410_ConsultaOrgVdsXCanalDistXSetorXEscritorio` | 410 | Org. vendas × canal × setor × escritório |
| `TAB_420_ConsultaOrgVdasXCanalDistXCentro` | 420 | Org. vendas × canal × centro |
| `TAB_430_ConsultaComissaoVariavel` | 430 | Comissão variável |
| `TAB_440_ConsultaEmailRepresentante` | 440 | E-mail representante |
| `TAB_450_ConsultaUFsSemCalculoDoDIFALPartilha` | 450 | UFs sem DIFAL partilha |
| `TAB_460_ConsultaMVACalculoAntICMSST` | 460 | MVA cálculo antecipado ICMS ST |
| `TAB_470_ConsultaMVACalculoAntICMSSTExcecao` | 470 | MVA cálculo ICMS ST exceção |

### 9.4 Sistema

| Controller | Descrição |
| ---------- | --------- |
| `ZSY_000_LogApis` | Consulta logs de chamadas à API |

---

## 10. Modelos de Dados

### 10.1 Modelos de Domínio SAP

| Modelo | Arquivo | Descrição |
| ------ | ------- | --------- |
| `MODEL_ZSDFV_RFC_GET_CLIENTE` | `Model/MODEL_ZSDFV_RFC_GET_CLIENTE.cs` | Consulta de cliente |
| `MODEL_ZSDFV_RFC_GET_PRODUTO` | `Model/MODEL_ZSDFV_RFC_GET_PRODUTO.cs` | Consulta de produto |
| `MODEL_ZSDFV_RFC_FATURAMENTO` | `Model/MODEL_ZSDFV_RFC_FATURAMENTO.cs` | Faturamento |
| `MODEL_ZSDFV_RFC_GET_FATURAM_LIQUIDO` | `Model/MODEL_ZSDFV_RFC_GET_FATURAM_LIQUIDO.cs` | Faturamento líquido |
| `MODEL_ZSDFV_RFC_GET_DUPLICATA` | `Model/MODEL_ZSDFV_RFC_GET_DUPLICATA.cs` | Duplicatas |
| `MODEL_ZSDFV_RFC_GET_CLIENTE_MVTO_DIA` | `Model/MODEL_ZSDFV_RFC_GET_CLIENTE_MVTO_DIA.cs` | Movimento dia |
| `MODEL_ZSDFV_RFC_GET_DUPL_MOVTO_DIA` | `Model/MODEL_ZSDFV_RFC_GET_DUPL_MOVTO_DIA.cs` | Duplicata movimento dia |
| `MODEL_ZSDFV_RFC_GET_PED_PEN_FATURADO` | `Model/MODEL_ZSDFV_RFC_GET_PED_PEN_FATURADO.cs` | Pedidos pendentes faturados |

### 10.2 Modelos de Pedido

| Modelo | Arquivo | Operação |
| ------ | ------- | -------- |
| `MODEL_ZSDFV_RFC_GET_PEDIDO` | `Model/PEDIDO/MODEL_ZSDFV_RFC_GET_PEDIDO.cs` | Leitura |
| `MODEL_ZSDFV_RFC_PUT_PEDIDO` | `Model/PEDIDO/MODEL_ZSDFV_RFC_PUT_PEDIDO.cs` | Criação |
| `MODEL_ZSDFV_RFC_UPD_PEDIDO` | `Model/PEDIDO/MODEL_ZSDFV_RFC_UPD_PEDIDO.cs` | Atualização |
| `MODEL_ZSDFV_RFC_DEL_PEDIDO` | `Model/PEDIDO/MODEL_ZSDFV_RFC_DEL_PEDIDO.cs` | Exclusão |

### 10.3 Modelos Infraestrutura

| Modelo | Descrição |
| ------ | --------- |
| `OBJReturn` | Objeto de retorno padrão (Message, Table, StCode, ErrorMsg) |
| `RFCMap` | Mapeamento de campos RFC |
| `RFCCampoValor` | Par campo/valor para RFC |
| `LogApi` | Registro de log de chamadas API |
| `User` | Modelo de autenticação |

---

## 11. Banco de Dados Local

### SQLite — Log de APIs

| Campo | Tipo | Descrição |
| ----- | ---- | --------- |
| `LogId` | int (PK) | Identificador único |
| `Date` | DateTime | Data/hora da chamada |
| `ApiToken` | string | Token utilizado |
| `ApiName` | string | Nome da API chamada |
| `ApiAction` | string | Ação executada |
| `AppFilter` | string | Filtros aplicados |
| `AppReturnRegisterNumber` | string | Quantidade de registros retornados |
| `UserName` | string | Usuário que realizou a chamada |

> **Connection String**: `Data Source=DbIntegracaoSAP.db`

---

## 12. Fluxo de Dados

### 12.1 Fluxo de Consulta (GET/POST para leitura)

```
GAMATEC → POST /api/RFC_400_ConsultaCliente
    → Auth_TokenController valida JWT
    → RFC_400_ConsultaClienteController recebe JSON
    → Valida campos obrigatórios
    → Monta List<string> de parâmetros
    → ZSDFV_RFC_GERAL.Get_RFC_Geral_Tabela()
        → ERPConnect abre conexão R3
        → Executa RFC no SAP
        → Retorna DataTable
    → Controller converte para JSON
    → Loga em LogApi (SQLite)
    → Retorna JSON ao GAMATEC
```

### 12.2 Fluxo de Escrita (POST para criação/atualização)

```
GAMATEC → POST /api/RFC_500_Pedido
    → Auth valida JWT
    → Controller recebe JSON complexo
    → ValidaJson.DataFildValidate() valida cada campo
    → Monta estruturas RFC (Tables + Structures)
    → ZSDFV_RFC_PUT_PEDIDO.Put_RFC_Pedido()
        → ERPConnect abre conexão R3
        → Popula Tables e Structures da RFC
        → Executa RFC no SAP
        → Retorna número do documento + mensagens
    → Loga em LogApi
    → Retorna resultado ao GAMATEC
```

---

## 13. Guia de Desenvolvimento

### 13.1 Princípios (Clean Code)

1. **Nomes significativos** — Variáveis e métodos devem ter nomes autoexplicativos em português
2. **Funções pequenas** — Cada método deve fazer UMA coisa
3. **DRY (Don't Repeat Yourself)** — Reutilizar `ZSDFV_RFC_GERAL` para chamadas RFC genéricas
4. **KISS (Keep It Simple)** — Preferir soluções simples sobre complexas
5. **Fail Fast** — Validar entrada o mais cedo possível

### 13.2 Padrões de Projeto em Uso

| Padrão | Onde | Descrição |
| ------ | ---- | --------- |
| **Repository (implícito)** | `SAPERPConnect/` | Abstrai acesso ao SAP |
| **DTO (Data Transfer Object)** | `Model/` | Modelos de entrada/saída sem lógica |
| **Facade** | `ZSDFV_RFC_GERAL` | Interface simplificada para chamadas RFC |
| **Strategy (implícito)** | Controllers RFC vs TAB | Diferentes estratégias de acesso a dados |
| **Singleton (estático)** | `vg.cs` | Variáveis globais de conexão |

### 13.3 Padrões Recomendados para Evolução

| Padrão | Aplicação Sugerida |
| ------ | ------------------- |
| **Dependency Injection** | Injetar serviços SAP nos controllers |
| **Repository Pattern** | Abstrair camada SAP com interfaces |
| **Unit of Work** | Agrupar operações transacionais |
| **CQRS** | Separar leitura (TAB/RFC GET) de escrita (RFC PUT/UPD/DEL) |
| **Middleware** | Centralizar logging e tratamento de erros |
| **Options Pattern** | Substituir `vg.cs` por `IOptions<SapConfig>` |

### 13.4 DDD — Mapeamento de Domínios

| Domínio | Contexto Delimitado | Controllers |
| ------- | ------------------- | ----------- |
| **Comercial** | Pedidos, clientes, produtos | RFC_400, RFC_410, RFC_500, RFC_510, RFC_550 |
| **Fiscal** | ICMS, IPI, ST, MVA, DIFAL | RFC_050–130, TAB_170, TAB_450–470 |
| **Financeiro** | Duplicatas, faturamento, crédito, comissão | RFC_420–470, RFC_520, RFC_530 |
| **Organizacional** | Empresas, centros, org. vendas, escritórios | TAB_010–090 |
| **Cadastro** | Materiais, grupos, classificações | TAB_100–260 |
| **Pagamentos** | Cartão Cielo | RFC_540 |

---

## 14. Guia de Testes (TDD)

### 14.1 Estado Atual

> ✅ **Projeto de testes `SAP.Tests` criado e operacional.**

| Dado | Valor |
| ---- | ----- |
| **Projeto** | `SAP.Tests/SAP.Tests.csproj` |
| **Framework** | xUnit 2.9.3 + .NET 8.0 |
| **Total de testes** | 54 |
| **Cobertura** | `ValidaJson` (7) + `ConvertStringToJson` (8) + `OBJReturn` (6) + `RFCMap/RFCCampoValor` (6) + `LogApi/User/AppSettings` (9) + `Modelos SAP` (8) + `IntegrationDBContext` (6) |
| **Status** | ✅ Todos passando |

### 14.2 Estrutura Atual

```
SAP.Tests/
├── Unit/                          # Testes unitários
│   ├── Helpers/                   # Testes de ConvertStringToJson (8 testes)
│   │   └── ConvertStringToJsonTests.cs
│   ├── Validators/                # Testes de ValidaJson (7 testes)
│   │   └── ValidaJsonTests.cs
│   └── Models/                    # Testes de modelos (29 testes)
│       ├── OBJReturnTests.cs      #   OBJReturn (6 testes)
│       ├── RFCModelsTests.cs      #   RFCMap + RFCCampoValor (6 testes)
│       ├── InfraModelTests.cs     #   LogApi + User + AppSettings (9 testes)
│       └── SAPDomainModelTests.cs #   Modelos de domínio SAP (8 testes)
├── Integration/                   # Testes de integração
│   ├── IntegrationDBContextTests.cs # CRUD LogApi com EF Core InMemory (6 testes)
│   ├── Controllers/               # [Futuro] Testes de endpoints
│   └── SAPConnect/                # [Futuro] Testes de conexão SAP (mock)
└── SAP.Tests.csproj
```

### 14.3 Prioridades de Teste

1. **Alta**: Validação de JSON (`ValidaJson.DataFildValidate`)
2. **Alta**: Conversão de dados (`ConvertStringToJson`)
3. **Média**: Endpoints de criação/atualização de pedidos
4. **Média**: Endpoints de criação/atualização de clientes
5. **Baixa**: Endpoints de consulta (leitura)

---

## 15. Pendências e Melhorias

> 📋 **Detalhes completos, critérios de aceite e estimativas**: consultar [`docs/backlog.md`](backlog.md)
> 🔒 **Vulnerabilidades de segurança**: consultar [`docs/seguranca.md`](seguranca.md)
> 🏗️ **Decisões arquiteturais**: consultar [`docs/adr.md`](adr.md)

### 15.1 Pendências Técnicas (Tech Debt)

| # | Backlog | Prioridade | Descrição | Status |
| - | ------- | ---------- | --------- | ------ |
| 1 | BACKLOG-001 | 🔴 Crítica | Credenciais hardcoded em `Auth_TokenController` (usuário/senha fixos) | ⬜ Não iniciado |
| 2 | BACKLOG-002 | 🔴 Crítica | Credenciais SAP em `appsettings.json` sem criptografia | ⬜ Não iniciado |
| 3 | BACKLOG-003 | 🟠 Alta | Ausência de projeto de testes unitários | ✅ Concluído (2025-07-10) |
| 4 | BACKLOG-004 | 🟠 Alta | Ausência de tratamento global de exceções (middleware) | ⬜ Não iniciado |
| 5 | BACKLOG-005 | 🟡 Média | Classe `vg.cs` usa propriedades estáticas (não thread-safe) | ⬜ Não iniciado |
| 6 | BACKLOG-006 | 🟡 Média | Ausência de Dependency Injection na camada SAP | ⬜ Não iniciado |
| 7 | BACKLOG-007 | 🟡 Média | Ausência de health checks | ⬜ Não iniciado |
| 8 | BACKLOG-008 | 🟢 Baixa | Implementar logging estruturado com Serilog | ⬜ Não iniciado |
| 9 | BACKLOG-009 | 🟢 Baixa | Implementar Polly para resiliência em chamadas SAP | ⬜ Não iniciado |
| 10 | BACKLOG-010 | 🟢 Baixa | Implementar versionamento de API | ⬜ Não iniciado |
| 11 | BACKLOG-011 | 🟢 Baixa | Implementar rate limiting | ⬜ Não iniciado |
| 12 | BACKLOG-012 | 🟢 Baixa | Implementar cache para consultas de tabelas | ⬜ Não iniciado |

### 15.2 Roadmap de Sprints

| Sprint | Foco | Itens | Esforço |
| ------ | ---- | ----- | ------- |
| **Sprint 0** | 🔒 Segurança e Fundação | BACKLOG-001 a 004 | ~11h |
| **Sprint 1** | 🏗️ Arquitetura e Qualidade | BACKLOG-005 a 007 | ~17h |
| **Sprint 2** | 📊 Observabilidade e Resiliência | BACKLOG-008 a 012 | ~18h |

---

## 16. Histórico de Commits

> Atualize esta seção a cada commit relevante.

| Data | Hash | Tipo | Descrição |
| ---- | ---- | ---- | --------- |
| 2025-07-10 | `09ffe4a` | `docs` | Criação da pasta /docs e arquivo context.md com documentação completa da solução |
| 2025-07-10 | `60a212a` | `docs` | Adição das regras pétreas: Git obrigatório (local+remoto), documentação viva auto-atualizada e segurança do processo |
| 2025-07-10 | `ac4f986` | `docs` | Criação de backlog.md, adr.md, seguranca.md e contribuicao.md — estrutura completa de governança do projeto |
| 2025-07-10 | `6032836` | `docs` | Adição das regras pétreas 2.9 (testes obrigatórios) e 2.10 (planejamento antes da execução) |
| 2025-07-10 | `8b94c5d` | `docs` | Atualiza hash do commit 6032836 no histórico |
| 2025-07-10 | `8673d87` | `test` | BACKLOG-003: cria projeto SAP.Tests com 15 testes unitários (ValidaJson + ConvertStringToJson) |
| 2025-07-10 | `beb6bf6` | `docs` | Atualiza hash do commit 8673d87 no histórico |
| 2025-07-10 | `5bcf747` | `test` | Expande SAP.Tests de 15 para 54 testes: modelos, DTOs SAP, DataAnnotations e CRUD LogApi (EF InMemory) |
| 2025-07-10 | `3c3bebf` | `docs` | Atualiza hash do commit 5bcf747 no histórico |
| 2025-07-10 | `3e27b8a` | `chore` | Renomeia solução de Integracao.SAP.sln para Integracao.SAP.Gamatec.AdmVendas.sln |
| 2025-07-11 | `pendente` | `chore` | Migra repositório remoto de Integracao.SAP para Integracao.SAP.Gamatec.AdmVendas |

---

## 17. Troubleshooting

### Problemas Comuns

| Problema | Causa Provável | Solução |
| -------- | -------------- | ------- |
| Erro de conexão SAP | IP/porta incorretos ou SAP indisponível | Verificar `appsettings.json` e acessibilidade da rede |
| Token inválido | Token expirado ou chave incorreta | Gerar novo token via `/api/Auth_Token` |
| Erro 401 Unauthorized | Header Authorization ausente ou inválido | Enviar `Bearer <token>` no header |
| Campo obrigatório não preenchido | JSON de entrada incompleto | Verificar documentação do endpoint no Swagger |
| `LIC.SetLic` falha | Chave ERPConnect inválida | Verificar valor de `vg.KeyERP` |
| SQLite locked | Acesso concorrente ao banco | Reiniciar a aplicação |

### Como Executar Localmente

```bash
# 1. Restaurar pacotes
dotnet restore

# 2. Buildar
dotnet build

# 3. Executar
dotnet run --project SAP/SAP.csproj

# 4. Acessar Swagger
# http://localhost:5000/swagger
```

---

## 18. Referências

- [ASP.NET Core Documentation](https://learn.microsoft.com/aspnet/core)
- [Entity Framework Core](https://learn.microsoft.com/ef/core)
- [ERPConnect Documentation](https://help.theobald-software.com/en/erpconnect)
- [Swagger/OpenAPI](https://swagger.io/specification/)
- [Conventional Commits](https://www.conventionalcommits.org/pt-br/)
- [Clean Code (Robert C. Martin)](https://www.amazon.com.br/Clean-Code-Handbook-Software-Craftsmanship/dp/0132350882)

---

## 🤖 Instruções para LLMs

> **Este bloco define o comportamento OBRIGATÓRIO de qualquer LLM ao trabalhar com esta solução.**

### Ao Iniciar uma Sessão

1. **Ler `docs/context.md` PRIMEIRO** — Este arquivo é a memória persistente. Restaure todo o contexto antes de qualquer ação.
2. **Verificar o estado das pendências** (Seção 15) — Saber o que está pendente, em progresso e concluído.
3. **Verificar o último commit** (Seção 16) — Entender o que foi feito na sessão anterior.
4. **Confirmar o branch ativo** — Trabalhar sempre no branch correto.

### Durante a Sessão

5. **Respeitar TODAS as Regras Pétreas** (Seção 2) — São imutáveis, incluindo as seções 2.6 a 2.10.
6. **Usar a nomenclatura correta** — Identificadores SEM acento, textos COM acento (Seção 2.3).
7. **Seguir os padrões de código** existentes (Seção 5) — Não inventar padrões novos.
8. **Ler antes de alterar** — Sempre usar `get_file` antes de editar qualquer arquivo.
9. **Classificar impacto ANTES de agir** — Baixo/Médio/Alto. Impacto Médio ou Alto exige plano de ação formal (Seção 2.10).
10. **Plano antes de código** — Para alterações estruturais: documentar objetivo, arquivos afetados, riscos, testes e rollback. Apresentar ao usuário. Só executar após aprovação.
11. **Execução incremental** — Alterações de alto impacto devem ser feitas passo a passo, com build + teste entre cada passo.
12. **Build + Testes obrigatórios** — `dotnet build` ✅ → `dotnet test` ✅ antes de considerar qualquer tarefa concluída (Seção 2.9).
13. **Atualizar `context.md` em tempo real** — Qualquer alteração significativa deve ser refletida imediatamente neste arquivo.

### Ao Finalizar a Sessão

11. **Atualizar Seção 15** — Marcar itens concluídos, adicionar novos se necessário.
12. **Atualizar Seção 16** — Registrar o commit com data, hash, tipo e descrição.
13. **Incrementar versão** — Atualizar `Versão do context.md` no rodapé.
14. **Atualizar data** — Atualizar `Última atualização` no rodapé com data/hora de Brasília.
15. **Commit + Push** — Executar `git add`, `git commit` (semântico) e `git push origin <branch>`.
16. **Avisar o usuário** — Informar explicitamente: _"✅ Sessão finalizada."_
17. **Fornecer mensagem de commit** — Apresentar a mensagem formatada para o usuário colar no Git Changes do Visual Studio.

### Regras de Ouro para LLMs

| # | Regra |
| - | ----- |
| 🧠 | **Este arquivo É a memória.** Se não está aqui, não aconteceu. |
| 📝 | **Documentação desatualizada = bug crítico.** Trate com a mesma urgência. |
| 🔒 | **Nunca commitar sem build bem-sucedido.** |
| 🧪 | **Nunca commitar sem testes passando.** Build ✅ → Testes ✅ → Commit. |
| 🎯 | **Pensar antes de agir.** Impacto alto = plano formal → aprovação → execução incremental. |
| 🔄 | **Nunca deixar alterações apenas locais.** Push é obrigatório. |
| 🛡️ | **Nunca expor credenciais.** Nem em exemplos, nem em comentários. |
| ⚡ | **Alterações mínimas.** Não refatorar fora do escopo sem aprovação. |
| 🇧🇷 | **Tudo em português do Brasil.** Código, docs, commits, mensagens. |

---

> 📅 **Última atualização**: 2025-07-11 — Migra repositório remoto para Integracao.SAP.Gamatec.AdmVendas.
> 🔄 **Versão do context.md**: 1.7.0
