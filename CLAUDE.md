# Portal Panel

A generic, business-agnostic portal backend: .NET 11 / ASP.NET Core 11, EF Core 11 + MySQL (`Microting.EntityFrameworkCore.MySql`, a maintained Pomelo fork with the same `UseMySql` API; Pomelo itself has no EF Core 11 release), MediatR, FluentValidation, Clean Architecture. It provides auth (JWT access + refresh tokens), users, roles, permissions, multi-tenancy, generic CRUD and a query engine. **Do not add domain-specific (business) entities to the core unless asked.**

## Frontend

The Vue frontend lives in `Bdiwy/invoice-hub-frontend-vue` (locally `../invoice-hub-frontend-vue`, with its own `CLAUDE.md`). It calls this API at `http://localhost:5039` (`VITE_API_URL`) and runs on `http://localhost:5173`, which is the only origin the `AllowFront` CORS policy in `Program.cs` allows. Keep API routes in sync with the frontend's `src/lib/api/routes.ts`.

## Commands

```bash
dotnet build PortalPanel.sln
dotnet run --project Api                      # applies migrations + seeds on startup
docker-compose up -d --build                  # API (:5000), MySQL (:3306), phpMyAdmin (:8081)

# Migrations (run from Api/)
dotnet ef migrations add <Name> --project ../Infrastructure
dotnet ef database update --project ../Infrastructure
```

`Program.cs` uses `ServerVersion.AutoDetect(connectionString)`, so `dotnet ef` needs a reachable MySQL. There is no test project yet.

## Layers

- **Domain**: entities (`Domain/Entites/`, sic), `BaseDomainEntity`, query-engine configs, DI marker interfaces. No dependencies.
- **Application**: MediatR handlers (`Handlers/AuthHandlers`, `Handlers/CommonHandlers`), DTOs, validators, `AuthService`, query/command interfaces.
- **Infrastructure**: `ApplicationDbContext`, EF configurations (`Data/Configurations`), migrations, query/command implementations, query engine, JWT, seeder.
- **Api**: controllers, middlewares, `Program.cs` wiring.

## Conventions

- **Namespaces are mixed**: some files use `PortalPanel.<Layer>...`, others plain `<Layer>...` (e.g. `Application.Handlers.CommonHandlers` vs `PortalPanel.Application.Handlers.CommonHandlers` both exist). Match the file's neighbours; check `using`s when moving types.
- **Folder name typo**: entities live in `Domain/Entites/` and `BaseDomainEntity` is in namespace `Domain.Entites`, while other entities use `Domain.Entities`. Keep as is unless asked to fix.
- **DI by marker interface** (Scrutor scan): implement `IScopedService`, `ITransientService`, `ISingletonService` or `IRegisterAsSelf` instead of registering manually.
- **Generic CRUD**: `Application/DependencyInjection.cs` closes `GetAll<T>`, `GetTEntityByIdRequest<T>`, `CreateRequest<T>` handlers for every `BaseDomainEntity` subclass. See `.agents/somthing to be aware/PortalPanel-MediatR-and-Query-Guide.md` for why (open generics don't resolve with Scrutor).
- Only properties marked `[IncludeInResponse]` are returned in responses.
- Every entity gets tenant + audit fields and soft-delete from `BaseDomainEntity`; EF configs inherit `BaseConfig<T>` and call `ConfigureBase(builder)`.

## Adding a new entity

1. Entity in `Domain/Entites/` inheriting `BaseDomainEntity`; mark returned props with `[IncludeInResponse]`.
2. EF config in `Infrastructure/Data/Configurations/` (`BaseConfig<T>, IEntityTypeConfiguration<T>`), and a `DbSet` in `ApplicationDbContext`.
3. Query config in `Domain/QueryEngineConfigs/` (`QueryConfiguration<T>`), **registered** in `QueryConfigurationRegistry` (GetAll throws without it).
4. Controller: `[ApiController] [Route("api/...")] public class XController : BaseController<X> {}`. Generic create/update never trust the body's `Id`, `TenantId`, audit or soft-delete fields, or the `CreatedBy`/`UpdatedBy`/`DeletedBy` navigations: `EntityWriteGuard` resets them. `CommonCommands` saves only the entity itself, never related objects on its navigations, so set relationships through foreign-key properties (`RoleId`), not nested objects.
5. Validator (optional): one `AbstractValidator<X>` (on the entity itself) in `Application/Requests/`. `CreateRequestValidator<X>`/`UpdateRequestValidator<X>` (registered per entity in `Application/DependencyInjection.cs`) run it for both create and update. Write `AbstractValidator<CreateRequest<X>>` only for create-only rules.
6. Add a migration.

## Errors and results

- **Do not throw for expected failures.** Handlers and services return `Result` / `Result<T>` (`Application/Common/Results`): return an `Error` (`Error.Validation`, `NotFound`, `Conflict`, `Unauthorized`, `Forbidden`, `BadRequest`) and the implicit conversions do the rest. Controllers call `result.ToActionResult(...)` (`Api/Results`), which maps `ErrorType` to the status code.
- Every error response has one shape, `ApiErrorResponse`: `{ status, error, message, errors? }`, where `error` is a stable code (`ValidationError`, `ConflictError`, ...) and `errors` maps property names to messages.
- Validation: FluentValidation validators target **MediatR requests** (e.g. `AbstractValidator<LoginCommand>` with `RuleFor(x => x.RequestDto.Email)`); `Application/Behaviors/ValidationBehavior` runs them and returns a failed `Result` without calling the handler. Errors are keyed by the leaf property name (`Email`). A validated request must return `Result`/`Result<T>`.
- Middleware that rejects a request writes the error with `context.WriteErrorAsync(error)` and stops; it does not throw.
- `GlobalExceptionHandler` (`IExceptionHandler`) is only the safety net for bugs/infrastructure failures: logs and returns a translated 500.

## Translations

- Text sent to clients is always translated, never a key. Inject `IStringLocalizer` (one shared, singleton `JsonStringLocalizer`) and use the constants in `Application/Localization/MessageKeys.cs`: `localizer[MessageKeys.Auth.EmailInUse]`, or with arguments `localizer[key, arg]`.
- Translations live in `Infrastructure/Resources/Localization/{culture}.json` (nested JSON, dotted keys; embedded resources). Add every new key to **all** files (`en.json`, `ar.json`). A new `{culture}.json` file is picked up as a supported culture automatically.
- Culture per request: `?culture=ar`, then `Accept-Language`; default `en`, unknown cultures fall back to `en`. The response carries `Content-Language`.
- FluentValidation's built-in messages are already translated by culture; property display names come from `Fields.<PropertyName>` and entity names (used in "not found") from `Entities.<EntityName>`. Add both when adding entities or validated fields.

## Query engine

List endpoints read query-string options (parsed by `QueryOptionsMiddleware`): pagination, `?search=term`, `?filter=key1:v1,key2:v2`, `?sort=key&sort-direction=asc|desc`. Only fields whitelisted in the entity's query config are allowed; anything else returns a 400 with problems keyed `search`, `filter`, `sort`.
