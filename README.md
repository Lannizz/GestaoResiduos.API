# GestaoResiduos.API — Documentação Completa ✅ v1.0

**Status:** Pronto para produção com JWT, Services layer, Docker e testes completos.

---

## 📋 Índice

1. [Stack Tecnológico](#stack-tecnológico)
2. [Arquitetura](#arquitetura)
3. [Pré-requisitos](#pré-requisitos)
4. [Setup Rápido (Desenvolvimento)](#setup-rápido-desenvolvimento)
5. [Autenticação JWT](#autenticação-jwt)
6. [Rodar com Docker](#rodar-com-docker)
7. [Migrações EF Core](#migrações-ef-core)
8. [Testes (xUnit)](#testes-xunit)
9. [Endpoints da API](#endpoints-da-api)
10. [Postman Collection](#postman-collection)
11. [Troubleshooting](#troubleshooting)

---

## Stack Tecnológico

| Camada | Tecnologia |
|--------|-----------|
| **Runtime** | .NET 8.0 |
| **Web API** | ASP.NET Core Web API |
| **ORM** | Entity Framework Core 8 |
| **Banco de Dados** | SQLite (dev) / SQL Server (prod) |
| **Autenticação** | JWT Bearer Token |
| **Testes** | xUnit + WebApplicationFactory |
| **Containerização** | Docker + Docker Compose |
| **Serialização** | System.Text.Json |

---

## Arquitetura

```
GestaoResiduos.API/
├── Controllers/        # Endpoints HTTP (PontosColeta, Coletas, Auth)
├── Services/          # Camada de negócio (Interface + Implementação)
├── Dtos/              # Transfer Objects (sem navegações, apenas dados)
├── Models/            # Entidades EF Core (relacionamentos)
├── Data/              # ApplicationDbContext + configurações
├── Migrations/        # Scripts EF Core versionados
├── Middleware/        # ExceptionHandlingMiddleware
├── Utils/             # JwtTokenGenerator
├── ViewModels/        # Input models e PagedResult<T>
├── Dockerfile         # Imagem multi-stage (.NET 8)
├── docker-compose.yml # Orquestração (API + SQL Server)
├── Program.cs         # Setup (DI, Auth, EF, Middleware)
└── tests/             # Projeto xUnit
```

### Fluxo da Requisição

```
[Request] → [Controller] → [Service] → [DbContext] → [Database]
                            ↓
                        [DTO Projection]
                            ↓
                        [Response JSON]
```

---

## Pré-requisitos

### Windows

- **.NET 8.0 SDK** — [Baixar](https://dotnet.microsoft.com/download/dotnet/8.0)
- **PowerShell** (padrão no Windows)
- **Postman** ou **Insomnia** (opcional, para testar)
- **Docker Desktop** (opcional, para containers)

### Linux/macOS

- **.NET 8.0 SDK**
- **Docker** (opcional)

Verificar instalação:

```powershell
dotnet --version
# Esperado: 8.x.x
```

---

## Setup Rápido (Desenvolvimento)

### 1️⃣ Clonar e abrir projeto

```powershell
cd 'C:\Users\PICHAU\Desktop\src\GestaoResiduos.API'
```

### 2️⃣ Restaurar dependências

```powershell
dotnet restore
dotnet build
```

### 3️⃣ Criar banco de dados SQLite

```powershell
# Restaurar ferramenta local dotnet-ef
dotnet tool restore

# Aplicar migrations → cria gestaoresiduos_dev.db com seed
dotnet tool run dotnet-ef database update
```

### 4️⃣ Iniciar API

```powershell
dotnet run
```

**Saída esperada:**
```
info: Microsoft.Hosting.Lifetime[14]
      Application started. Press Ctrl+C to stop.
info: Microsoft.Hosting.Lifetime[0]
      Hosting environment: Development
```

API disponível em: **`http://localhost:5000`** (ou a porta indicada)

### 5️⃣ Gerar token JWT para testes

Abra navegador ou Postman:

```
GET http://localhost:5000/api/auth/test-token
```

**Resposta:**
```json
{
  "token": "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...",
  "expiresIn": 3600
}
```

Copie o `token` para usar em POST/PUT/DELETE.

---

## Autenticação JWT

### Como funciona

1. **GET endpoints** (listar, detalhe) → 🔓 Públicos
2. **POST/PUT/DELETE endpoints** → 🔐 Requerem JWT Bearer Token
3. **Token gerado em** `/api/auth/test-token` → válido por 60 minutos (dev)

### Usar em Postman

1. **Obter token:**
   ```
   GET http://localhost:5000/api/auth/test-token
   ```

2. **Usar em request protegido (exemplo: criar ponto):**
   ```
   POST http://localhost:5000/api/PontosColeta
   
   Header:
   Authorization: Bearer <seu-token-aqui>
   Content-Type: application/json
   
   Body:
   {
     "nome": "Ponto de Coleta Centro",
     "endereco": "Av. Paulista, 1000",
     "cidade": "São Paulo",
     "estado": "SP",
     "cep": "01311-100",
     "latitude": -23.5505,
     "longitude": -46.6333,
     "ativo": true,
     "telefone": "1133334444",
     "email": "contato@ponto.com",
     "tiposResiduosAceitosIds": [1, 2, 3]
   }
   ```

### Erro: Token inválido ou expirado?

```powershell
# Gerar novo token em /api/auth/test-token
```

### Configurar JWT (appsettings.Development.json)

```json
{
  "Jwt": {
    "SecretKey": "seu-secret-key-min-32-chars-mudeme!",
    "Issuer": "GestaoResiduosAPI",
    "Audience": "GestaoResiduosClient",
    "ExpirationMinutes": 60
  }
}
```

---

## Rodar com Docker

### Opção 1: Docker Compose (API + SQL Server)

```powershell
# Build
docker-compose build

# Iniciar (em background)
docker-compose up -d

# Ver logs
docker-compose logs -f api

# Parar
docker-compose down
```

API estará em: **`http://localhost:5080`**

### Opção 2: Imagem Docker individual

```powershell
# Build
docker build -t gestaoresiduos-api:1.0 .

# Rodar
docker run -d `
  -p 5080:80 `
  -e ASPNETCORE_ENVIRONMENT=Production `
  -e "ConnectionStrings__DefaultConnection=Server=seu-sqlserver;Database=GestaoResiduos;User Id=sa;Password=SUA_SENHA!" `
  -e "Jwt__SecretKey=seu-secret-key-min-32-chars" `
  gestaoresiduos-api:1.0
```

---

## Migrações EF Core

### Criar uma nova migração

Após adicionar/modificar modelos em `Models/`:

```powershell
dotnet tool restore
dotnet tool run dotnet-ef migrations add NomeDaMigracao -o Migrations
```

Isso cria arquivo em `Migrations/`.

### Aplicar migrações

```powershell
dotnet tool run dotnet-ef database update
```

### Ver histórico

```powershell
dotnet tool run dotnet-ef migrations list
```

### Reverter última migração

```powershell
dotnet tool run dotnet-ef migrations remove
```

---

## Testes (xUnit)

### Rodar todos os testes

```powershell
dotnet test
```

**Resultado esperado:**
```
✅ PontosColetaTests::GetPontosColeta_ReturnsHttpStatusCode200 PASSED
✅ ColetasTests::GetColetas_ReturnsHttpStatusCode200 PASSED
✅ ...mais testes...
```

### Testes incluídos

| Teste | Validação |
|-------|-----------|
| `GetPontosColeta_ReturnsHttpStatusCode200` | GET list → 200 OK |
| `GetPontoColeta_WithInvalidId_ReturnsNotFound` | GET /999999 → 404 |
| `PostPontoColeta_WithoutAuth_ReturnsForbidden` | POST sem token → 401 |
| `GetColetas_ReturnsHttpStatusCode200` | GET list coletas → 200 |
| `PostColeta_WithoutAuth_ReturnsForbidden` | POST sem token → 401 |

### Rodar teste específico

```powershell
dotnet test --filter "PontosColetaTests"
```

### Rodar com cobertura (requer coverage tools)

```powershell
dotnet test /p:CollectCoverage=true
```

---

## Endpoints da API

### 🔐 Autenticação

| Método | Endpoint | Descrição | Auth? |
|--------|----------|-----------|-------|
| POST | `/api/auth/test-token` | Gera JWT de teste | ❌ |

### 🌍 Pontos de Coleta

| Método | Endpoint | Descrição | Auth? |
|--------|----------|-----------|-------|
| **GET** | `/api/PontosColeta?pageNumber=1&pageSize=10` | Listar com paginação | ❌ |
| **GET** | `/api/PontosColeta/{id}` | Detalhe | ❌ |
| **GET** | `/api/PontosColeta/proximos?latitude=-23.55&longitude=-46.63&raioKm=10` | Por proximidade (Haversine) | ❌ |
| **POST** | `/api/PontosColeta` | Criar novo ponto | ✅ JWT |
| **PUT** | `/api/PontosColeta/{id}` | Atualizar ponto | ✅ JWT |
| **DELETE** | `/api/PontosColeta/{id}` | Deletar ponto (valida Coletas associadas) | ✅ JWT |

**Status codes esperados:**
- `200 OK` — Sucesso (GET)
- `201 Created` — Recurso criado (POST)
- `204 No Content` — Atualizado/deletado com sucesso (PUT/DELETE)
- `400 Bad Request` — Dados inválidos
- `401 Unauthorized` — Sem autenticação
- `404 Not Found` — Recurso não existe
- `409 Conflict` — Não é possível deletar (tem coletas associadas)

### 📦 Coletas

| Método | Endpoint | Descrição | Auth? |
|--------|----------|-----------|-------|
| **GET** | `/api/Coletas` | Listar | ❌ |
| **GET** | `/api/Coletas/{id}` | Detalhe | ❌ |
| **POST** | `/api/Coletas` | Criar coleta | ✅ JWT |
| **PUT** | `/api/Coletas/{id}` | Atualizar | ✅ JWT |
| **DELETE** | `/api/Coletas/{id}` | Deletar | ✅ JWT |

---

## Postman Collection

### Importar

1. Abra **Postman**
2. **File** → **Import**
3. Selecione `Postman/GestaoResiduos-API.postman_collection.json`
4. Crie **Environment** com variáveis:
   ```
   baseUrl = http://localhost:5000
   token = <colar JWT de /api/auth/test-token>
   ```

### Testar fluxo completo

1. ✅ **POST** `/api/auth/test-token` — Obter JWT
2. ✅ **GET** `/api/PontosColeta` — Listar pontos
3. ✅ **POST** `/api/PontosColeta` — Criar novo (com Bearer token)
4. ✅ **GET** `/api/PontosColeta/{id}` — Ver detalhe
5. ✅ **PUT** `/api/PontosColeta/{id}` — Atualizar
6. ✅ **DELETE** `/api/PontosColeta/{id}` — Deletar

---

## Troubleshooting

### Erro: Porta 5000 em uso

```powershell
# Encontrar processo
Get-NetTCPConnection -LocalPort 5000 -ErrorAction SilentlyContinue | Select ProcessName, OwningProcess

# Matar processo
Get-Process -Id <PID> | Stop-Process -Force

# Ou rodar em porta diferente
dotnet run --urls "http://localhost:5001"
```

### Erro: "O banco de dados está bloqueado"

```powershell
# Fechar todos os dotnet
Get-Process dotnet | Stop-Process

# Deletar DB
Remove-Item gestaoresiduos_dev.db -Force -ErrorAction SilentlyContinue

# Recrear
dotnet tool run dotnet-ef database update
```

### Erro: JWT token inválido

- Verifique se o token não expirou (vence em 60 min por padrão)
- Gere novo em `/api/auth/test-token`
- Confirme que `SecretKey` em `appsettings.json` e `Program.cs` são iguais

### Docker: "SQL Server connection refused"

- SQL Server demora 30-60s para inicializar
- Aguarde com: `docker-compose logs sqlserver`
- Verifique senha em `docker-compose.yml`

### Erro: "No reference for Microsoft.AspNetCore.Mvc.Testing"

```powershell
cd tests/GestaoResiduos.API.Tests
dotnet add package Microsoft.AspNetCore.Mvc.Testing
cd ../..
dotnet test
```

---

## Estrutura de resposta

### Ponto de Coleta (DTO)

```json
{
  "id": 1,
  "nome": "Ponto Centro",
  "endereco": "Av. Paulista",
  "cidade": "São Paulo",
  "estado": "SP",
  "cep": "01311-100",
  "latitude": -23.5505,
  "longitude": -46.6333,
  "ativo": true,
  "telefone": "1133334444",
  "email": "contato@ponto.com",
  "tiposResiduosAceitos": [
    {
      "id": 1,
      "tipoResiduoId": 1,
      "tipoResiduoNome": "Plástico",
      "capacidadeMaximaKg": 1000,
      "capacidadeAtualKg": 150
    }
  ]
}
```

### Coleta (DTO)

```json
{
  "id": 1,
  "pontoColetaId": 1,
  "pontoColetaNome": "Ponto Centro",
  "tipoResiduoId": 1,
  "tipoResiduoNome": "Plástico",
  "dataAgendamento": "2025-12-05T10:00:00Z",
  "pesoColetadoKg": 150,
  "status": 1,
  "observacoes": "Coleta urgente",
  "responsavelColeta": "João Silva"
}
```

### Resposta de paginação

```json
{
  "items": [...],
  "totalCount": 42,
  "pageNumber": 1,
  "pageSize": 10,
  "totalPages": 5,
  "hasPrevious": false,
  "hasNext": true
}
```

---

## Informações adicionais

- **Swagger UI:** `http://localhost:5000/swagger` (em desenvolvimento)
- **Logs:** Console (stdout no Docker)
- **Banco dados:** SQLite `gestaoresiduos_dev.db` (dev) ou SQL Server (prod)
- **Seed data:** Tipos de resíduo pré-carregados via runtime seeder (usado nos testes). As migrações não contêm mais dados estáticos (HasData).

---

**Versão:** 1.0.0  
**Última atualização:** 29 de novembro de 2025  
**Autor:** Tim — Desenvolvimento Ágil


1) Abrir PowerShell na raiz do projeto

```powershell
cd 'c:\Users\PICHAU\Desktop\src\GestaoResiduos.API'
```

2) Restaurar/compilar (garante que pacotes estão no lugar)

```powershell
dotnet build
```

3) Instalar a ferramenta local `dotnet-ef` (manifest local já criado; se já existir, o comando não fará mal)

```powershell
# cria manifesto local de tools (se ainda não existir) e instala dotnet-ef local
if (-not (Test-Path '.config')) { mkdir .config }
dotnet new tool-manifest --force
dotnet tool install dotnet-ef --version 8.0.4
```

4) Recriar banco de desenvolvimento (SQLite) limpo

```powershell
# apaga DB se existir (opcional)
Remove-Item .\gestaoresiduos_dev.db -ErrorAction SilentlyContinue

# aplicar migrations usando a ferramenta local dotnet-ef
dotnet tool run dotnet-ef database update
```

5) Iniciar a API em modo HTTP (DEV) — sem exigir certificado

```powershell
# usa o launch profile 'http' (launchSettings.json) e força uma porta livre
dotnet run --launch-profile "http" --urls "http://localhost:5055"
```

Observações importantes:
- Deixe o terminal acima aberto enquanto testa com o Postman; se fechar, o servidor para e o Postman retorna `ECONNREFUSED`.
- O projeto já está configurado para usar SQLite em `Development` (variável de ambiente presente nos perfis do launchSettings). Se quiser usar SQL Server/LocalDB, veja a seção "Usar SQL Server/LocalDB" abaixo.

Testar com Postman
1. Importe a collection (arquivo gerado em `Postman/GestaoResiduos-API.postman_collection.json`).
   - File → Import → selecione o arquivo.
2. Ajuste a variável `baseUrl` da collection para a URL usada pelo servidor (ex.: `http://localhost:5055`).
3. Fluxo sugerido:
   - `POST - Criar PontoColeta` → verifique 201 e pegue o `Id` no corpo da resposta.
   - `GET - Obter Ponto por Id` → use o `Id` retornado.
   - `POST - Criar Coleta` → use `PontoColetaId` existente e `TipoResiduoId` (1..6 foram seedados).

Problemas comuns e como resolver
- ECONNREFUSED / conexão recusada: significa que o servidor não está rodando. Rode o `dotnet run` e deixe o terminal aberto.
- Porta já em uso: especifique outra porta com `--urls "http://localhost:5056"` ao rodar `dotnet run`.
- Erro de ciclo JSON: o projeto foi configurado para ignorar ciclos (ReferenceHandler.IgnoreCycles). Se preferir respostas mais enxutas e sem navegar por entidades, eu recomendo criar DTOs/projeções e atualizar controllers.

Usar SQL Server / LocalDB em vez de SQLite (opcional)
- Atualize `appsettings.Development.json` ou `appsettings.json` com a connection string desejada. Exemplo LocalDB:

```json
"ConnectionStrings": {
  "DefaultConnection": "Server=(localdb)\\MSSQLLocalDB;Database=GestaoResiduosDb;Trusted_Connection=True;"
}
```

- Depois, aplique migrations (garanta que o servidor está apontando para DefaultConnection):

```powershell
# aplicar migrations no SQL Server configurado
dotnet tool run dotnet-ef database update
```

Notas de segurança e produção
- Não use `ReferenceHandler.IgnoreCycles` como substituto de DTOs em produção — crie DTOs e retorne apenas os campos necessários.
- Configure HTTPS e certificados válidos em staging/prod. Em dev, o projeto está configurado para não forçar `UseHttpsRedirection()`.

Comandos úteis de diagnóstico

```powershell
# Ver processo da aplicação
Get-Process -Name "GestaoResiduos.API" -ErrorAction SilentlyContinue

# Ver portas escutando (filtrar por 5054/5055)
netstat -aon | Select-String ":5054|:5055"

# Testar endpoint simples via PowerShell
Invoke-RestMethod http://localhost:5055/api/PontosColeta?pageNumber=1&pageSize=1
```
