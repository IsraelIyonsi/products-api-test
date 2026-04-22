# Architecture — Products Service

This document expands on the architecture diagrams in the root README. The README shows *what* the layout is; this document explains *why*.

## 1. Clean Architecture boundaries

Four projects. Dependencies flow inward only.

| Project | Depends on | Knows about |
| --- | --- | --- |
| `Products.Domain` | nothing | Business entities, invariants, enums |
| `Products.Application` | `Products.Domain` | Use cases, contracts, DTOs, validators, response envelope |
| `Products.Infrastructure` | `Products.Application` | EF Core, SQLite, BCrypt, JWT, options classes |
| `Products.Api` | `Products.Application`, `Products.Infrastructure` | HTTP, controllers, middleware, DI composition |

The reason the `Api` project is allowed to reference `Infrastructure` is so `Program.cs` can call `services.AddInfrastructure(config)`. This is the composition root — the only place concretes are wired. Every other class takes its dependencies via interfaces from `Application`.

**Consequence**: `Application` has no reference to a database, an HTTP framework, or a file system. `ProductService` can be unit-tested by handing it a `Mock<IGenericRepository<Product,int>>` and a `CreateProductValidator`. No fixture, no host, no SQLite required.

## 2. Generic repository shape

```csharp
public interface IGenericRepository<TEntity, TKey> where TEntity : class
{
    Task<TEntity?> GetByIdAsync(TKey id, CancellationToken ct = default);
    Task<IReadOnlyList<TEntity>> GetAllAsync(CancellationToken ct = default);
    Task<IReadOnlyList<TEntity>> FindAsync(Expression<Func<TEntity, bool>> predicate, CancellationToken ct = default);
    Task<IReadOnlyList<TResult>> QueryAsync<TResult>(
        Expression<Func<TEntity, bool>>? predicate,
        Expression<Func<TEntity, TResult>> projection,
        CancellationToken ct = default);
    Task<bool> ExistsAsync(Expression<Func<TEntity, bool>> predicate, CancellationToken ct = default);
    Task<TEntity> AddAsync(TEntity entity, CancellationToken ct = default);
    Task UpdateAsync(TEntity entity, CancellationToken ct = default);
    Task RemoveAsync(TEntity entity, CancellationToken ct = default);
}
```

Why each method earns its keep:

- `GetByIdAsync` — scalar lookup by primary key, returns nullable (no `KeyNotFoundException` for control flow).
- `GetAllAsync` / `FindAsync` — materialise entities when the caller needs to mutate them (e.g. `Update` after `GetById`).
- `QueryAsync<TResult>` — projection to a DTO with `AsNoTracking`, translated to SQL. The Products "list" and "filter by colour" endpoints use this path so we never hydrate full entities just to map them.
- `ExistsAsync` — predicate existence check without materialising.
- `AddAsync` / `UpdateAsync` / `RemoveAsync` — write operations that auto-commit. No explicit `SaveChangesAsync` because there is no `IUnitOfWork` layer; at this scope it would be ceremony.

## 3. Response envelope + error policy

`BaseResponse<T>`:
```csharp
public sealed class BaseResponse<T>
{
    public bool Success { get; init; }
    public ResponseStatus Status { get; init; }   // enum, not string
    public T? Data { get; init; }
    public string? Message { get; init; }
    public ErrorCode ErrorCode { get; init; }
    public IReadOnlyList<string> Errors { get; init; } = Array.Empty<string>();

    public static BaseResponse<T> Ok(T data, string? message = null);
    public static BaseResponse<T> Created(T data, string? message = null);
    public static BaseResponse<T> ValidationFailure(ValidationResult result);
    public static BaseResponse<T> NotFound(string message);
    public static BaseResponse<T> Unauthorized(string message);
    // ...
}
```

**Policy**: services return `BaseResponse<T>` for every expected outcome. The `ExceptionHandlingMiddleware` only catches unexpected exceptions and maps them to `ServerError`. No overlap, no double representation. The status enum maps to HTTP via a single static switch in `BaseResponseExtensions.ToActionResult`.

## 4. JWT details

Configuration (`appsettings.json`):
```json
{
  "Jwt": {
    "Key": "min-32-bytes-in-UTF-8",
    "Issuer": "products-api",
    "Audience": "products-api-clients",
    "AccessTokenMinutes": 60
  }
}
```

`JwtSettings` is bound via `AddOptions<JwtSettings>().ValidateDataAnnotations().Validate(...).ValidateOnStart()`. If the key is shorter than 32 bytes, the app fails to start with a clear message. This is the #1 thing senior reviewers check — token length is enforced, not documented away.

`TokenValidationParameters` sets all five flags to `true` (issuer, audience, lifetime, issuer signing key, signed token required) with `ClockSkew = TimeSpan.Zero`. `JwtSecurityTokenHandler.DefaultMapInboundClaims = false` so `sub` and `role` don't get rewritten to long URI claim types.

## 5. Testing strategy

**Unit tests** (xUnit + Moq + FluentAssertions, 33 tests):
- `Product` domain invariants — guard clauses for empty name/colour, negative price.
- `CreateProductValidator` / `ProductQueryValidator` / `LoginRequestValidator` — rule-by-rule.
- `ProductService` — create/get/filter with a mocked repo. Never touches EF.
- `AuthService` — login success, unknown user, wrong password, validation failure.

**Integration tests** (`WebApplicationFactory<Program>` + real SQLite, 13 tests):
- `HealthController` — `200 OK`, anonymous.
- `AuthController` — valid credentials → token, wrong password → `401`, bad payload → `400`.
- `ProductsController` — unauthenticated → `401`, reader `POST` → `403`, admin `POST` → `201`, any authenticated `GET` → `200`, colour filter works (case-insensitive), unknown colour → empty list.

The `ApiFactory` creates a unique temp-file DB per test class, runs the migration, lets the seeder create demo users + products. Teardown calls `SqliteConnection.ClearAllPools()` before deleting the file — on Windows, SQLite holds file locks until pools are cleared, and tests flake without this.

## 6. Deliberate non-choices

Things reviewers sometimes flag as "why didn't you":

- **No MediatR** — no command/query dispatch justifies the indirection at three endpoints. `IProductService` is the use-case boundary.
- **No AutoMapper** — entity → DTO is three lines inline (or an `Expression<Func<T,TDto>>` in `ProductProjections`). Adding a mapper library for this adds weight without clarity.
- **No `IUnitOfWork`** — `DbContext` is one. Auto-commit on write is fine at this scope; batch transactions can be added to the repo if needed.
- **No `IdentityServer` / ASP.NET Identity** — overkill for a 2-user seeded auth demo. BCrypt + JWT is the right-sized pick.
- **No observability** — shown in the diagram, not implemented, to keep the scope honest.
