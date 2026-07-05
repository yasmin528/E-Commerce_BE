# ECommerce API — Clean Architecture (.NET)

A practice e-commerce backend built with **Clean Architecture**, **CQRS (MediatR)**, **JWT authentication**, and **Stripe payments**. Built as a full vertical-slice learning project: Auth → Products → Categories → Orders → Cart → Payments.

## Tech Stack

| Concern | Technology |
|---|---|
| API | ASP.NET Core Web API |
| Data access | EF Core + SQL Server |
| CQRS | MediatR |
| Validation | FluentValidation |
| Mapping | AutoMapper |
| Auth | ASP.NET Core Identity + JWT Bearer |
| Payments | Stripe.net |
| Logging | Serilog (console + rolling file) |
| Testing | xUnit, Moq, FluentAssertions |

## Architecture

```
src/
├── ECommerce.Domain           # Entities, Enums, Exceptions — zero dependencies
├── ECommerce.Application      # CQRS commands/queries, DTOs, interfaces, validators, mapping
├── ECommerce.Infrastructure   # EF Core, repositories, Identity, Stripe, JWT generation
└── ECommerce.API              # Controllers, middleware, DI wiring, Program.cs

tests/
└── ECommerce.Application.Tests   # Handler + validator unit tests (mocked dependencies, no DB)
```

**Dependency rule:** `Domain ← Application ← Infrastructure ← API`. Domain has no external dependencies; Application never references EF Core or ASP.NET Core directly — it depends only on interfaces (`IProductRepository`, `IUnitOfWork`, `ICurrentUserService`, `IPaymentService`), which Infrastructure implements. This is what makes the Application layer testable without a database or HTTP server.

## Features

- **Auth** — Register/Login via ASP.NET Identity, JWT issuance with role claims (`Admin`, `Customer`)
- **Products & Categories** — Full CRUD, public reads, admin-only writes, pagination + search on listing
- **Orders** — Stock validation, price snapshotting, total calculation, ownership enforcement (a user can only view their own orders unless Admin)
- **Cart** — Get-or-create pattern, add/update/remove items
- **Payments** — Stripe PaymentIntent creation + webhook-based confirmation (source of truth is Stripe's server-to-server callback, not the client)
- **Cross-cutting** — Global exception-handling middleware mapping domain exceptions to HTTP status codes, structured logging via Serilog, request logging middleware

## Key Design Decisions

- **CQRS with MediatR** — every write is a `Command`, every read is a `Query`, each with its own handler. Keeps business logic out of controllers.
- **Current user from JWT claims, never from the request body** — `ICurrentUserService` reads the `sub` claim server-side. Prevents a user from placing orders or accessing carts "as" someone else by tampering with a request payload.
- **DTOs everywhere at the boundary** — entities never cross into the API layer; `ProjectTo<T>` (AutoMapper) is used on list queries so mapping happens in SQL, not in memory.
- **Repository + Unit of Work** — repositories abstract EF Core; a single `SaveChangesAsync()` per request keeps multi-repository operations transactional.
- **Stripe webhook as source of truth** — an order is only marked `Confirmed` when Stripe calls back `payment_intent.succeeded`, not when the client says "done."
- **Enums stored as strings** (`HasConversion<string>()`) for `OrderStatus` and `PaymentStatus` — keeps the database human-readable.

## Getting Started

```bash
git clone <repo-url>
cd ECommerce

# Configure secrets locally (don't commit real keys)
dotnet user-secrets set "JwtSettings:Secret" "<a-long-random-string>" -p src/ECommerce.API
dotnet user-secrets set "StripeSettings:SecretKey" "sk_test_..." -p src/ECommerce.API
dotnet user-secrets set "StripeSettings:WebhookSecret" "whsec_..." -p src/ECommerce.API

# Apply migrations
dotnet ef database update -p src/ECommerce.Infrastructure -s src/ECommerce.API

# Run
dotnet run --project src/ECommerce.API
```

On first run, an Admin account is seeded:
```
Email: admin@ecommerce.com
Password: Admin@12345
```
(change this before any deployment beyond local testing)

For local Stripe webhook testing:
```bash
stripe listen --forward-to https://localhost:{port}/api/webhooks/stripe
```

## Running Tests

```bash
dotnet test
```

Application-layer handlers are tested in isolation with mocked repositories/services — no database or HTTP server required.

## API Overview

| Endpoint | Auth | Description |
|---|---|---|
| `POST /api/auth/register` | Public | Create account |
| `POST /api/auth/login` | Public | Get JWT |
| `GET /api/products` | Public | List products (paginated, searchable) |
| `POST /api/products` | Admin | Create product |
| `PUT /api/products/{id}` | Admin | Update product |
| `DELETE /api/products/{id}` | Admin | Delete product |
| `POST /api/orders` | Authenticated | Create order from item list |
| `GET /api/orders/my-orders` | Authenticated | Current user's order history |
| `GET /api/cart` | Authenticated | Get (or create) current user's cart |
| `POST /api/cart/items` | Authenticated | Add item to cart |
| `POST /api/payments/create-intent` | Authenticated | Create Stripe PaymentIntent for an order |
| `POST /api/webhooks/stripe` | Stripe only | Payment confirmation callback |

## Possible Next Steps

- API versioning
- Rate limiting
- Docker + docker-compose (API + SQL Server)
- Checkout directly from Cart (convert `CartItems` → `OrderItems` in one step)
- Product reviews/ratings
- Wishlist
