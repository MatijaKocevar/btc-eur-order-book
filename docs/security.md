# Security

## Threat model

The application is public and unauthenticated. Market data and the audit log are read-only; the only mutation is the in-memory publish cadence.

It exposes:

- the BTC/EUR order book,
- a quote calculator,
- recent audit summaries,
- a SignalR update stream.

It does not expose:

- user accounts or personal data,
- order placement or writes to market data or the audit log,
- the raw audit payloads,
- the database port in production (local development publishes 5432).

The realistic risks are request spam, scraping, and denial of service, not data theft.

## Controls

| Control | Purpose |
|---|---|
| Cloudflare Tunnel | No inbound ports on the host; Cloudflare terminates TLS and absorbs edge traffic |
| Rate limiting | Caps request volume per client for the API, quote, audit, and hub |
| Security headers | HSTS, CSP, frame denial, MIME sniffing protection, referrer policy |
| Production mode | No stack traces or developer exception page |
| Private database | Postgres has no published host port in production |
| Non-root container | Limits the impact of a process compromise |
| No CORS | The client is same-origin; cross-origin browser calls are not enabled |

## Rate limits

| Endpoint | Limit |
|---|---:|
| `/api/order-book` | 120/minute per client |
| `/api/quote` | 120/minute per client |
| `/api/audit/snapshots` | 30/minute per client |
| `/hubs/order-book` | 30 connection requests/minute per client |

Cloudflare can add a stricter edge rule for `/api/quote` and `/hubs/*` without changing the app.

## Why no authentication

The content is public market data. There are no users or secrets, and the only mutation is the publish interval. Auth would only restrict who can view the page; it would not fix application vulnerabilities. If the demo must be private, put Cloudflare Access in front of the hostname.

## Operational rules

- Bind the app to `127.0.0.1` unless LAN access is intentional. The live host binds `${APP_PORT}` (8090) on the LAN behind Cloudflare Tunnel; do not forward that port from the router.
- Keep Postgres on the internal Docker network; only local development publishes 5432.
- Do not commit `.env`, `.deploy.env`, or database dumps.
- Patch the base images and rebuild.
- Use SSH keys; disable password authentication on the host.
