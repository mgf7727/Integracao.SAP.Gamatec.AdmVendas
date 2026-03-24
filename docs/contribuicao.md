# 📐 Guia de Contribuição — Integração SAP S/4 HANA

> **Este documento define o fluxo de trabalho para contribuir com o projeto.**
> Deve ser seguido por desenvolvedores humanos e LLMs.

---

## 1. Pré-requisitos

### Ferramentas

| Ferramenta | Versão Mínima | Obrigatório |
| ---------- | ------------- | ----------- |
| Visual Studio | 2022 17.8+ ou 2026 | Sim |
| .NET SDK | 8.0 | Sim |
| Git | 2.40+ | Sim |
| SQLite Browser | Qualquer | Opcional |

### Configuração Inicial

```bash
# 1. Clonar o repositório
git clone https://github.com/mgf7727/Integracao.SAP.git

# 2. Restaurar pacotes
dotnet restore

# 3. Configurar User Secrets (credenciais SAP)
dotnet user-secrets init --project SAP/SAP.csproj
dotnet user-secrets set "SAP_DEV_S4:Password" "SuaSenhaAqui" --project SAP/SAP.csproj
dotnet user-secrets set "SecurityKey" "SuaChaveJWTAqui" --project SAP/SAP.csproj

# 4. Buildar
dotnet build

# 5. Executar
dotnet run --project SAP/SAP.csproj
```

---

## 2. Fluxo de Trabalho

### 2.1 Para Cada Tarefa

```
1. Ler `docs/context.md` para entender o estado atual
2. Consultar `docs/backlog.md` para escolher a próxima tarefa
3. Criar branch (se necessário): `tipo/descricao-curta`
4. Implementar a mudança seguindo as Regras Pétreas
5. Buildar e verificar que não há erros
6. Executar testes (quando existirem)
7. Atualizar documentação (`context.md`, `backlog.md`)
8. Commit semântico + Push
```

### 2.2 Nomenclatura de Branches

| Tipo | Padrão | Exemplo |
| ---- | ------ | ------- |
| Feature | `feat/descricao` | `feat/health-checks` |
| Fix | `fix/descricao` | `fix/tratamento-excecao-rfc` |
| Docs | `docs/descricao` | `docs/atualiza-context` |
| Refactor | `refactor/descricao` | `refactor/di-camada-sap` |

---

## 3. Checklist de Qualidade (antes de cada commit)

### Obrigatório

- [ ] Projeto compila sem erros (`dotnet build`)
- [ ] Testes passando (quando existirem)
- [ ] Nenhuma credencial exposta no código
- [ ] Documentação atualizada (`context.md`)
- [ ] Commit semântico: `tipo(escopo): descrição`

### Recomendado

- [ ] Novos endpoints documentados com XML comments
- [ ] Novos modelos adicionados ao catálogo no `context.md`
- [ ] Decisões arquiteturais registradas no `adr.md`
- [ ] Vulnerabilidades verificadas no `seguranca.md`

---

## 4. Criando um Novo Endpoint (Passo a Passo)

### 4.1 Endpoint de Consulta RFC

```
1. Criar controller em SAP/Controllers/
   Nome: RFC_XXX_NomeDescritivo.cs
   Código XXX: próximo número disponível na sequência

2. Seguir o padrão existente:
   - [Route("api/[controller]")]
   - [ApiController]
   - [Authorize(Roles = "Administrator,System")]
   - Documentação XML com tabela de campos

3. Criar modelo em SAP/Model/ (se necessário)
   Nome: MODEL_ZSDFV_RFC_NOME.cs

4. Usar ZSDFV_RFC_GERAL.Get_RFC_Geral_Tabela() para a chamada

5. Atualizar docs/context.md:
   - Seção 9 (Catálogo de APIs)
   - Seção 10 (Modelos) se criou novo modelo
```

### 4.2 Endpoint de Consulta de Tabela

```
1. Criar controller em SAP/Controllers/
   Nome: TAB_XXX_NomeDescritivo.cs

2. Seguir o padrão existente

3. Usar SAPReadTableGeneral.Get_Table_General()

4. Atualizar docs/context.md Seção 9
```

---

## 5. Estrutura de Documentação (`/docs`)

```
docs/
├── context.md      # 🧠 Memória principal — estado completo da solução
├── backlog.md      # 📋 Backlog priorizado de melhorias
├── adr.md          # 🏗️ Decisões arquiteturais (ADR)
├── seguranca.md    # 🔒 Guia de segurança e vulnerabilidades
└── contribuicao.md # 📐 Este arquivo — guia de contribuição
```

| Arquivo | Quando Atualizar |
| ------- | ---------------- |
| `context.md` | A cada alteração em código, arquitetura, dependências ou configurações |
| `backlog.md` | Ao iniciar, concluir ou repriorizar itens do backlog |
| `adr.md` | Ao tomar ou alterar uma decisão arquitetural |
| `seguranca.md` | Ao identificar, corrigir ou mitigar vulnerabilidades |
| `contribuicao.md` | Ao alterar o processo de contribuição |

---

## 6. Padrões de Código (Resumo Rápido)

> Para detalhes completos, consultar `context.md` Seções 2 e 5.

```
✅ Identificadores:   Português SEM acento (PascalCase/camelCase)
✅ Textos humanos:     Português COM acento
✅ Indentação:         TABs
✅ Encoding:           UTF-8
✅ Commits:            tipo(escopo): descrição em português com acento
✅ Framework:          .NET 8.0
✅ Documentação XML:   Obrigatória em todos os endpoints
```

---

> 📅 **Última atualização**: 2025-07-10
> 🔄 **Versão**: 1.0.0
