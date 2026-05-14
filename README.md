# Orders API

API REST para gerenciamento de pedidos, desenvolvida com .NET 10, Entity Framework Core e Dapper.

## Stack

- .NET 10
- ASP.NET Core
- Entity Framework Core 9 (SQL Server)
- Dapper
- RabbitMQ (opcional)
- Swagger / OpenAPI

## Estrutura do Projeto

```
OrdersApi/
├── Controllers/
│   └── OrdersController.cs
├── Domain/
│   ├── Entities/
│   │   ├── Order.cs
│   │   └── OrderItem.cs
│   └── Enums/
│       └── OrderStatus.cs
├── Application/
│   ├── DTOs/
│   │   ├── CreateOrderRequest.cs
│   │   ├── OrderResponse.cs
│   │   ├── OrderSummaryResponse.cs
│   │   └── PagedResult.cs
│   ├── Interfaces/
│   │   ├── IEventPublisher.cs
│   │   ├── IOrderRepository.cs
│   │   └── IOrderService.cs
│   └── Services/
│       └── OrderService.cs
├── Infrastructure/
│   ├── Data/
│   │   ├── Configurations/
│   │   │   ├── OrderConfiguration.cs
│   │   │   └── OrderItemConfiguration.cs
│   │   ├── Repositories/
│   │   │   └── OrderRepository.cs
│   │   └── AppDbContext.cs
│   └── Messaging/
│       └── RabbitMqPublisher.cs
└── Middleware/
    └── ExceptionMiddleware.cs
```

Arquitetura em camadas dentro de um único projeto. Para produção faria sentido separar em projetos distintos (Domain, Application, Infrastructure, Api), mas para o escopo atual isso adicionaria overhead sem benefício real.

`IEventPublisher` fica em `Application/Interfaces` e a implementação em `Infrastructure/Messaging` — Application não enxerga Infrastructure, só o contrário.

## Pré-requisitos

- .NET 10 SDK
- Entity Framework CLI: `dotnet tool install --global dotnet-ef`
- SQL Server (local ou Docker)
- RabbitMQ (opcional)


## Como clonar

bashgit clone https://github.com/Lucasexecut/orders-api.git
cd orders-api
  

## Configuração

Edite `appsettings.json` com a connection string do teu ambiente.

**SQL Server local (Windows Auth):**
```json
"DefaultConnection": "Server=localhost\\SQLEXPRESS;Database=OrdersDb;Trusted_Connection=True;TrustServerCertificate=True;"
```

**SQL Server via Docker:**
```json
"DefaultConnection": "Server=localhost,1433;Database=OrdersDb;User Id=sa;Password=Senha@123;TrustServerCertificate=True;"
```

## SQL Server com Docker (opcional)

```bash
docker run -e "ACCEPT_EULA=Y" -e "SA_PASSWORD=Senha@123" -p 1433:1433 -d mcr.microsoft.com/mssql/server:2022-latest
```

## RabbitMQ com Docker (opcional)

A API funciona normalmente sem RabbitMQ — o publisher falha silenciosamente e loga um warning. Para subir localmente:

```bash
docker run -d --name rabbitmq -p 5672:5672 -p 15672:15672 rabbitmq:3-management
```

## Execução

```bash
dotnet restore
dotnet ef migrations add InitialCreate
dotnet ef database update
dotnet run
```

O Swagger só está habilitado em ambiente Development. Para rodar com ele:

```bash
$env:ASPNETCORE_ENVIRONMENT = "Development"  # PowerShell
# ou
set ASPNETCORE_ENVIRONMENT=Development        # CMD
```

Swagger em: `http://localhost:5000/swagger`

## Endpoints

| Método | Rota                       | Descrição       | Sucesso | Erros    |
|--------|----------------------------|-----------------|---------|----------|
| POST   | /orders                    | Criar pedido    | 201     | 400      |
| GET    | /orders?page=1&pageSize=10 | Listar pedidos  | 200     | —        |
| GET    | /orders/{id}               | Buscar por ID   | 200     | 404      |
| PUT    | /orders/{id}/cancel        | Cancelar pedido | 204     | 404, 422 |

## Exemplos

**Criar pedido**

```json
POST /orders
{
  "customerName": "Maria Silva",
  "items": [
    { "productId": 1, "productName": "Notebook", "quantity": 1, "unitPrice": 3500.00 },
    { "productId": 2, "productName": "Mouse", "quantity": 2, "unitPrice": 80.00 }
  ]
}
```

**Resposta (201)**

```json
{
  "id": 1,
  "customerName": "Maria Silva",
  "createdAt": "2026-03-12T10:00:00Z",
  "status": "Created",
  "totalAmount": 3660.00,
  "items": [
    { "productId": 1, "productName": "Notebook", "quantity": 1, "unitPrice": 3500.00 },
    { "productId": 2, "productName": "Mouse", "quantity": 2, "unitPrice": 80.00 }
  ]
}
```

**Erro de validação (400)**

```json
{ "error": "Order must have at least one item." }
```

**Cancelamento duplicado (422)**

```json
{ "error": "Order is already canceled." }
```

## Decisões técnicas

- **Dapper na listagem** — usei `QueryMultipleAsync` para buscar o total e os registros numa única roundtrip, mais eficiente do que duas queries separadas ou contar via EF depois.
- **EF Core nas escritas** — aproveitei o change tracking e as configurações de mapeamento para manter o código limpo. Não faz sentido usar Dapper pra escrita aqui.
- **RabbitMQ com lazy init** — a conexão só é estabelecida no primeiro publish, com `SemaphoreSlim` para evitar race condition. Se o broker não estiver disponível, a API não quebra.
- **ExceptionMiddleware** — tirei o try/catch dos controllers. Exceções de domínio sobem e o middleware mapeia para o status HTTP correto. Mais limpo e centralizado.
- **Private setters nas entidades** — `Order` e `OrderItem` não expõem setters públicos. O `TotalAmount` é calculado no construtor e não pode ser alterado externamente. `IReadOnlyCollection<OrderItem>` impede mutação da lista de fora.
- **Status como string no banco** — preferi legibilidade nas queries diretas em vez de guardar o inteiro do enum.
