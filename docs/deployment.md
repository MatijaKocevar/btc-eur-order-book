# Deployment

## Local development

Terminal 1 — PostgreSQL and the backend:

```bash
cp .env.example .env
docker compose up -d db
dotnet run --project src/BsgOrderBook.Web --urls http://localhost:5000
```

The explicit `--urls` matches the Vite proxy target; the default launch profile binds 5133.

Terminal 2 — the Vite dev server:

```bash
cd src/BsgOrderBook.Web/ClientApp
npm install
npm run dev
```

Or run `./dev.sh` from the repository root; it starts the database, Vite, and `dotnet watch` together.

## Full stack locally

```bash
docker compose up -d --build
```

The app is served on `http://localhost:8080`; Postgres runs beside it with the `pgdata` volume and publishes 5432 for local tools.

## Live host

The live host runs the base, production, and LAN override files together:

```bash
cp .env.production.example .env
docker compose -f compose.yaml -f compose.prod.yaml -f compose.lan.yaml up -d --build
```

The files split the configuration:

- `compose.yaml` — the app and PostgreSQL, with the database port published for local development.
- `compose.prod.yaml` — removes the published PostgreSQL port and sets `ASPNETCORE_ENVIRONMENT=Production`.
- `compose.lan.yaml` — binds `${APP_PORT}` on all interfaces. The live host sets `APP_PORT=8090`, so the dashboard is available at `http://<lan-ip>:8090`.

Set `APP_PORT`, `POSTGRES_DB`, `POSTGRES_USER`, and a real `POSTGRES_PASSWORD` in the untracked `.env` first. The database is only reachable on the Compose network.

## Cloudflare Tunnel

TLS is terminated by Cloudflare. The app does not need inbound internet ports.

An existing `cloudflared` tunnel on the host forwards one hostname to the app:

```
orderbook.<domain> → http://localhost:8090
```

Verify:

```bash
curl -sSI https://orderbook.<domain>/
curl -sS https://orderbook.<domain>/api/order-book | head -c 200
```

Do not forward port 8090 from the router. The LAN binding exists for local devices only; Cloudflare is the only internet path.

## Deploy script

Create `.deploy.env` on the machine you deploy from (it is gitignored):

```bash
cp .deploy.env.example .deploy.env
```

```bash
DEPLOY_HOST=user@host
DEPLOY_PATH=/home/user/bsg-order-book
DEPLOY_PORT=8090
```

Then run:

```bash
./deploy.sh
```

The script:

1. SSHes to `DEPLOY_HOST` and enters `DEPLOY_PATH`.
2. Runs `git fetch origin main` and `git reset --hard origin/main`.
3. Rebuilds with `compose.yaml`, `compose.prod.yaml`, and `compose.lan.yaml`.
4. Polls `http://localhost:${DEPLOY_PORT}/api/order-book` for up to 60 seconds.

`git reset --hard` does not remove the untracked `.env`, so the host keeps its production credentials. Do not run `git clean -fd` in the deployment directory; it would delete `.env`.

## Operations

```bash
docker compose -f compose.yaml -f compose.prod.yaml -f compose.lan.yaml ps
docker compose -f compose.yaml -f compose.prod.yaml -f compose.lan.yaml logs -f app
docker compose -f compose.yaml -f compose.prod.yaml -f compose.lan.yaml exec db pg_dump -U bsg bsg > audit.sql
```

The `pgdata` volume survives `docker compose down`. `docker compose down -v` deletes the audit log.

## Rollback

Fix `main`, then run `./deploy.sh` again; the script resets the host to `origin/main` and rebuilds. The image is built from the checked-out commit, and EF Core migrations are applied on startup.

## Host notes

- The app container runs as the non-root `app` user.
- PostgreSQL has no published host port in the live stack.
- `.env` and `.deploy.env` are untracked.
