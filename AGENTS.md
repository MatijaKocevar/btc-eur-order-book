# AGENTS.md

## Project

Live BTC/EUR market depth dashboard for a take-home project.

- .NET 10 minimal API, WebSocket feed from Bitstamp, PostgreSQL 19, SignalR.
- React 19 + TypeScript 7 + Vite 8 + Tailwind CSS 4.
- Docker Compose for local and live deployment.
- Public and unauthenticated. Market data is read-only; the only mutation is the global publish interval. No order placement.

## Read first

- `docs/architecture.md`
- `docs/api.md`
- `docs/decisions.md`
- `docs/code-style.md`
- `docs/security.md`
- `docs/deployment.md`
- `README.md`

`docs/` is public. `.opencode/` is internal and must stay untracked. Planning notes live outside the repository.

## Non-negotiables

- **Audit before display.** Insert the snapshot into PostgreSQL before updating the cache, broadcasting over SignalR, or showing it in the UI.
- **No comments in code.** No C#, TypeScript, TSX, CSS, HTML, Docker, or Compose comments. Generated EF Core migrations are exempt.
- **Small components.** One class or component, one reason to change. Extract collaborators instead of growing files.
- **Names carry intent.** No abbreviations outside the domain (`Btc`, `Eur`, `Bid`, `Ask`, `Api`, `Db`, `Hub`).
- **C# naming:** PascalCase types/methods/properties/files; `I` interfaces; `_camelCase` private fields; `s_camelCase` private static fields; PascalCase constants; camelCase locals/parameters; `Async` suffix.
- **Frontend naming:** kebab-case files (`depth-chart.tsx`, `use-quote.ts`); PascalCase component exports; camelCase hooks.
- **Tailwind only.** `src/index.css` contains only `@import 'tailwindcss';`. No custom CSS, CSS modules, or styled-components.
- **No React Router.** One page. No Redux/Zustand.
- **Money and BTC use `decimal` in C#.** Never `double`.
- **No secrets in git.** Never commit `.env`, `.deploy.env`, `App_Data`, database dumps, `node_modules`, `wwwroot`, `bin`, or `obj`.
- **No commits or merges without explicit approval.** Make the change, show it, wait.
- **Branches per task.** Never work directly on `main`; merge with `git merge --no-ff`; no pull requests.
- **Commit messages are plain imperative sentences.** Never mention AI, agents, autopilot, planning, or this file.

## Backend rules

- One public type per file; file-scoped namespaces.
- Minimal APIs only. Endpoints validate and map; business logic lives in services.
- `Api/` registers routes and maps results; response records and mappers live in `Contracts/`.
- Registration extension methods live with the layer they wire; `Program.cs` stays a composition root.
- `OrderBookIngestionService.IngestSnapshotAsync` is the only path that audits, caches, and publishes a snapshot.
- `BitstampOrderBookParser` owns decimal parsing and sort invariants: bids descending, asks ascending.
- `QuoteCalculator` is pure, stateless, and never rounds internally.
- PostgreSQL access goes through `ISnapshotAuditStore` and `IDbContextFactory<AuditDbContext>`.
- The audit table is append-only. No update or delete paths.
- Schema changes require an EF Core migration.
- WebSocket reconnect/resubscribe logic lives in `BitstampWebSocketService`.
- Publish cadence is global and configurable through `GET/PUT /api/settings`; allowed values are `1`, `3`, `10`.
- Rate limits and security headers stay enabled. Do not weaken them for convenience.

## Frontend rules

- Components render. Hooks own data fetching and state. `shared/lib/` is pure functions and the typed fetch wrapper.
- Code is sliced by page section under `src/features/<section>/`; shared code lives under `src/shared/`; tests sit next to the code they cover.
- Every fetch uses `AbortController` or an explicit reason not to.
- Every `useEffect` that subscribes or fetches returns cleanup.
- No `any`; use `unknown` plus a small guard at API boundaries.
- No `dangerouslySetInnerHTML` for exchange-provided values.
- Stable keys in lists (`snapshot.id`, not index).
- Format EUR/BTC in `shared/lib/format.ts`; chart math in `features/market-depth/depth-series.ts`.
- ESLint runs with `--max-warnings 0`; Prettier `format:check` must pass.
- No `eslint-disable` comments.

## API

| Method | Route | Purpose |
|---|---|---|
| GET | `/api/order-book` | Latest audited snapshot |
| GET | `/api/quote?amount=10` | Buy quote walking the ask side |
| GET | `/api/audit/snapshots?limit=20` | Recent audit summaries |
| GET | `/api/settings` | Current publish interval |
| PUT | `/api/settings` | Set interval to 1, 3, or 10 seconds |

SignalR hub: `/hubs/order-book`, message `OrderBookUpdated`.

## Verify before saying done

Backend:

```bash
dotnet build BsgOrderBook.slnx
dotnet test BsgOrderBook.slnx
dotnet format --verify-no-changes BsgOrderBook.slnx
```

Frontend:

```bash
cd src/BsgOrderBook.Web/ClientApp
npm run build
npm test
npm run lint
npm run format:check
```

Docker:

```bash
docker compose up -d --build
docker compose ps
curl -sS http://localhost:8080/api/order-book
```

Every feature or fix needs a test where it makes sense. If a change affects the audit invariant, test it explicitly.

## Git

```bash
git switch main
git switch -c <type>/<short-name>
# make the change
git add <explicit files>
git commit -m "<plain imperative message>"
git switch main
git merge --no-ff <branch>
git branch -d <branch>
```

Do not stage with `git add .`. Do not commit `.opencode/`, `.env`, or `.deploy.env`.
