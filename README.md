# Users Microservice — `users-api`

Identity, authentication, and user profile microservice for the **eCommerce Microservices** platform. Manages user registration, login verification, and single/batch user lookups for downstream services.

Part of the [eCommerce Microservices](https://github.com/debi-ecommerce-devops) backend platform alongside [`products-api`](https://github.com/debi-ecommerce-devops/products-api), [`orders-api`](https://github.com/debi-ecommerce-devops/orders-api), and [`api-gateway`](https://github.com/debi-ecommerce-devops/api-gateway).

![.NET 10](https://img.shields.io/badge/.NET-10.0-512BD4?logo=dotnet) ![PostgreSQL](https://img.shields.io/badge/PostgreSQL-Dapper-336791?logo=postgresql)

## Architecture & Role

```mermaid
flowchart LR
    GW[API Gateway] -->|HTTP| U[Users API]
    O[Orders API] -->|HTTP: get user / bulk get users| U
    U -->|Dapper SQL| DB[(PostgreSQL<br/>eCommerceUsers)]

    style U fill:#4c8bf5,color:#fff
```

### Project Layout

```text
users-api/
├── database/
│   └── init-users-db.sql                # Idempotent PostgreSQL schema & sample seed data
├── eCommerce.Core/                      # DTOs, Entities, Validators, AutoMapper profiles, UserService
├── eCommerce.Infrastructure/            # DapperDbContext, PostgresDatabaseInitializer, UserRepository
├── eCommerce.API/                       # Controllers (AuthController, UsersController), HealthChecks, Middleware
├── eCommerce.Core.Tests/                # xUnit + Moq + AutoFixture + FluentAssertions unit tests
└── eCommerceSolution.UsersService.sln
```

## Tech Stack

| Layer | Technology |
|---|---|
| Runtime | ASP.NET Core Web API (`.NET 10`) |
| Data Access | Dapper + `Npgsql` (parameterized SQL over PostgreSQL) |
| Database | PostgreSQL |
| Validation | FluentValidation |
| Mapping | AutoMapper |
| Observability | ASP.NET Core Health Checks (`/health`, `/health/live`, `/health/ready`), Swagger / OpenAPI |
| Testing | xUnit, Moq, AutoFixture (`AutoMoq`), FluentAssertions |

## API Endpoints

| Method | Route | Description |
|---|---|---|
| `POST` | `/api/auth/register` | Register a new user account |
| `POST` | `/api/auth/login` | Authenticate user by email & password |
| `GET` | `/api/users/{userID}` | Fetch a single user profile by UUID |
| `POST` | `/api/users/search/user-ids` | Bulk fetch user profiles by a list of UUIDs (used by `orders-api`) |
| `GET` | `/health` | Aggregated service + PostgreSQL health report |
| `GET` | `/health/live` | Liveness probe (process health) |
| `GET` | `/health/ready` | Readiness probe (verifies PostgreSQL connectivity) |

## Configuration & Environment Variables

All settings work in both `Development` and `Production` environments:

| Variable | Description | Default |
|---|---|---|
| `ASPNETCORE_URLS` | Listening address(es) (e.g., `http://+:8080` in containers) | `http://localhost:8000` (local profile) |
| `ASPNETCORE_ENVIRONMENT` | Runtime environment (`Development` / `Production`) | `Production` |
| `DB_HOST` | PostgreSQL server hostname or IP | `localhost` |
| `DB_PORT` | PostgreSQL port | `5432` |
| `DB_NAME` | PostgreSQL database name | `eCommerceUsers` |
| `DB_USERNAME` | PostgreSQL username | `postgres` |
| `DB_PASSWORD` | PostgreSQL password | `postgres` |
| `Database__AutoInitialize` | Automatically ensure `public."Users"` table exists on startup | `true` |
| `Database__SeedSampleData` | Seed initial sample users when table is empty | `true` |
| `SWAGGER_ENABLED` | Enable Swagger UI outside `Development` (`true` / `false`) | `false` |

## Database Setup

On startup, `PostgresDatabaseInitializer` automatically creates `public."Users"` if it does not exist. You can also initialize or pre-seed a PostgreSQL instance directly using the SQL script:

```bash
psql -h localhost -U postgres -d eCommerceUsers -f database/init-users-db.sql
```

## Build, Test & Run Locally

```bash
# Restore & build
dotnet restore eCommerceSolution.UsersService.sln
dotnet build eCommerceSolution.UsersService.sln --no-restore

# Run unit tests
dotnet test eCommerceSolution.UsersService.sln --no-build

# Run locally on http://localhost:8000
dotnet run --project eCommerce.API --launch-profile http
```
