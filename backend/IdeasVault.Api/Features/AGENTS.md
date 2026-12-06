# Features: one folder per HTTP feature (vertical slice)

## Reference example
`Auth/`: copy its shape for new features. `Health/` is legacy (minimal API, no service): don't copy it.

## Belongs here / doesn't
- Here: controller, service + interface, request/response records, result types, feature-only constants.
- Not here: entities (`Entities/`), EF configurations (`Infrastructure/Data/Configurations/`),
  plumbing such as auth or persistence (`Infrastructure/`), constants shared with other features
  or entity configs (`Constants/`).

## Files in a feature folder (flat, no subfolders)
| File | Shape |
|---|---|
| `<Feature>Controller.cs` | `[ApiController]`, `[Route("<feature>")]` (lowercase, no `/api` prefix), sealed, injects `I<Feature>Service`. Thin: call the service, map the result to HTTP. |
| `I<Feature>Service.cs`, `<Feature>Service.cs` | Business logic, sealed, uses `AppDbContext` directly, returns result types. |
| `<Action>Request.cs` | Sealed record with DataAnnotations; `IValidatableObject` for cross-field rules. |
| `<Action>Response.cs` | Sealed record. |
| `<Action>Result.cs` | Abstract record + sealed nested outcomes. |
| `<Feature>Policy.cs` | Feature-only constants (limits, patterns). |

## Adding a new feature
1. Create `Features/<Feature>/` with the files above.
2. Each action: a `CancellationToken ct` parameter passed to the service; `[ProducesResponseType]` for every non-2xx status.
3. Anonymous endpoint? Add `[AllowAnonymous]` explicitly; otherwise auth applies by default.
4. Take the caller from `ICurrentUser` (`UserId`, `HouseholdId`), never from the request body.
5. Register the service per the DI rule in `backend/AGENTS.md`.
6. New entity: class in `Entities/`, configuration in `Infrastructure/Data/Configurations/`,
   `DbSet` in `AppDbContext`, then a migration.
7. Tests in `IdeasVault.Api.Tests/<Feature>/`; manual requests in `IdeasVault.http`.
8. Decisions worth recording? Add `Features/<Feature>/AGENTS.md`.

## Decisions & don'ts
- Every query on household data filters by `ICurrentUser.HouseholdId`; a user never reads or changes another household's data.
- Controllers hold no logic beyond mapping results to HTTP.
- Expected outcomes (not found, invalid input, conflict) are result types, never exceptions.
