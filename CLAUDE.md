@AGENTS.md

## Claude-specific
- Before working in a folder, read every `AGENTS.md` on the path from the root to that folder (they are not loaded automatically).
- Before a PR: compare the branch diff with the affected `AGENTS.md` files and propose updates for approval.
- Skills: `deep-review` before opening a PR; tutor/teaching mode for .NET/C#, NestJS, PostgreSQL and Docker work.
- `.env`, `.env.*` and user-secrets are blocked by the sandbox. Ask for values such as `BACKEND_PORT`, never try to read them.
