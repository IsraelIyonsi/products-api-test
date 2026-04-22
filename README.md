# Products API

A clean-architecture **.NET 10** Products service with a **React + TypeScript** client. Built as a senior-level coding exercise demonstrating SOLID, DRY, generic repository, service-oriented design, FluentValidation, JWT auth, Swagger, Docker, and CI.

[![CI](https://github.com/IsraelIyonsi/products-api-test/actions/workflows/ci.yml/badge.svg)](https://github.com/IsraelIyonsi/products-api-test/actions/workflows/ci.yml)
![.NET](https://img.shields.io/badge/.NET-10.0-512bd4)
![React](https://img.shields.io/badge/React-18-61dafb)
![TypeScript](https://img.shields.io/badge/TypeScript-5.6-3178c6)
![License: MIT](https://img.shields.io/badge/License-MIT-green.svg)

---

## Table of contents
- [At a glance](#at-a-glance)
- [System architecture](#system-architecture)
- [Service architecture](#service-architecture)
- [Tech stack](#tech-stack)
- [Project structure](#project-structure)
- [Endpoints](#endpoints)
- [Authentication](#authentication)
- [Running locally](#running-locally)
- [Testing](#testing)
- [Design decisions](#design-decisions)
- [Review process](#review-process)
- [Out of scope](#out-of-scope)
- [License](#license)

---

## At a glance

- **Backend** — .NET 10 Web API, Clean Architecture (Domain / Application / Infrastructure / Api), EF Core + **SQLite on disk** (not in-memory), generic repository with projection support, service layer returning `BaseResponse<T>`, FluentValidation injected into services, JWT bearer auth, Swagger with the Authorize button wired up.
- **Frontend** — React 18, TypeScript 5.6, Vite, a generic `ApiClient<T>`, generic `useApi<T>` / `useMutation<TIn,TOut>` hooks, generic `DataTable<T>`, auth context with local-storage persistence.
- **Tests** — 46 backend tests (xUnit + Moq + FluentAssertions + `WebApplicationFactory<Program>` against a real SQLite temp file), 12 frontend tests (Vitest + React Testing Library + MSW). All green.
- **Ops** — Multi-stage API Dockerfile, nginx-served client Dockerfile, `docker-compose up` brings everything up, GitHub Actions runs both test suites on every push.
- **Code quality** — No magic strings or numbers anywhere (every literal lives in a `Constants/` class or enum), minimal comments, thin controllers, SOLID hard rules enforced by the review log (`docs/review-log.md`).

**Run it in 30 seconds**:
```bash
docker compose up --build
# Then open:
#   http://localhost:5173              (client)
#   http://localhost:5113/swagger      (Swagger UI)
#   http://localhost:5113/health       (health check, anonymous)
```

---

## System architecture

How this service sits inside an event-driven microservices landscape. Each service owns its data; integration happens over a message bus via domain events.

```mermaid
flowchart LR
    Browser[Web client<br/>React + TS]
    Gateway[API Gateway]
    subgraph Services
        Products[Products Service<br/><b>this repo</b>]
        Orders[Orders Service]
        Payments[Payments Service]
        Inventory[Inventory Service]
        Notify[Notifications Service]
    end
    Bus[(Message Bus<br/>RabbitMQ / Kafka)]
    IdP[Identity Provider<br/>JWT issuer]
    Obs[Observability<br/>OpenTelemetry]

    Browser --> Gateway
    Gateway --> Products
    Gateway --> Orders
    Gateway --> Payments
    Gateway --> IdP

    Products -- ProductCreated / ProductPriceChanged --> Bus
    Bus --> Inventory
    Bus --> Notify

    Orders -- OrderPlaced --> Bus
    Bus -- ReserveStockRequested --> Inventory
    Payments -- PaymentSucceeded --> Bus
    Bus -- OrderConfirmed --> Orders
    Bus -- OrderConfirmedEmail --> Notify

    Products -.-> Obs
    Orders -.-> Obs
    Payments -.-> Obs

    Products --- PDB[(Products DB<br/>SQLite)]
    Orders --- ODB[(Orders DB)]
    Payments --- PayDB[(Payments DB)]
    Inventory --- IDB[(Inventory DB)]
```

**Event choreography.** When a product is created, `Products` publishes `ProductCreated` to the bus. `Inventory` subscribes and seeds a stock-keeping record; `Notifications` optionally alerts merchandising. When a customer places an order, `Orders` publishes `OrderPlaced`; the bus routes it to `Inventory` which responds with `ReserveStockRequested`. `Payments` publishes `PaymentSucceeded`, which triggers `OrderConfirmed` and a receipt email. Every service owns its own DB (database-per-service) and exchanges state only through events — no shared tables, no cross-service joins.

This repo implements the Products service. The other boxes are the distributed context the reviewer asked for; they are not built here.

---

## Service architecture

Internal layout of the Products service. The dependency rule is strict: inner layers know nothing about outer layers.

```mermaid
flowchart TB
    subgraph "Products.Api (HTTP surface)"
        Controllers[Controllers<br/>Health / Auth / Products]
        Middleware[ExceptionHandlingMiddleware]
        Extensions[ServiceCollectionExtensions<br/>BaseResponseExtensions]
    end

    subgraph "Products.Infrastructure (external concerns)"
        DbContext[AppDbContext]
        GenericRepo[GenericRepository&lt;T,TKey&gt;]
        UserRepo[UserRepository]
        JwtService[JwtTokenService]
        Hasher[BCryptPasswordHasher]
        Seeder[DatabaseSeeder]
    end

    subgraph "Products.Application (use cases)"
        Abstractions[Abstractions<br/>IGenericRepository<br/>IProductService<br/>IAuthService<br/>ITokenService<br/>IPasswordHasher]
        Services[Services<br/>ProductService<br/>AuthService]
        Validators[FluentValidation<br/>CreateProductValidator<br/>LoginRequestValidator]
        Common[BaseResponse&lt;T&gt;<br/>ResponseStatus enum]
        Constants[Constants<br/>ValidationRules<br/>AuthConstants<br/>Messages]
    end

    subgraph "Products.Domain (core)"
        Entities[Entities<br/>Product, User]
        Enums[Enums<br/>UserRole]
    end

    Controllers --> Services
    Controllers --> Extensions
    Middleware --> Common
    Services --> Abstractions
    Services --> Validators
    Services --> Common
    Services --> Constants
    Services --> Entities
    GenericRepo -.implements.-> Abstractions
    UserRepo -.implements.-> Abstractions
    JwtService -.implements.-> Abstractions
    Hasher -.implements.-> Abstractions
    DbContext --> Entities
```

**Why the boundaries.** `Domain` is pure — no framework, no EF, no HTTP. `Application` owns contracts and use cases; it can run without a database or a web host. `Infrastructure` implements the contracts against concrete technologies (EF Core, BCrypt, JWT). `Api` is a thin HTTP translation layer. Program.cs is the only place that wires concretes — every other class depends on abstractions.

---

## Tech stack

| Area | Choice | Why |
| --- | --- | --- |
| Runtime | .NET 10 | Latest LTS-track, matches candidate's current stack |
| Persistence | EF Core + SQLite (file-based) | Real DB for tests (not `InMemory`), matches production provider, zero infra to run |
| Architecture | Clean Architecture (4 projects) | Dependency rule is enforced at the project-reference level |
| Data access | `IGenericRepository<T, TKey>` | One repo for all entities, projection method for read optimisation, no UoW ceremony |
| Service layer | `BaseResponse<T>` envelope + enums | Consistent response shape, HTTP status derived from a single switch |
| Validation | FluentValidation injected into services | No MediatR / pipeline behaviour — one less dependency; controller never touches ModelState |
| Auth | JWT bearer (HS256, 32+ byte key) | Standard senior choice, full `TokenValidationParameters` with `ClockSkew.Zero` |
| Password hashing | BCrypt.Net-Next, work factor 12 | Industry-standard, salted, tunable — no hand-rolled crypto |
| API docs | Swashbuckle + OpenAPI 3.x | Swagger UI has the Authorize button wired |
| Frontend | React 18 + TypeScript + Vite | Fast DX, generic-first architecture |
| HTTP client | Axios wrapped in a generic `ApiClient` | One place for envelope unwrapping, token injection, error mapping |
| Backend tests | xUnit + Moq + FluentAssertions + `WebApplicationFactory<Program>` | Unit for services/validators, integration with real SQLite temp file |
| Frontend tests | Vitest + React Testing Library + MSW | Unit + component + mocked-network integration |
| Ops | Multi-stage Dockerfile + docker-compose + GitHub Actions | Reproducible local run, green-badge CI |

---

## Project structure

<details>
<summary>Click to expand</summary>

```
products-api-test/
├── global.json                          # Pins .NET 10.0.102
├── Products.slnx                        # .NET 10 XML solution format
├── src/
│   ├── Products.Domain/                 # Entities, enums. Zero deps.
│   │   ├── Entities/                    #   Product.cs, User.cs
│   │   └── Enums/                       #   UserRole.cs
│   ├── Products.Application/            # Use cases, contracts, DTOs.
│   │   ├── Abstractions/                #   IGenericRepository, IProductService, IAuthService, ITokenService, IPasswordHasher, IUserRepository
│   │   ├── Common/                      #   BaseResponse<T>, ResponseStatus, ErrorCode, AuthenticatedUser
│   │   ├── Constants/                   #   ValidationRules, AuthConstants, Messages, ConfigKeys
│   │   ├── Products/                    #   DTOs, ProductService, CreateProductValidator, ProductQueryValidator
│   │   ├── Auth/                        #   DTOs, AuthService, LoginRequestValidator
│   │   └── DependencyInjection.cs       #   AddApplication()
│   ├── Products.Infrastructure/         # EF Core, JWT, external concerns.
│   │   ├── Persistence/                 #   AppDbContext, configurations, GenericRepository, UserRepository, migrations
│   │   ├── Auth/                        #   JwtSettings, JwtTokenService, BCryptPasswordHasher
│   │   ├── Seeding/                     #   DatabaseSeeder (seeds demo admin + reader)
│   │   └── DependencyInjection.cs       #   AddInfrastructure(config)
│   └── Products.Api/                    # HTTP surface only.
│       ├── Controllers/                 #   ApiControllerBase, Health, Auth, Products
│       ├── Middleware/                  #   ExceptionHandlingMiddleware
│       ├── Extensions/                  #   ServiceCollectionExtensions, BaseResponseExtensions
│       ├── Program.cs                   #   ~35 lines composing extension methods
│       ├── appsettings.json
│       └── Dockerfile
├── tests/
│   ├── Products.UnitTests/              # 33 tests (domain, services, validators)
│   └── Products.IntegrationTests/       # 13 tests (HTTP + real SQLite)
├── client/
│   ├── src/
│   │   ├── api/                         #   ApiClient (generic), endpoints, types, BaseResponse<T> mirror
│   │   ├── hooks/                       #   useApi<T>, useMutation<TIn,TOut>
│   │   ├── features/
│   │   │   ├── auth/                    #   AuthContext, LoginForm
│   │   │   └── products/                #   ProductsPage, ProductList, ProductForm, ColourFilter, productsService
│   │   ├── components/                  #   Button, FormField, ErrorBanner, DataTable<T>, Layout
│   │   ├── App.tsx / main.tsx / index.css
│   ├── tests/                           # 12 tests (apiClient, useApi, ProductList, LoginForm)
│   └── Dockerfile + nginx.conf
├── docs/
│   ├── architecture.md                  # Deep-dive narrative
│   └── review-log.md                    # Per-phase reviewer verdicts
├── docker-compose.yml
├── .github/workflows/ci.yml
└── README.md
```

</details>

---

## Endpoints

All responses are wrapped in the `BaseResponse<T>` envelope (enums serialize as their names via `JsonStringEnumConverter`):

```json
{
  "success": true,
  "status": "Success",
  "data": { /* T */ },
  "message": "Products retrieved successfully.",
  "errorCode": "None",
  "errors": []
}
```

| Method | Path | Auth | Description | Success |
| --- | --- | --- | --- | --- |
| `GET` | `/health` | Anonymous | Service health probe | `200 OK` |
| `POST` | `/api/auth/login` | Anonymous | Exchange credentials for a JWT | `200 OK` → `LoginResponse` |
| `GET` | `/api/products` | Authenticated (any role) | List all products | `200 OK` → `ProductDto[]` |
| `GET` | `/api/products?colour={c}` | Authenticated (any role) | List products filtered by colour (case-insensitive) | `200 OK` → `ProductDto[]` |
| `POST` | `/api/products` | Admin only | Create a product | `201 Created` → `ProductDto` |

Unauthorized requests return `401`; authenticated but insufficient-role requests return `403`; validation failures return `400` with the `errors` array populated.

---

## Authentication

**JWT bearer**, HS256, with strict `TokenValidationParameters` (issuer, audience, lifetime, signing key all validated; `ClockSkew.Zero`; inbound claim remapping disabled so `sub` and `role` stay short). Signing key minimum length (32 bytes) is enforced at startup via `IValidateOptions<JwtSettings>`.

**Demo credentials** (seeded on first run):

| Username | Password | Role |
| --- | --- | --- |
| `admin` | `Admin#123` | Admin (can create + read products) |
| `reader` | `Reader#123` | Reader (can read only) |

**Using Swagger**: start the API, open `http://localhost:5113/swagger`, `POST /api/auth/login` with the admin creds, copy `data.accessToken` from the response, click **Authorize** (top-right), paste the token, now `/api/products` works interactively.

---

## Running locally

### Option 1 — Docker Compose (recommended)
```bash
docker compose up --build
```
Opens:
- Client — http://localhost:5173
- API — http://localhost:5113
- Swagger — http://localhost:5113/swagger
- Health — http://localhost:5113/health

### Option 2 — Native dotnet + npm
```bash
# Terminal 1 — API
dotnet run --project src/Products.Api
# API listens on http://localhost:5113

# Terminal 2 — Client
cd client
npm install
npm run dev
# Client at http://localhost:5173
```

The database (`products.db`) is created on first run in the working directory, migrations applied, demo users and 5 demo products seeded.

---

## Testing

### Backend
```bash
dotnet test                                      # all 46 tests
dotnet test tests/Products.UnitTests             # 33 unit tests
dotnet test tests/Products.IntegrationTests      # 13 integration tests (real SQLite)
```

### Frontend
```bash
cd client
npm test                                          # 12 tests
npm run test:watch                                # watch mode
```

Integration tests spin up the full API via `WebApplicationFactory<Program>` against a per-test-class temp-file SQLite DB, with `SqliteConnection.ClearAllPools()` + file delete in teardown so Windows doesn't flake on file locks.

---

## Design decisions

**Generic repository.** `IGenericRepository<T, TKey>` exposes `GetByIdAsync`, `GetAllAsync`, `FindAsync(Expression)`, `QueryAsync<TResult>(predicate?, projection)`, `ExistsAsync`, `AddAsync`, `UpdateAsync`, `RemoveAsync`. Reads use `AsNoTracking`. Writes auto-commit — no separate `IUnitOfWork` layer because `DbContext` already is one; wrapping it adds ceremony without value. Projection is first-class so the service never materialises entities just to throw them away in a `Select`.

**`BaseResponse<T>` + exception middleware — no overlap.** Services return `BaseResponse<T>` for **expected** outcomes (validation failure, not found, unauthorized). The `ExceptionHandlingMiddleware` only catches **unexpected** exceptions and maps them to `ServerError`. Domain code never throws for control flow.

**FluentValidation without MediatR.** `IValidator<T>` is injected straight into the service constructor and invoked at the top of each write method. Failure flows back as `BaseResponse<T>.ValidationFailure(result)` — one line, one helper. One less dependency, one fewer concept for the reviewer to parse.

**SQLite on disk (integration tests too).** The tests use a real SQLite temp file — not `InMemoryDatabase`. This catches provider-specific behaviour (case-sensitive `==` on strings, `NOCASE` collation, `decimal` precision handling) that in-memory hides. Colour filtering is case-insensitive because `Product.Colour` is configured with `UseCollation("NOCASE")` at the EF level.

**Thin controllers + `ApiControllerBase.Respond`.** Every controller action is one line: delegate to the service, hand the `BaseResponse<T>` to `Respond`. Status-code mapping lives in a single `BaseResponseExtensions.ToActionResult` switch.

**No magic values.** Every literal with meaning lives in `Constants/` — `ValidationRules` (bounds), `AuthConstants` (roles, policies, claim keys, BCrypt work factor), `Messages` (reusable response text), `ConfigKeys` (config section names, connection-string keys, CORS policy names). Role-vs-string comparisons are impossible because roles come from an enum.

**JWT sized right.** No refresh tokens, no role hierarchies, no custom claims factory — just what the test needs. But the implementation is not toy-grade: full `TokenValidationParameters`, signing-key length guard, `ClockSkew.Zero`, `DefaultMapInboundClaims = false`.

**Generic frontend.** `ApiClient` handles envelope unwrapping, JWT injection, error mapping for every call. `useApi<T>` / `useMutation<TIn,TOut>` are reusable. `DataTable<T>` takes a columns config. The Products page is ~60 lines because it just composes these.

**Minimal comments.** The code is written to be read without comments. Where a one-liner helps (e.g. "NOCASE collation so colour filter is case-insensitive at the EF translation layer"), it's there. No JSDoc, no dividers, no historical notes.

---

## Review process

Before any code landed, this design went through an internal dual-architect gate (SOLID + backend-engineering perspectives running in parallel). Each build phase — Domain / Application, Infrastructure, API, tests, frontend, ops — passed a focused review before the next phase started.

Reviewer verdicts are logged in [`docs/review-log.md`](docs/review-log.md). The must-fixes that came out of the architect review — a projection method on the repo, explicit throw-vs-return error policy, full JWT validation params, `NOCASE` collation on colour, `SqliteConnection.ClearAllPools()` in test teardown, `public partial class Program { }` for `WebApplicationFactory`, BCrypt work factor 12 — are all in the code.

---

## Out of scope

Explicit so absence is not read as oversight:

- Refresh tokens, token revocation, OAuth2 flows, SSO
- Multi-tenancy, soft deletes, audit tables
- Rate limiting, request correlation IDs, structured logging sinks
- A real message bus implementation (shown only in the system diagram)
- Production secrets management (dev uses `appsettings.Development.json`; Docker uses env vars)
- E2E browser tests with Playwright (unit + integration cover the requirement)
- Pagination / sorting beyond a simple unpaged list (test specifies "all products")
- Observability wiring (OpenTelemetry shown in the diagram but not implemented)

---

## License

MIT © [Israel Iyonsi](https://github.com/IsraelIyonsi)
