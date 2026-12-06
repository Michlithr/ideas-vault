# Infrastructure: plumbing shared by features

## Belongs here / doesn't
- Here: authentication, persistence (DbContext, entity configurations, interceptors), options classes,
  and each area's `Add<Area>` DI extension.
- Not here: business logic or HTTP endpoints (`Features/`), entity classes (`Entities/`).

## Map
| Where | Responsibility |
|---|---|
| `Auth/AuthExtensions` | `AddAuth`: JWT bearer, fallback "authenticated" policy, password hasher, rate limiter, `IAuthService` |
| `Auth/JwtTokenService` | Issues tokens (HS256) via `ITokenService`; lifetime from `Jwt:LifetimeMinutes` |
| `Auth/ConfigureJwtBearerOptions` | Token validation: issuer, audience, signing key, lifetime, 30 s clock skew |
| `Auth/ICurrentUser`, `HttpCurrentUser` | The caller's `UserId` / `HouseholdId`, read from claims |
| `Data/PersistenceExtensions` | `AddPersistence`: builds the connection string from the `Db` config section |
| `Data/AppDbContext` | DbSets; applies every configuration in the assembly; enables `citext` |
| `Data/Configurations/` | One `<Entity>Configuration` per entity |
| `Data/Interceptors/UpdatedAtInterceptor` | Sets `UpdatedAt` on every added/modified `BaseEntity` |

## Conventions
- Options: a class per config section, registered with `Bind` + `ValidateDataAnnotations` +
  `ValidateOnStart`, so bad config fails at startup, not on first request.
- Claims: names come from `ClaimNames` only (`sub`, `household_id`). `MapInboundClaims = false`, so
  claims keep their raw JWT names. Read them through `ICurrentUser`, not `HttpContext.User`.
- Entity configurations derive from `BaseEntityConfiguration<T>` and call `base.Configure(builder)` first.
  Column lengths come from `Constants/`; check constraints are named `CK_<Table>_<Column>_<Rule>`;
  foreign keys use `DeleteBehavior.Restrict` unless a cascade is a deliberate decision.
- Never set `UpdatedAt` by hand; the interceptor owns it.

## Decisions & don'ts
- Usernames are `citext` with a unique index: case-insensitive, without lowercasing in code.
- Secrets (`Jwt:Secret`, `Db:Password`) come only from environment variables (Docker: Compose reads `.env`)
  or user-secrets (host: `backend/scripts/setup-dev-secrets.sh`), never `appsettings*.json`.
- `ICurrentUser` throws outside an HTTP request (CLI, background work); pass ids explicitly there.
