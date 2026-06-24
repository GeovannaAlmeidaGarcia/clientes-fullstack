# Clientes API — ASP.NET Core 8 + SQL Server

API RESTful para gerenciamento de cadastro de clientes com endereços.

---

## Tecnologias

| Camada | Tecnologia |
|---|---|
| Framework | ASP.NET Core 8 Web API |
| ORM | Entity Framework Core 8 |
| Banco | SQL Server (via EF Core ou script SQL) |
| Documentação | Swagger / OpenAPI |
| Padrão | Repository + Service Pattern |

---

## Estrutura do Projeto

```
ClientesAPI/
├── Controllers/
│   └── ClientesController.cs     # Endpoints REST
├── Models/
│   ├── Cliente.cs                # Entidade Cliente
│   └── Endereco.cs               # Entidade Endereco (1:1 com Cliente)
├── DTOs/
│   └── ClienteDto.cs             # Todos os DTOs de entrada e saída
├── Data/
│   └── AppDbContext.cs           # Contexto EF Core + mapeamentos
├── Repositories/
│   ├── IClienteRepository.cs     # Contrato do repositório
│   └── ClienteRepository.cs      # Implementação com EF Core
├── Services/
│   ├── IClienteService.cs        # Contrato de serviço
│   └── ClienteService.cs         # Regras de negócio
├── Migrations/
│   └── 001_InitialCreate.sql     # Script SQL alternativo
├── Program.cs                    # Configuração e DI
├── appsettings.json              # Configurações (produção)
└── appsettings.Development.json  # Configurações (desenvolvimento)
```

---

## Pré-requisitos

- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
- SQL Server (local, Docker ou Azure)

### SQL Server via Docker (opcional)
```bash
docker run -e "ACCEPT_EULA=Y" -e "SA_PASSWORD=SuaSenhaAqui123!" \
  -p 1433:1433 --name sqlserver \
  -d mcr.microsoft.com/mssql/server:2022-latest
```

---

## Configuração

### 1. Ajuste a connection string em `appsettings.json`
```json
"ConnectionStrings": {
  "DefaultConnection": "Server=localhost;Database=ClientesDB;User Id=sa;Password=SuaSenhaAqui123!;TrustServerCertificate=True;"
}
```

### 2. Crie o banco — duas opções:

**Opção A — Migrations EF Core (recomendado)**
```bash
dotnet tool install --global dotnet-ef
dotnet ef migrations add InitialCreate
dotnet ef database update
```

**Opção B — Script SQL direto**
```bash
sqlcmd -S localhost -U sa -P SuaSenhaAqui123! -i Migrations/001_InitialCreate.sql
```

### 3. Rode a aplicação
```bash
dotnet run
```

Acesse o Swagger em: **http://localhost:5000**

---

## Endpoints

| Método | Rota | Descrição |
|---|---|---|
| `GET` | `/api/clientes` | Lista paginada com filtros |
| `GET` | `/api/clientes/{id}` | Busca por ID |
| `POST` | `/api/clientes` | Cria novo cliente |
| `PUT` | `/api/clientes/{id}` | Atualiza cliente |
| `DELETE` | `/api/clientes/{id}` | Remove permanentemente |
| `PATCH` | `/api/clientes/{id}/status?ativo=false` | Ativa/desativa |

### Parâmetros de listagem (GET /api/clientes)
| Param | Tipo | Default | Descrição |
|---|---|---|---|
| `pagina` | int | 1 | Número da página |
| `tamanhoPagina` | int | 10 | Itens por página (máx 100) |
| `busca` | string | — | Filtra por nome, email ou CPF |
| `ativo` | bool | — | Filtra por status |

---

## Exemplos de Uso

### Criar cliente
```http
POST /api/clientes
Content-Type: application/json

{
  "nome": "Maria Silva",
  "email": "maria@email.com",
  "cpf": "123.456.789-00",
  "telefone": "(11) 99999-9999",
  "dataNascimento": "1990-05-15",
  "endereco": {
    "logradouro": "Rua das Flores",
    "numero": "100",
    "complemento": "Apto 12",
    "bairro": "Centro",
    "cidade": "São Paulo",
    "estado": "SP",
    "cep": "01310-100"
  }
}
```

### Resposta 201 Created
```json
{
  "id": 1,
  "nome": "Maria Silva",
  "email": "maria@email.com",
  "cpf": "123.456.789-00",
  "telefone": "(11) 99999-9999",
  "dataNascimento": "1990-05-15T00:00:00",
  "ativo": true,
  "criadoEm": "2026-06-24T12:00:00Z",
  "atualizadoEm": null,
  "endereco": {
    "id": 1,
    "logradouro": "Rua das Flores",
    "numero": "100",
    "complemento": "Apto 12",
    "bairro": "Centro",
    "cidade": "São Paulo",
    "estado": "SP",
    "cep": "01310-100"
  }
}
```

### Listar com filtro
```http
GET /api/clientes?pagina=1&tamanhoPagina=10&busca=maria&ativo=true
```

### Desativar cliente
```http
PATCH /api/clientes/1/status?ativo=false
```

---

## Regras de Negócio

- **Email único** — não permite duplicatas
- **CPF único** — não permite duplicatas
- **Soft delete** via endpoint PATCH `/status`
- **Endereço opcional** na criação; pode ser adicionado/atualizado depois
- Paginação com máximo de 100 itens por página
- Busca case-insensitive por nome, email ou CPF
