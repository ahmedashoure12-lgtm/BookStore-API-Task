# BookStore.API

A RESTful e-commerce backend for an online bookstore, built with **ASP.NET Core (.NET 10)**, **Entity Framework Core** and **SQL Server**.
It covers the full shopping flow: catalog browsing, cart, checkout with stock control, order management, wishlist and an admin back office.

## Features

- **Authentication & authorization**: ASP.NET Core Identity + JWT Bearer, with `Admin` and `Customer` roles (the role is part of the token claims).
- **Catalog**: search, filtering (category, price after discount, stock, flash sale), sorting and pagination.
- **Cart**: per-user cart with stock-aware quantities.
- **Checkout**: runs inside a database transaction. The unit price is saved on each order line, stock is deducted atomically, a promo code is applied, and the cart is cleared, or everything is rolled back.
- **Orders**: status workflow `Pending → Paid → Shipped → Delivered` (or `Cancelled`, which restores stock), with optimistic concurrency.
- **Wishlist**: add, remove, list, and move to cart.
- **Admin tools**: manage books, categories, promo codes and orders.
- **Consistent errors**: every error is returned as RFC 7807 `ProblemDetails` with a `traceId`.

## Tech stack

| Area | Technology |
|---|---|
| Framework | ASP.NET Core Web API, .NET 10 |
| Data | EF Core 10, SQL Server |
| Auth | ASP.NET Core Identity, JWT Bearer |
| API docs | Built-in OpenAPI + Swagger UI |

## Architecture

```
Controllers  ->  Services (business rules)  ->  AppDbContext (EF Core)
     |                  |
     |                  +-- throws AppException (NotFound / BadRequest / Conflict)
     +-- thin: HTTP only      GlobalExceptionHandler -> ProblemDetails
```

```
BookStore.API/
├── Controllers/    HTTP endpoints (thin)
├── Services/       Business logic (books, cart, orders, categories, promo codes, wishlist)
├── DTOs/           Request and response models with validation attributes
├── Entities/       EF Core entities and enums
├── Data/           AppDbContext, DbSeeder
├── Exceptions/     Custom exceptions (404 / 400 / 409)
├── Middleware/     GlobalExceptionHandler
├── OpenApi/        OpenAPI document customization (JWT support)
└── Migrations/
```

### Design decisions

- **Stock safety**: stock is decremented with a conditional `UPDATE ... WHERE StockQuantity >= qty` inside the checkout transaction, so two buyers can never take the last copy.
- **Price snapshot**: each order line stores the unit price and the book title at purchase time, so later price changes never alter past orders.
- **Concurrency**: orders carry a `RowVersion`; conflicting updates return `409`.
- **Portable configuration**: nothing sensitive is committed. Secrets come from User Secrets or environment variables, and the database provider is configured in one place.

## Getting started

### Prerequisites

- [.NET 10 SDK](https://dotnet.microsoft.com/download)
- SQL Server (LocalDB, Express, or Docker)
- `dotnet-ef` tool: `dotnet tool install --global dotnet-ef`

### 1. Configure secrets (never commit these)

```bash
cd BookStore.API
dotnet user-secrets init
dotnet user-secrets set "JwtSettings:Key" "<a random string of at least 32 characters>"
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "<your connection string>"
dotnet user-secrets set "AdminSeed:Email" "admin@example.com"
dotnet user-secrets set "AdminSeed:Password" "<a strong password>"
```

Other settings live in `appsettings.json`:

| Key | Purpose |
|---|---|
| `JwtSettings:Issuer`, `JwtSettings:Audience`, `JwtSettings:DurationInMinutes` | JWT validation and lifetime |
| `Cors:AllowedOrigins` | Frontend origins allowed to call the API |
| `Swagger:Enabled` | Set to `true` to expose Swagger UI outside Development |

With environment variables, use double underscores: `JwtSettings__Key`, `ConnectionStrings__DefaultConnection`, `Cors__AllowedOrigins__0`.

### 2. Create the database

```bash
dotnet ef database update
```

The `DbSeeder` creates the `Admin` and `Customer` roles and the admin account from the configuration above on startup.

### 3. Run

```bash
dotnet run
```

Swagger UI: `http://localhost:5076/swagger` (Development). Click **Authorize** and paste the token from `POST /api/auth/login`.

## API overview

| Area | Endpoints | Access |
|---|---|---|
| Auth | `POST /api/auth/register`, `POST /api/auth/login` | Public |
| Books | `GET /api/books` (search, filter, sort, paginate), `GET /api/books/{id}` | Public |
| Books | `POST`, `PUT`, `DELETE /api/books` | Admin |
| Categories | `GET /api/categories` | Public |
| Categories | `POST`, `PUT`, `DELETE /api/categories` | Admin |
| Cart | `GET /api/cart`, `POST /api/cart/items`, `PUT` and `DELETE /api/cart/items/{id}`, `DELETE /api/cart` | Customer |
| Orders | `POST /api/orders/checkout`, `GET /api/orders`, `GET /api/orders/{id}`, `POST /api/orders/{id}/cancel` | Customer |
| Wishlist | `GET /api/wishlist`, `GET /api/wishlist/ids`, `PUT` and `DELETE /api/wishlist/{bookId}`, `POST /api/wishlist/{bookId}/move-to-cart` | Customer |
| Admin orders | `GET /api/admin/orders`, `GET /api/admin/orders/{id}`, `PUT /api/admin/orders/{id}/status` | Admin |
| Admin promo codes | `GET`, `POST`, `PUT`, `DELETE /api/admin/promo-codes` | Admin |

Example catalog query:

```
GET /api/books?search=clean&categoryId=2&maxPrice=40&inStock=true&sortBy=Price&page=1&pageSize=12
```

### Error format

```json
{
  "title": "Conflict",
  "status": 409,
  "detail": "Insufficient stock for 'Clean Code'.",
  "instance": "/api/orders/checkout",
  "traceId": "00-4bf92f3577b34da6a3ce929d0e0e4736-00"
}
```

## Roadmap

- Automated tests (unit tests for pricing and checkout, integration tests for the main endpoints)
- Docker support and CI pipeline
- Payment gateway integration (order payment is currently set manually by an admin)
- Integration with an external AI/data service (e.g. FastAPI) for recommendations
