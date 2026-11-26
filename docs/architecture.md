# Architecture

## One diagram

```
┌─────────────────────────────────────────────────────────────────────┐
│ Browser                                                             │
│  React + TypeScript app (Vite build)                                │
│  app.tsx ── layout and wiring                                       │
│  components/DepthChart, QuotePanel, AuditTable, StatusPill          │
│  components/FeedStatus, QuoteSummary                                │
│  hooks/useOrderBookFeed, useQuote, useAuditLog, useNow              │
│  api/ typed fetch wrappers                                          │
└───────────────┬───────────────────────────────┬─────────────────────┘
                │ HTTP                          │ WebSocket (SignalR)
                ▼                               ▼
┌─────────────────────────────────────────────────────────────────────┐
│ ASP.NET Core 10 (single process)                                    │
│                                                                     │
│  Minimal API endpoints          OrderBookHub                        │
│  /api/order-book                /hubs/order-book                    │
│  /api/quote                     broadcasts "OrderBookUpdated"       │
│  /api/audit/snapshots                                               │
│         │                               ▲                           │
│         ▼                               │                           │
│  OrderBookCache (singleton)             │                           │
│         ▲                               │                           │
│         │                               │                           │
│  OrderBookIngestionService              │                           │
│   1. parse raw payload                                              │
│   2. INSERT snapshot + raw JSON into PostgreSQL   ◄── audit invariant  │
│   3. swap cache                                                     │
│   4. publish via IOrderBookUpdatePublisher                          │
│         ▲                               │                           │
│         │                               │                           │
│  BitstampWebSocketService (stream + reconnect + 1s publish)         │
│         │                               │                           │
│         └── wss://ws.bitstamp.net       │                           │
│                                         │                           │
│  SignalROrderBookPublisher ─────────────┘                           │
│                                                                     │
│  BitstampOrderBookParser        SnapshotAuditStore ──► postgres     │
│  QuoteCalculator (pure)                                             │
└─────────────────────────────────────────────────────────────────────┘
```

## Why these choices

**One deployable backend.** The assignment is a small demo. Splitting into API/domain/infrastructure projects would add ceremony without improving the review. Folders inside one project keep the dependency direction obvious.

**React 19 + TypeScript 7 + Vite 8.** The UI has three real components (chart, quote, audit) and benefits from typed API contracts and a fast dev server. Vite builds into `wwwroot`, so production is still a single `dotnet run`. `wwwroot` is generated and gitignored; the reviewer runs `npm install && npm run build` once.

**No router.** The app is one page. React Router would add a dependency and route configuration without a user-visible benefit. The audit log is a section on the same page.

**No state library.** `useState` and two small hooks are enough. Redux/Zustand would be noise.

**WebSocket stream instead of REST polling.** Bitstamp pushes full `order_book_btceur` snapshots over `wss://ws.bitstamp.net`. The client reconnects with a short backoff and resubscribes. The feed is coalesced to one displayed/audited snapshot per second by default, keeping PostgreSQL and SignalR traffic manageable while the market data itself is real-time. The cadence is selectable at runtime (1, 3, or 10 seconds).

**SignalR instead of custom websockets.** It is part of ASP.NET Core, handles reconnects on the client, and gives us a clean `IHubContext` push from a background service.

**PostgreSQL instead of SQLite or SQL Server.** PostgreSQL is production-like, has no licensing cost, and runs in a small Docker image. SQL Server would match a Microsoft shop, but its image is much larger and the Developer edition is not licensed for production. EF Core keeps the store provider-agnostic, so switching later is a contained change.

**Raw JSON in the audit row.** The audit requirement is about what was actually acquired. Keeping the exact exchange payload avoids arguments about whether our parser lost information. Parsed counts/best prices are denormalized alongside it for a cheap UI listing.

**Audit before broadcast.** A snapshot is persisted *before* it enters the cache or reaches a client. If the insert fails, the snapshot is logged and skipped; the previous snapshot remains live. This makes the invariant easy to state: *if a client saw it, it is in the audit table*.

## Data flow

1. `BitstampWebSocketService` subscribes to `order_book_btceur`, receives full snapshots, and keeps the newest one. It reconnects and resubscribes on failure.
2. The WebSocket envelope is parsed into a `BitstampOrderBookResponse`.
3. Once per `PublishIntervalSeconds`, the newest pending snapshot is parsed with `BitstampOrderBookParser`: prices/amounts as `decimal` with invariant culture, bids descending, asks ascending, and `AcquiredAtUtc` attached.
4. `SnapshotAuditStore` appends one row containing the acquisition time, exchange timestamp, raw JSON, counts, and best prices.
5. Only after the insert succeeds does `OrderBookCache` swap in the new immutable snapshot.
6. `SignalROrderBookPublisher` broadcasts `OrderBookUpdated` with the API response contract.
7. The browser updates the chart and, if the user entered an amount, requests a fresh quote.
8. On connect, the browser also calls `GET /api/order-book` so it has data even if it missed a broadcast.

## Domain model

```csharp
sealed record OrderBookLevel(decimal Price, decimal Amount);

sealed record OrderBookSnapshot(
    DateTimeOffset AcquiredAtUtc,
    long ExchangeTimestamp,
    IReadOnlyList<OrderBookLevel> Bids,
    IReadOnlyList<OrderBookLevel> Asks);
```

Invariants:

- `Bids` are sorted by price descending; `Asks` ascending. The parser enforces this, the rest of the code relies on it.
- `Price > 0`, `Amount > 0`.
- The snapshot is immutable after construction.
- `AcquiredAtUtc` is the local UTC time immediately after the HTTP response is received. `ExchangeTimestamp` is Bitstamp's Unix-seconds timestamp, kept separately for audit.

## Quote calculation

Input: latest `OrderBookSnapshot` and a requested BTC amount.

```
remaining = requested
totalEur  = 0
fills     = []

for each ask in snapshot.Asks (ascending price):
    if remaining == 0: break
    take = min(remaining, ask.Amount)
    totalEur += take * ask.Price
    fills.Add(price: ask.Price, btc: take, eur: take * ask.Price)
    remaining -= take

filledBtc  = requested - remaining
averageEur = filledBtc > 0 ? totalEur / filledBtc : 0
worstPrice = fills.Count > 0 ? fills[^1].Price : null
fullyFilled = remaining == 0
```

Rules:

- Never use `double` for money or BTC amounts.
- Do not round inside the calculator. Round only when formatting the response/UI.
- If the book cannot fill the request, return the partial quote plus `isFullyFilled: false`. The UI must show a warning.
- Empty book or non-positive amount is invalid input, not a €0 quote.

Worked example from Figure 2:

| Ask price | Available | Take for 10 BTC | Cost |
|---|---:|---:|---:|
| €3,000 | 7 BTC | 7 BTC | €21,000 |
| €3,300 | 4 BTC | 3 BTC | €9,900 |
| €3,500 | 9 BTC | 0 BTC | €0 |
| **Total** | | **10 BTC** | **€30,900** |

Average: €3,090/BTC. Worst price: €3,300.

## HTTP API

The HTTP surface uses ASP.NET Core **Minimal APIs**, not MVC controllers. Each feature owns an endpoint mapping class (`OrderBookEndpoints`, `QuoteEndpoints`, `AuditEndpoints`) and `Program.cs` calls its `Map...` extension. Handlers bind query parameters and DI services, validate, call a service, and return `IResult` (`Results.Ok`, `Results.Problem`, `Results.ValidationProblem`). Business logic stays in services.

| Method | Route | Response |
|---|---|---|
| GET | `/api/order-book` | Latest snapshot with `bestBid`, `bestAsk`, `spread`; `503` until the first audited snapshot exists |
| GET | `/api/quote?amount=10` | Quote breakdown; `400` for invalid amount, `503` if no book |
| GET | `/api/audit/snapshots?limit=20` | Recent snapshot summaries, newest first |
| GET/PUT | `/api/settings` | Read or change the global 1/3/10-second publish cadence |

`GET /api/order-book` response shape:

```json
{
  "acquiredAtUtc": "2026-11-26T20:15:03.123Z",
  "exchangeTimestamp": 1795725835,
  "bestBid": 55381.94,
  "bestAsk": 55382.12,
  "spread": 0.18,
  "bids": [{ "price": 55381.94, "amount": 0.08230790 }],
  "asks": [{ "price": 55382.12, "amount": 0.01400000 }]
}
```

`GET /api/quote` response shape:

```json
{
  "requestedBtc": 10,
  "filledBtc": 10,
  "totalEur": 30900,
  "averagePriceEur": 3090,
  "worstPriceEur": 3300,
  "isFullyFilled": true,
  "snapshotAcquiredAtUtc": "2026-11-26T20:15:03.123Z",
  "fills": [{ "priceEur": 3000, "btc": 7, "eur": 21000 }]
}
```

## Audit log

Table `OrderBookSnapshots`:

| Column | Type | Purpose |
|---|---|---|
| `Id` | BIGINT identity PK | Append-only identity |
| `AcquiredAtUtc` | TIMESTAMPTZ | When the backend received the response |
| `ExchangeTimestamp` | BIGINT | Bitstamp's own timestamp |
| `PayloadJson` | TEXT | Exact raw response |
| `BidCount` / `AskCount` | INTEGER | Quick sanity check |
| `BestBid` / `BestAsk` | NUMERIC | Quick audit UI display |

Guarantees:

- One row per acquired snapshot that was eligible to be displayed.
- No update/delete endpoints. The app only inserts.
- The audit write happens before cache swap and broadcast.
- If the write fails, the snapshot is not broadcast. The service logs the failure and waits for the next publish tick.

Persistence is provider-agnostic: the app uses `AuditDbContext` and `ISnapshotAuditStore`, no raw SQL. Switching to SQL Server later is the provider package, a `UseSqlServer` call, a connection string, and a new migration set. Do not maintain two providers at runtime.

Operational note: at one published snapshot per second this table grows by roughly 86,400 rows/day. For the demo that is fine; a production system would add retention/partitioning and store compressed payloads.

## Configuration

`appsettings.json`:

```json
{
  "Bitstamp": {
    "WebSocketUrl": "wss://ws.bitstamp.net",
    "Pair": "btceur",
    "PublishIntervalSeconds": 1
  },
  "ConnectionStrings": {
    "Audit": "Host=localhost;Port=5432;Database=bsg;Username=bsg;Password=bsg_dev_password"
  }
}
```

Environment variable overrides work out of the box (`Bitstamp__PublishIntervalSeconds=1`).

## Deployment

`docker compose up -d --build` starts two services:

- `app` — the multi-stage image containing the Vite build and the .NET publish output.
- `db` — `postgres:19-alpine` with a named `pgdata` volume mounted at `/var/lib/postgresql`.

The app applies EF Core migrations on startup. It is a single-container deployment; multiple replicas should run migrations as a separate job. Cloudflare Tunnel terminates TLS and forwards one hostname to the app on localhost; no inbound web ports are opened.

## Failure behaviour

| Failure | Behaviour |
|---|---|
| WebSocket disconnect / timeout | Log warning, keep last snapshot, reconnect and resubscribe |
| Malformed message | Log warning with message prefix, keep last snapshot, wait for next message |
| PostgreSQL insert fails | Log error, do **not** cache or broadcast that snapshot |
| No snapshot yet | API returns `503`; UI shows "waiting for market data" |
| SignalR drops | Client reconnects automatically; refetches `/api/order-book` after reconnect |
| Snapshot older than 15s | UI marks the feed as stale |

The receive and publish loops catch per-message exceptions. A bad message or disconnect must never terminate the hosted service.

## Frontend architecture

Vite project at `src/BsgOrderBook.Web/ClientApp`, built into `../wwwroot` with `emptyOutDir: true`.

Development runs two processes:

- `dotnet run --project src/BsgOrderBook.Web --urls http://localhost:5000` on `http://localhost:5000`
- `npm run dev` on `http://localhost:5173`, with Vite proxying `/api` and `/hubs` (WebSocket enabled) to the backend on port 5000

The explicit `--urls` matters: the launch profile alone binds 5133, while the Vite proxy targets 5000.

Production runs one:

- `npm run build`
- `dotnet run --project src/BsgOrderBook.Web`, which serves `wwwroot`

Components and responsibilities:

| File | Responsibility |
|---|---|
| `app.tsx` | Page layout, owns the latest snapshot, wires hooks to components |
| `hooks/use-order-book-feed.ts` | Initial fetch, SignalR connection, reconnect, status, last update time |
| `hooks/use-quote.ts` | Debounced quote request, abort of stale requests, loading/error state |
| `hooks/use-audit-log.ts` | Fetch and refresh recent snapshot summaries |
| `hooks/use-now.ts` | Ticking clock for update age and stale detection |
| `components/depth-chart.tsx` | Chart.js depth chart from the current snapshot |
| `components/quote-panel.tsx` | BTC input, presets, quote states |
| `components/quote-summary.tsx` | Total, average, worst price, and partial-fill warning |
| `components/audit-table.tsx` | Recent snapshot table |
| `components/status-pill.tsx` | Live / reconnecting / stale / offline indicator |
| `components/feed-status.tsx` | Stale clock and feed warning |
| `lib/depth-series.ts` | Pure cumulative bid/ask series builder, unit tested |
| `lib/format.ts` | EUR/BTC/time formatting, unit tested |
| `lib/time.ts` | Fifteen-second stale threshold, unit tested |
| `lib/parse-btc-amount.ts` | BTC input parsing and validation, unit tested |
| `lib/*-types.ts` | TypeScript types mirroring the API contracts |
| `api/` | Typed `fetch` wrappers, no state |

Styling is **Tailwind CSS 4** via `@tailwindcss/vite`. Utility classes live in TSX. The only CSS file is `index.css` with `@import "tailwindcss";`. Source files are kebab-case; exported components stay PascalCase. ESLint and Prettier run with zero warnings.

No React Router, no Redux/Zustand, no custom CSS, no component library.

## Build and run

```bash
cd src/BsgOrderBook.Web/ClientApp
npm install
npm run build

cd ../../..
dotnet run --project src/BsgOrderBook.Web
```

`wwwroot/` is gitignored because it is generated. `node_modules/` is gitignored as well.

## Testing strategy

| Area | Tests |
|---|---|
| Parser | Valid payload, sorting, decimal parsing, malformed level, missing timestamp |
| Quote calculator | Single level, spanning levels (Figure 2), exact fill, partial fill, empty book, invalid amount |
| Audit store | Insert then read back, ordering, summary fields |
| Cache | Empty initially, latest snapshot wins, concurrent reads are safe |
| Ingestion | Parse, audit, cache, and publish ordering; audit failure skips publish |
| Security | Rate-limit rejection and response security headers through `WebApplicationFactory` |
| Depth series | Cumulative bid/ask points, level limit, empty book |
| Formatting | EUR rounding, BTC precision, stale-time threshold, BTC input parsing |

The frontend also gets a manual smoke test: chart renders, updates, quote follows the input, audit table refreshes.

## Deliberate omissions

- No order placement, authentication, or user state.
- No fee model.
- No historical depth playback.
- No React Router; the app is a single page.
- No Kubernetes or CI pipelines. Docker Compose is the deployment path.
- No runtime database-provider switch. One provider is configured per environment.
- No custom CSS beyond the Tailwind import; no component library.
