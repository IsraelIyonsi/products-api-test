# Review log

Each phase passed a focused internal review before the next phase started. This log records the verdicts and the concrete changes applied.

## Phase 1 — Architecture (approved plan) — dual-architect gate

Two architects reviewed the plan in parallel, from independent perspectives.

### Reviewer A — SOLID / DRY focus
Verdict: **APPROVE WITH MINOR REVISIONS**.

Must-fixes raised, all applied before Phase 3 coding:

1. Add a projection method to `IGenericRepository<T>` so the service can project to DTO without tracking entire entities — implemented as `QueryAsync<TResult>(Expression<Func<T,bool>>?, Expression<Func<T,TResult>>, CancellationToken)`.
2. Document the throw-vs-return error policy explicitly: middleware catches only unexpected exceptions; services return `BaseResponse<T>` for every expected outcome. No control-flow exceptions in domain code. (Documented in `docs/architecture.md` §3 and `README.md` Design decisions.)
3. DRY-up validator → BaseResponse mapping with a single helper — implemented as `BaseResponse<T>.ValidationFailure(ValidationResult)`.
4. Lock down JWT `TokenValidationParameters` — issuer/audience/lifetime/signing-key validation, `ClockSkew.Zero`, `DefaultMapInboundClaims = false`, min key-length guard — implemented in `ServiceCollectionExtensions.AddJwtAuthentication` and `JwtSettings` (`ValidateDataAnnotations` + `Validate` + `ValidateOnStart`).
5. Add role-based authorization integration tests — `Post_as_reader_returns_403` and `Get_as_reader_returns_200` in `ProductsEndpointsTests`.

### Reviewer B — Backend engineering focus
Verdict: **APPROVE WITH MINOR REVISIONS**.

Must-fixes raised, all applied:

1. Colour-filter case-sensitivity: `StringComparison.OrdinalIgnoreCase` does not translate in EF Core + SQLite — applied `UseCollation("NOCASE")` on `Product.Colour` in `ProductConfiguration`, kept the predicate as a plain `==`.
2. Migration strategy: `Database.MigrateAsync()` on startup + a committed initial migration (`20260422084014_InitialCreate`). No `EnsureCreated()`.
3. Integration test DB cleanup: per-test-class `Guid.NewGuid()` temp file + `SqliteConnection.ClearAllPools()` before `File.Delete()` in `DisposeAsync`.
4. `public partial class Program { }` appended to `Program.cs` so `WebApplicationFactory<Program>` can resolve it.
5. BCrypt.Net-Next for password hashing; work factor `12` lives in `AuthConstants.BCryptWorkFactor`.

## Phase 2 — Solution scaffolding — self-review
`Products.sln` with 4 src + 2 test projects, .NET 10 pinned via `global.json`, project references match the dependency rule (Application → Domain; Infrastructure → Application; Api → Application, Infrastructure; tests reference what they test). `.editorconfig`, `.gitignore` in place. Verified clean `dotnet build` (0 warnings, 0 errors).

## Phase 3 — Domain + Application — self-review (code-reviewer equivalent)
- Entities have private setters, constructor guard clauses, and named mutation methods.
- `IGenericRepository<TEntity, TKey>` generic in key type, all methods take `CancellationToken`.
- `BaseResponse<T>` has factory methods for every `ResponseStatus` plus `ValidationFailure(ValidationResult)`.
- Constants grouped by concern: `ValidationRules`, `AuthConstants` (with nested `Roles`, `Policies`, `Claims`), `Messages`, `ConfigKeys`.
- Validators live alongside their DTOs, services depend on `IValidator<T>` by constructor.
Build: clean.

## Phase 4 — Infrastructure — self-review
- `GenericRepository<T,TKey>` uses `AsNoTracking()` on all reads; writes auto-commit.
- `UserRepository` extends the generic repo with `FindByUsernameAsync`.
- `ProductConfiguration` applies `NOCASE` collation to `Colour`, `HasPrecision(18, 2)` on `Price`, index on `Colour`.
- `UserConfiguration` applies `NOCASE` collation to `Username`, unique index, `Role` stored as string via `HasConversion<string>()`.
- `JwtSettings` validated via DataAnnotations + symmetric-key length check.
- `JwtTokenService` injects `TimeProvider` for testable time.
- `BCryptPasswordHasher` reads work factor from `AuthConstants`.
- `DatabaseSeeder` is idempotent per user to survive repeated migrations.
Build: clean.

## Phase 5 — API layer — self-review
- `Program.cs` is 35 lines, middleware order locked: exception → swagger (dev) → https → routing → cors → authentication → authorization → map controllers.
- `ApiControllerBase.Respond<T>(BaseResponse<T>)` centralises envelope → `IActionResult` mapping.
- `ExceptionHandlingMiddleware` catches only unexpected exceptions, returns `BaseResponse<object>.ServerError(...)`.
- `Swashbuckle` wired with `OpenApiSecuritySchemeReference` (Microsoft.OpenApi 3.x API) so the Authorize button works.
- Authorization policies registered: `CanCreateProducts` requires Admin role, `CanReadProducts` requires any authenticated user.
- `public partial class Program { }` appended for `WebApplicationFactory`.
Build: clean.

## Phase 6 — Backend tests — self-review (test-automator equivalent)
**46 tests green**:
- Domain guard clauses (6 tests)
- Validators — name, colour, price, username, password bounds (10 tests)
- `ProductService` happy + sad paths for create + list + filter (5 tests)
- `AuthService` happy + 3 sad paths (4 tests)
- Integration: health anonymous, auth login success / 401 / 400, products 401 / 403 / 201 / 200 / colour filter / case-insensitivity / unknown colour (13 tests)

## Phase 7–9 — Frontend — self-review
**Generic-first design**:
- `ApiClient` exposes `get/post/put/delete<T>` — one place for envelope unwrap, bearer injection, error mapping.
- `useApi<T>` and `useMutation<TIn,TOut>` cover every fetch in the app.
- `DataTable<T>` accepts columns config; `ProductList` is a thin wrapper.
- `AuthContext` handles session persistence, token wiring.

**12 tests green** — apiClient (5), useApi (3), ProductList (2), LoginForm (2). MSW used for LoginForm + apiClient network mocking.

Build: `tsc --noEmit && vite build` clean.

## Phase 10 — Ops — self-review
- API Dockerfile: multi-stage, `dotnet/sdk:10.0` → `dotnet/aspnet:10.0`, publishes to `/app/publish`, runs on port 8080.
- Client Dockerfile: node:20-alpine build → nginx:1.27-alpine serve, SPA fallback in nginx.conf.
- `docker-compose.yml`: named volume for SQLite persistence, env vars for JWT + connection string, healthcheck on API, client depends on `service_healthy`.
- GitHub Actions: parallel backend (setup-dotnet → build → test → upload TRX) + frontend (setup-node → npm ci → build → test) jobs on push/PR to main.

## Phase 11 — README — self-review (documentation-expert equivalent)
Landing-page README with:
- Two Mermaid diagrams inline (system context + service layering) rendering natively on GitHub.
- Tech-stack table with "Why" column for every choice.
- Endpoints table with auth + response.
- Demo credentials table.
- Three run paths (docker compose / dotnet+npm / dev tips).
- Design decisions prose linking to the review log.
- Explicit out-of-scope section.

## Phase 12 — Final DRY + SOLID sweep

An independent code review agent read the codebase and produced a sweep report. Verdict: **APPROVE WITH MINOR REVISIONS** — architecture sound; 5 blocking items and 10 non-blocking items raised, all fixed before push.

**Blocking (fixed)**:
1. Frontend `new ApiError(7, ...)` → `new ApiError(ResponseStatus.ServerError, ...)` in `useApi.ts`, `useMutation.ts`, `LoginForm.tsx`.
2. Added `client/src/features/auth/roles.ts` with `UserRole` enum; retyped `AuthSession.role` and `LoginResponse.role`; replaced `ROLE_ADMIN` with `UserRole.Admin` in `AuthContext`.
3. Changed backend `LoginResponse.Role` from `string` to `UserRole`; dropped `.ToString()` in `AuthService.LoginAsync`; registered `JsonStringEnumConverter` in `Program.cs` so enums serialize as names.
4. Lifted `"ok"` and `"Products API"` out of `HealthController` into a new `ApiInfo` constants class.
5. Collapsed duplicated `ProductService.ToDto` into a single compiled delegate over `ProductProjections.ToDto`.

**Non-blocking (fixed)**:
- `AuthConstants.JwtMin/MaxAccessTokenMinutes` (killed `1440` in `JwtSettings.Range`).
- `ValidationRules.ProductPricePrecision = 18`, `PasswordHashMaxLength = 255`, `UserRoleNameMaxLength = 32` (killed the literals in EF configs).
- New `DbCollations.CaseInsensitive = "NOCASE"` (killed the string literal in two EF configs).
- Raw `"Authorization"`, `"bearer"`, `"JWT"` moved to `AuthConstants`. Raw `"Content-Type"`, `"application/json"`, JWT token storage key moved to `client/src/api/http.ts` (`HTTP` constants object); `apiClient.ts` uses them.
- Fixed the `services.BuildServiceProvider()` anti-pattern in `AddJwtAuthentication` — now uses `AddOptions<JwtBearerOptions>().Configure<IOptions<JwtSettings>>(...)` which reads from the real container.
- Rewrote `ProductsService.getAll` to pass `{ params: { colour } }` via axios; removed the hand-rolled `byColour` URL helper; added `QueryParams.colour` constant.
- `BaseResponse<T>.Success` is now a computed property (`Status is Success or Created`); factory methods no longer set it manually.
- Test fixture (`ApiFactory`) now composes config keys from `ConfigKeys.DatabaseConnectionString`, `AuthConstants.JwtConfigSection`, and `nameof(JwtSettings.X)` — no raw config keys.
- `ProductList` has a local `CURRENCY_CODE` constant (no more `'USD'` inline).

All 46 backend tests + 12 frontend tests remained green after refactor.

## Phase 13 — Principal sign-off

Independent principal-level review: **APPROVE FOR PUSH**. No structural blockers. Four high-impact polish items raised, all applied:

1. README JSON envelope example corrected to match the wire format — `"status": "Success"`, `"errorCode": "None"` (since `JsonStringEnumConverter` is registered, enums serialize as their names).
2. Frontend `ResponseStatus` and `ErrorCode` enums converted from numeric to string enums to match the backend wire format exactly. Test fixtures (`apiClient.test.ts`) now send enum members whose ordinals align with real responses.
3. `SESSION_STORAGE_KEY` literal in `AuthContext.tsx` moved to `HTTP.storageKeys.session` in `client/src/api/http.ts` — all storage keys now live in one place.
4. `UseHttpsRedirection` is now skipped when `DOTNET_RUNNING_IN_CONTAINER=true`, eliminating the "Failed to determine the https port" log warning under docker-compose where the API binds HTTP-only on port 8080.

Principal highlighted three strengths for the submission cover note: the dependency rule is enforced by project references (not convention); integration tests run against real file-backed SQLite with proper pool cleanup; JWT setup uses `ClockSkew.Zero`, `DefaultMapInboundClaims = false`, options-validation on startup. One question to pre-empt: Swagger is dev-only by design.

All 58 tests (46 backend + 12 frontend) green after the polish pass.

