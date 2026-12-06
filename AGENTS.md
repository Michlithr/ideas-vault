# Ideas Vault

Shared household app for saving ideas (places, recipes, films, gifts) so they stop getting lost.
Monorepo: `backend/` (ASP.NET Core API, .NET 10), `frontend/` (planned, empty), `docker-compose.yml` (Postgres 16 + backend).

## How these docs work
- The root, each app and each important folder has an `AGENTS.md`. Before changing files, read the nearest
  `AGENTS.md` files above them (root → app → folder). Each level adds detail; it does not repeat its parent.
- Docs are part of the change: a PR that adds a folder, changes a convention or makes a decision updates
  the affected `AGENTS.md` files in the same PR.
- A "Map" section lists key entry points and what they're responsible for. It is curated, never a full file list.

## Commands (from repo root)
| Task | Command |
|---|---|
| Build | `dotnet build backend/IdeasVault.slnx` |
| Test | `dotnet test backend/IdeasVault.slnx` |
| Format check (CI fails on it) | `dotnet format backend/IdeasVault.slnx --verify-no-changes` |
| DB only | `docker compose up -d postgres` |
| Everything in Docker | `docker compose up -d --build` |
| Apply migrations (from host) | `dotnet ef database update --project backend/IdeasVault.Api` |
| Create a user (Docker) | `docker compose exec backend dotnet IdeasVault.Api.dll create-user <name>` |

Full first-time setup: `README.md`.

## Configuration & secrets
- Environment values live in the root `.env` (template: `.env.example`). Compose refuses to start without the required ones.
- Running on the host, the API reads DB settings from .NET user-secrets (`backend/scripts/setup-dev-secrets.sh` copies them from `.env`).
- Migrations are NOT applied on startup; apply them from the host.
- Never read, print or commit `.env`, user-secrets or keys. If you need a value, ask.

## Workflow
- Branch: `feat/<issue>-<slug>` from `main`.
- Commit: `#<issue> <lowercase summary>`, small and focused.
- CI (`.github/workflows/ci.yml`) on PRs to `main`: restore → format check → build (Release) → test.
- Ask before adding dependencies.

## Rules everywhere
- No secrets in code, config files or logs; never log passwords or tokens.
- Don't weaken security defaults (auth, validation, rate limits) to make something work. Raise it instead.

## Not a source of truth
`tasks/` holds temporary personal notes. They may be stale or deleted, so don't rely on them or link to them.
