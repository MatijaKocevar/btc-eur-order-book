# Design Decisions

Short records of the choices that shape the project.

## ADR 001 — PostgreSQL instead of SQLite or SQL Server

**Decision:** PostgreSQL 19 via EF Core 10 and Npgsql.

**Why:** The application is deployed with Docker and needs a durable audit log that behaves like a production database. PostgreSQL has no licensing cost and a small image. SQL Server would match a Microsoft shop, but its image is much larger and the Developer edition is not licensed for production. SQLite is convenient for a demo but too limited for a live server.

**Consequence:** The store is provider-agnostic. Moving to SQL Server later means changing the provider package, the `UseNpgsql` call, the connection string, and generating a new migration set. The entity and store interfaces do not change.

## ADR 002 — Stream Bitstamp over WebSocket

**Decision:** Subscribe to Bitstamp's `order_book_btceur` WebSocket channel and publish/audit at a configurable cadence, one snapshot per second by default.

**Why:** The brief asks for real-time updates. Bitstamp pushes full order book snapshots over `wss://ws.bitstamp.net`, so the backend can react immediately instead of polling. Publishing every WebSocket message would write several audit rows per second and overwhelm the database for little visual benefit, so the newest snapshot is coalesced to a configurable display/audit cadence, one second by default.

**Consequence:** The market feed is real-time; the browser and audit log update at the selected cadence (1, 3, or 10 seconds). It can be changed from the UI without a restart. Reconnect and resubscribe logic lives in `BitstampWebSocketService`.

## ADR 003 — Audit before cache and broadcast

**Decision:** Insert the snapshot into PostgreSQL before it enters the cache or reaches SignalR.

**Why:** The audit requirement is only meaningful if a displayed snapshot is guaranteed to be recorded. If the insert fails, the snapshot is skipped and the previous one remains live.

**Consequence:** A database outage pauses live updates. The service logs the failure and retries on the next publish tick. The invariant is: if a browser received it, it is in the audit table.

## ADR 004 — SignalR instead of a custom websocket protocol

**Decision:** Push updates through an ASP.NET Core SignalR hub.

**Why:** SignalR is part of ASP.NET Core, handles the transport negotiation, and provides automatic reconnect support on the client. The server already owns the publisher path.

**Consequence:** SignalR does not queue messages for disconnected clients. The React client refetches the current book after a reconnect.

## ADR 005 — A single-page React client without a router

**Decision:** React 19 + TypeScript 7 + Vite 8, one page, no React Router.

**Why:** The dashboard has three sections: depth chart, quote panel, and audit table. There are no separate pages, deep links, or shareable quote URLs. A router would add a dependency and route configuration without a user-visible benefit.

**Consequence:** Adding a dedicated audit page later requires introducing a router.

## ADR 006 — Tailwind CSS instead of hand-written CSS

**Decision:** Tailwind CSS 4 through `@tailwindcss/vite`. The only CSS file contains `@import 'tailwindcss';`.

**Why:** Utility classes keep the styling next to the components, avoid a second naming system, and make responsive states explicit. The project does not need a design system or a component library.

**Consequence:** Class strings can get long. Repeated combinations are extracted into small components, not custom CSS files.

## ADR 007 — Docker from the first feature commit

**Decision:** Run the app and PostgreSQL in Docker Compose from the start.

**Why:** The live demo must run on a server, not only on a laptop. Keeping the deployment path in the repository from day one prevents a late packaging rewrite. The same image is used locally and on the server.

**Consequence:** Node and the .NET SDK are only needed for local development and image builds. The runtime image contains only the published app.

## ADR 008 — .NET 10 LTS

**Decision:** Target .NET 10, the current LTS.

**Why:** .NET 10 is supported through November 2028 and is the conservative production choice. .NET 11 is newer but STS. The application uses standard ASP.NET Core APIs, minimal APIs, hosted services, EF Core, and SignalR; nothing requires an STS-only feature.

**Consequence:** The SDK is pinned with `global.json`; the Docker images use the .NET 10 tags.

## ADR 009 — Minimal APIs instead of MVC controllers

**Decision:** Use ASP.NET Core Minimal APIs with one endpoint mapping class per feature.

**Why:** The API surface is small: four route groups, and only the settings route mutates in-memory state. Controllers would add controller classes, action result types, and MVC conventions without adding capability. Minimal APIs keep the route, validation, and response mapping in one short file and bind DI services and query parameters directly.

**Consequence:** Endpoint handlers contain validation and response mapping only. Business logic lives in services. If the API grows into a large surface with filters, API conventions, or `[Authorize]` policies, controllers become a reasonable alternative without changing the services.

## ADR 010 — Public app without authentication

**Decision:** Do not add login. Protect the public surface with rate limiting, security headers, and Cloudflare.

**Why:** The content is public market data. There are no accounts, personal data, or orders. The only mutation is the global publish interval, which holds no user data and is rate-limited. Authentication would restrict viewers but would not fix application vulnerabilities.

**Consequence:** The API and hub are public. Rate limits cap abuse; the database remains private. If the demo must be private, put Cloudflare Access in front of the hostname.

## ADR 011 — Cloudflare Tunnel instead of open inbound ports

**Decision:** Deploy through the existing Cloudflare Tunnel. Keep the database on the internal Compose network and publish only the app port (8090 on the live LAN).

**Why:** Cloudflared makes outbound connections, so the host needs no inbound internet ports. Cloudflare terminates TLS and absorbs edge traffic. This keeps the origin hidden and reduces the attack surface.

**Consequence:** Cloudflare is on the critical path. The tunnel hostname must be configured in the dashboard. The LAN port is not forwarded from the router; it exists for local devices only. Local development still uses Compose directly.

## ADR 012 — Runtime-selectable publish cadence

**Decision:** Expose a global `GET/PUT /api/settings` with allowed intervals of `1`, `3`, and `10` seconds. The value lives in `OrderBookPublishSettings`, a singleton initialized from `Bitstamp:PublishIntervalSeconds`.

**Why:** The demo should trade database growth against update smoothness without a redeploy. The feed is global, so one interval is enough; a per-client cadence would multiply audit rows and SignalR traffic for the same market data.

**Consequence:** The value resets to configuration on restart and is not shared across replicas. The audit guarantee is unaffected: every published snapshot is still inserted before it is cached or broadcast.
