# 🔒 Guia de Segurança — Integração SAP S/4 HANA

> **Este documento define as práticas de segurança obrigatórias do projeto.**
> Qualquer violação deve ser tratada com a mesma prioridade de um bug em produção.

---

## 1. Classificação de Dados Sensíveis

| Dado | Classificação | Onde Armazenar | Nunca Armazenar Em |
| ---- | ------------- | -------------- | ------------------ |
| Senhas SAP | 🔴 Crítico | User Secrets / Variáveis de ambiente | `appsettings.json`, código fonte |
| SecurityKey (JWT) | 🔴 Crítico | User Secrets / Variáveis de ambiente | `appsettings.json`, código fonte |
| KeyAPI | 🟠 Alto | User Secrets / Variáveis de ambiente | Código fonte |
| KeyERP (licença ERPConnect) | 🟠 Alto | User Secrets / Variáveis de ambiente | Código fonte |
| IPs de servidores SAP | 🟡 Médio | `appsettings.json` (aceitável) | Código fonte |
| Usuário SAP (login) | 🟡 Médio | `appsettings.json` (aceitável) | Código fonte |
| Connection strings | 🟡 Médio | User Secrets / Variáveis de ambiente | Código fonte |
| Credenciais de autenticação API | 🔴 Crítico | Banco de dados / Identity Provider | Código fonte |

---

## 2. Vulnerabilidades Conhecidas (Estado Atual)

> ⚠️ **Lista de vulnerabilidades identificadas que devem ser corrigidas.**

### 2.1 🔴 VULN-001: Credenciais hardcoded no `Auth_TokenController`

- **Arquivo**: `SAP/Controllers/Auth_TokenController.cs` (linhas 72 e 103)
- **Descrição**: Usuário e senha de autenticação fixos diretamente no código fonte
- **Impacto**: Qualquer pessoa com acesso ao repositório pode autenticar na API
- **Correção planejada**: BACKLOG-001
- **Mitigação temporária**: Repositório privado no GitHub

### 2.2 🔴 VULN-002: Senhas SAP em texto puro no `appsettings.json`

- **Arquivo**: `SAP/appsettings.json` (linhas 10, 22, 34, 47)
- **Descrição**: Senhas de todos os ambientes SAP (PRD, QAS, DEV, ECC) em texto puro
- **Impacto**: Acesso não autorizado ao SAP de produção
- **Correção planejada**: BACKLOG-002
- **Mitigação temporária**: Repositório privado no GitHub

### 2.3 🟠 VULN-003: SecurityKey JWT no `appsettings.json`

- **Arquivo**: `SAP/appsettings.json` (linha 2)
- **Descrição**: Chave de assinatura JWT em texto puro no arquivo de configuração
- **Impacto**: Permite forjar tokens JWT válidos
- **Correção planejada**: BACKLOG-002

### 2.4 🟡 VULN-004: Sem tratamento global de exceções

- **Descrição**: Stack traces podem ser expostos ao cliente em caso de exceção não tratada
- **Impacto**: Exposição de detalhes internos da aplicação
- **Correção planejada**: BACKLOG-004

---

## 3. Práticas Obrigatórias

### 3.1 Antes de Cada Commit

- [ ] Verificar que nenhum dado sensível foi adicionado ao staging
- [ ] Executar `git diff --staged` e revisar alterações em `appsettings.json`
- [ ] Nunca commitar arquivos `secrets.json` ou `.env`

### 3.2 Configuração de User Secrets (Desenvolvimento)

```bash
# Inicializar User Secrets (já configurado — UserSecretsId no .csproj)
dotnet user-secrets init --project SAP/SAP.csproj

# Definir credenciais SAP
dotnet user-secrets set "SAP_PRD_S4:Password" "SenhaSuperSecreta" --project SAP/SAP.csproj
dotnet user-secrets set "SecurityKey" "ChaveJWTSuperSecreta" --project SAP/SAP.csproj

# Listar secrets configurados
dotnet user-secrets list --project SAP/SAP.csproj
```

### 3.3 Verificação do `.gitignore`

Confirmar que os seguintes padrões estão no `.gitignore`:

```
# Secrets
**/secrets.json
**/*.env
**/appsettings.Development.json
**/appsettings.Local.json
```

---

## 4. Checklist de Segurança por Sprint

### Sprint 0 (Fundação)

- [ ] VULN-001 corrigida (credenciais hardcoded removidas)
- [ ] VULN-002 corrigida (senhas SAP movidas para User Secrets)
- [ ] VULN-003 corrigida (SecurityKey movida para User Secrets)
- [ ] `.gitignore` atualizado com padrões de secrets
- [ ] Repositório verificado para credenciais históricas (considerar rotacionar senhas)

### Sprint 1 (Arquitetura)

- [ ] VULN-004 corrigida (middleware de exceções)
- [ ] DI implementado para camada SAP (sem mais variáveis estáticas)
- [ ] Health checks implementados (sem expor dados sensíveis)

### Sprint 2 (Observabilidade)

- [ ] Logging estruturado sem dados sensíveis nos logs
- [ ] Rate limiting implementado contra abuso

---

## 5. Resposta a Incidentes

### Se credenciais forem expostas:

1. **Rotacionar imediatamente** todas as senhas expostas (SAP, JWT, API)
2. **Revogar tokens JWT** ativos alterando a `SecurityKey`
3. **Auditar** logs de acesso ao SAP buscando atividade suspeita
4. **Notificar** o time de segurança da Eternit
5. **Documentar** o incidente neste arquivo

---

> 📅 **Última atualização**: 2025-07-10
> 🔄 **Versão**: 1.0.0
