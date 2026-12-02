# BTC/EUR Order Book Dashboard

A live BTC/EUR market depth dashboard. The .NET 10 backend streams Bitstamp's public order book over WebSocket, writes every displayed snapshot to PostgreSQL before it can be displayed, pushes updates over SignalR, and calculates buy quotes by walking the ask side. The React 19 + TypeScript client renders the depth chart, a live quote panel, and the recent audit entries. Everything runs with Docker Compose.

![BTC/EUR market depth dashboard](docs/screenshot.png)

## Prerequisites

**Docker path**

- Docker Engine with the Compose plugin.

**Local development**

- .NET 10 SDK.
- Node.js 26 LTS and npm.
- Docker for the PostgreSQL container.

The .NET SDK version is pinned in `global.json`; the Docker images use the .NET 10 and Node 26 tags.

## Run with Docker

```bash
cp .env.example .env
docker compose up -d --build
```

Open <http://localhost:8080>. The first build compiles the React client, publishes the .NET app, and starts PostgreSQL beside it. The `db` service becomes healthy before the app starts.

Show the application logs and stop the stack:

```bash
docker compose logs -f app
docker compose down
```

The audit data lives in the `pgdata` volume and survives `docker compose down`. `docker compose down -v` deletes it.

### Live server

Set `ASPNETCORE_ENVIRONMENT=Production`, a real `POSTGRES_PASSWORD`, and `APP_PORT` in `.env`. The live host composes the base, production, and LAN override files:

```bash
cp .env.production.example .env
docker compose -f compose.yaml -f compose.prod.yaml -f compose.lan.yaml up -d --build
```

`compose.prod.yaml` removes the published PostgreSQL port and keeps the app in Production mode. `compose.lan.yaml` binds `${APP_PORT}` on all interfaces; the live host sets `APP_PORT=8090`, so the dashboard is reachable on the LAN at `http://<lan-ip>:8090`. An existing Cloudflare Tunnel forwards one hostname to `http://localhost:8090` and terminates TLS, so no port is forwarded from the internet and no Caddy is required. `.env` stays untracked.

From the machine that holds `.deploy.env`, `./deploy.sh` resets the host checkout to `origin/main`, rebuilds the same three compose files, and health-checks `/api/order-book`. See [docs/deployment.md](docs/deployment.md) for the operational commands and backups.

## Local development

Terminal 1 — PostgreSQL and the backend:

```bash
cp .env.example .env
docker compose up -d db
dotnet run --project src/BsgOrderBook.Web --urls http://localhost:5000
```

Terminal 2 — the Vite dev server:

```bash
cd src/BsgOrderBook.Web/ClientApp
npm install
npm run dev
```

Vite serves <http://localhost:5173> and proxies `/api` and `/hubs` to the backend on port 5000. The explicit `--urls` keeps the backend on the port the proxy targets; the launch profile alone uses 5133.

Or run `./dev.sh` from the repository root; it starts PostgreSQL, Vite, and `dotnet watch` together.

For a production-style local run, build the client once and let ASP.NET Core serve `wwwroot`:

```bash
cd src/BsgOrderBook.Web/ClientApp
npm run build
cd ../../..
dotnet run --project src/BsgOrderBook.Web
```

## How it works

```text
BitstampWebSocketService -> Parser -> Audit insert -> Cache -> SignalR -> React
```

- `BitstampWebSocketService` — maintains the WebSocket subscription, reconnects, and publishes at the configured cadence (one snapshot per second by default).
- `BitstampOrderBookParser` — parses prices and amounts as `decimal` with invariant culture and sorts bids descending and asks ascending.
- `OrderBookIngestionService` — parses, audits, swaps the cache, and publishes, in that order.
- `SnapshotAuditStore` — append-only PostgreSQL inserts through EF Core 10.
- `QuoteCalculator` — pure ask-side walk with `decimal` math.
- Minimal API endpoints and `OrderBookHub` — read the cache and broadcast the same snapshot contract.
- React components and hooks — depth chart, quote panel, audit table, and feed status driven by one live snapshot.

> A snapshot is inserted into PostgreSQL before it enters the cache or reaches SignalR. If the insert fails, the snapshot is not broadcast. That is the audit guarantee.

## Quote example

Buying 10 BTC against these ask levels:

| Ask | Available | Take for 10 BTC | Cost |
|---|---:|---:|---:|
| €3,000 | 7 BTC | 7 BTC | €21,000 |
| €3,300 | 4 BTC | 3 BTC | €9,900 |
| €3,500 | 9 BTC | 0 BTC | €0 |
| **Total** | | **10 BTC** | **€30,900** |

Average €3,090/BTC, worst level €3,300. If the book cannot fill the requested amount, the quote returns the available part and sets `isFullyFilled` to `false`; the client shows a warning instead of inventing liquidity.

## API

All market-data routes are read-only; the settings route changes the global publish cadence. The local Docker stack uses `http://localhost:8080`; the live host uses `http://localhost:8090`. During local development the backend listens on `http://localhost:5000`.

| Method | Route | Purpose |
|---|---|---|
| GET | `/api/order-book` | Latest audited snapshot |
| GET | `/api/quote?amount=10` | Buy quote for a BTC amount |
| GET | `/api/audit/snapshots?limit=20` | Recent audit summaries |
| GET | `/api/settings` | Current publish interval |
| PUT | `/api/settings` | Set publish interval to 1, 3, or 10 seconds |

`GET /api/order-book` returns `503` until the first audited snapshot exists. `GET /api/quote` returns `400` for a missing, non-positive, or oversized amount and `503` when no book is available. The audit list is newest first and clamps `limit` to 1–100. The settings endpoint only accepts 1, 3, or 10 seconds and applies globally without a restart.

The responses below are abridged: the order book has many levels, the quote returns one fill per consumed level, and decimals are rounded for readability.

```bash
curl -sS http://localhost:8080/api/order-book
```

```json
{
  "acquiredAtUtc": "2026-11-26T22:50:48.5323104+00:00",
  "exchangeTimestamp": 1795733447,
  "bestBid": 55202.75,
  "bestAsk": 55203.13,
  "spread": 0.38,
  "bids": [{ "price": 55202.75, "amount": 0.09455115 }],
  "asks": [{ "price": 55203.13, "amount": 0.028 }]
}
```

```bash
curl -sS 'http://localhost:8080/api/quote?amount=10'
```

```json
{
  "requestedBtc": 10,
  "filledBtc": 10,
  "totalEur": 552495.69,
  "averagePriceEur": 55249.57,
  "worstPriceEur": 55313.31,
  "isFullyFilled": true,
  "snapshotAcquiredAtUtc": "2026-11-26T22:49:30.5361634+00:00",
  "fills": [{ "priceEur": 55212.00, "btc": 0.012, "eur": 662.54 }]
}
```

```bash
curl -sS 'http://localhost:8080/api/audit/snapshots?limit=20'
```

```json
[
  {
    "id": 307,
    "acquiredAtUtc": "2026-11-26T22:49:30.536163+00:00",
    "exchangeTimestamp": 1795733369,
    "bidCount": 1496,
    "askCount": 2340,
    "bestBid": 55210.74,
    "bestAsk": 55212.00
  }
]
```

SignalR clients connect to `/hubs/order-book` and receive `OrderBookUpdated` with the same payload as `GET /api/order-book`. They refetch after a reconnect to cover messages missed while disconnected.

## Audit log

PostgreSQL 19 stores every displayed snapshot in the append-only `OrderBookSnapshots` table:

| Column | Purpose |
|---|---|
| `Id` | Identity primary key |
| `AcquiredAtUtc` | When the backend received the exchange response |
| `ExchangeTimestamp` | Bitstamp's own Unix timestamp |
| `PayloadJson` | Exact raw exchange payload |
| `BidCount`, `AskCount` | Level counts for a quick sanity check |
| `BestBid`, `BestAsk` | Best prices for the audit table |

The application only inserts. There are no update or delete endpoints, and the insert happens before the cache swap and broadcast. If PostgreSQL is unavailable, the snapshot is logged and skipped; the previous snapshot stays live.

Inspect the newest rows:

```bash
docker compose exec db psql -U bsg -d bsg \
  -c 'select "Id", "AcquiredAtUtc", "BidCount", "AskCount" from "OrderBookSnapshots" order by "Id" desc limit 5;'
```

Back up the audit log:

```bash
docker compose exec db pg_dump -U bsg bsg > audit.sql
```

At a three-second interval the table grows by roughly 28,800 rows per day. The raw payload is kept for auditability, so retention and partitioning are deliberately out of scope for this project.

## Configuration

| Key | Default | Meaning |
|---|---|---|
| `Bitstamp:WebSocketUrl` | `wss://ws.bitstamp.net` | Exchange WebSocket endpoint |
| `Bitstamp:Pair` | `btceur` | Market pair |
| `Bitstamp:PublishIntervalSeconds` | `1` | Initial snapshot publish/audit interval; changeable in the UI at runtime |
| `ConnectionStrings:Audit` | local PostgreSQL connection | Audit database |
| `POSTGRES_DB` | `bsg` | Compose database name |
| `POSTGRES_USER` | `bsg` | Compose database user |
| `POSTGRES_PASSWORD` | `bsg_dev_password` in `.env.example` | Compose database password |
| `APP_PORT` | `8090` | Host port published by the production and LAN compose files |
| `ASPNETCORE_ENVIRONMENT` | `Development` | Hosting environment |

The values live in `appsettings.json` and `.env.example`. Standard .NET configuration overrides work without code changes, for example:

```bash
Bitstamp__PublishIntervalSeconds=1 dotnet run --project src/BsgOrderBook.Web --urls http://localhost:5000
```

Compose passes `Bitstamp__PublishIntervalSeconds` explicitly and builds the audit connection string from the `POSTGRES_*` values.

## Tests

Backend:

```bash
dotnet build BsgOrderBook.slnx
dotnet test BsgOrderBook.slnx
dotnet format BsgOrderBook.slnx --verify-no-changes
```

Frontend:

```bash
cd src/BsgOrderBook.Web/ClientApp
npm run build
npm test
npm run lint
npm run format:check
```

Coverage includes the Bitstamp parser (sorting, decimal parsing, malformed levels), the quote walk (single level, Figure 2 spanning case, exact and partial fills, invalid amounts), the audit store, the snapshot cache, ingestion failure handling, rate limiting and security headers, the cumulative depth series, EUR/BTC formatting, BTC input parsing, and the 15-second stale-feed threshold.

## Design decisions

- **PostgreSQL instead of SQLite or SQL Server.** Production-like durability, no licensing cost, and a small Docker image. EF Core keeps the store provider-agnostic; moving to SQL Server means a provider package, `UseSqlServer`, a connection string, and a new migration set.
- **Audit before cache and broadcast.** A displayed snapshot is guaranteed to be recorded. A database outage pauses live updates rather than producing an unaudited view.
- **WebSocket stream instead of REST polling.** Bitstamp pushes full order book snapshots over `wss://ws.bitstamp.net`. The feed is coalesced to one displayed/audited snapshot per second so the browser and PostgreSQL stay manageable.
- **SignalR instead of custom websockets.** It is part of ASP.NET Core and gives the client automatic reconnect handling.
- **Minimal APIs instead of controllers.** The small API surface does not need MVC conventions. Business logic lives in services.
- **`decimal` everywhere for money and BTC.** No `double` or `float` in the domain or the quote calculator.
- **Tailwind CSS 4 and no hand-written CSS.** Utilities stay next to the markup; the only stylesheet contains `@import 'tailwindcss';`.
- **One page, no router or state library.** `useState` and small hooks cover the dashboard. There are no deep links or separate pages.
- **ESLint and Prettier with zero warnings**, kebab-case frontend files, and small components. `dotnet format` enforces the C# style.
- **Docker Compose for a reproducible run.** The same image shape is used locally and on the live host.
- **Public, read-only market data.** The app is unauthenticated because the data is public; fixed-window rate limits and security headers cap abuse and common browser attacks. The settings route only changes the in-memory publish cadence.

## Limitations

- No order placement, fees, accounts, or multi-pair support.
- The audit log has no retention policy or partitioning.
- One application container applies EF Core migrations at startup; multiple replicas would need a separate migration job.
- The client is a single page with live data only; there is no historical depth playback.
- `wwwroot` is generated by the Vite build and is not committed. Run `npm run build`, or use the Docker image, before serving the app without the dev server.

## Documentation

- [Architecture](docs/architecture.md)
- [API](docs/api.md)
- [Design decisions](docs/decisions.md)
- [Security](docs/security.md)
- [Deployment](docs/deployment.md)
- [Code style](docs/code-style.md)
