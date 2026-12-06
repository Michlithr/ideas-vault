# Auth: login and password change

Reference implementation for features (see `Features/AGENTS.md`). This file records the
security decisions behind it.

## Map
| Where | Responsibility |
|---|---|
| `AuthController` | `POST /auth/login` (anonymous), `POST /auth/change-password` (authenticated) |
| `AuthService` | All credential logic: lookup, hash verification, rehash, password change |
| `AuthPolicy` | Username/password rules, shared by the API requests and the `create-user` CLI |
| `Infrastructure/Auth/` | Token issuing (`ITokenService`), current user (`ICurrentUser`), JWT and rate-limit setup |

## Decisions & don'ts
- No registration endpoint: users are created only with the `create-user` CLI.
- Unknown user and wrong password return the identical 401 body. For an unknown user,
  `AuthService` still verifies against a dummy hash so both paths take the same time
  (prevents username enumeration). Don't short-circuit either path.
- A login with `SuccessRehashNeeded` re-hashes and saves, so old hashes upgrade silently.
- Change password requires the current password. "New equals current" is rejected by request
  validation (400 on `NewPassword`) before any hash work.
- A valid token whose user no longer exists returns 401 "Session is no longer valid", not 404.
- Both endpoints use the `Login` rate-limit policy (`Constants/RateLimitPolicies`): per IP, limits from config
  `RateLimiting:Login` (default 5 per 60 s), 429 with `Retry-After`.
- Password and username limits live only in `AuthPolicy` / `UserLimits`; never duplicate the numbers.

## Gotchas
- TEMPORARY: tokens stay valid until expiry after a password change. Replace this item with the
  revocation mechanism once implemented.
