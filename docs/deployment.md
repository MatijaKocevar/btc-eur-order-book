# Deployment

## Docker Compose

Local development:

```bash
cp .env.example .env
docker compose up -d db
dotnet run --project src/BsgOrderBook.Web --urls http://localhost:5000
```

The explicit `--urls` matches the Vite proxy target; the default launch profile binds 5133.

Full stack:

```bash
docker compose up -d --build
```

The app is served on `http://localhost:8080`; Postgres runs beside it with the `pgdata` volume.

## Production

```bash
cp .env.production.example .env
docker compose -f compose.yaml -f compose.prod.yaml up -d --build
```

Set `APP_PORT` (default `8081`), `POSTGRES_DB`, `POSTGRES_USER` and a real `POSTGRES_PASSWORD` in `.env` first. The production override:

- binds the app to `127.0.0.1:${APP_PORT}` only,
- removes the published Postgres port,
- sets `ASPNETCORE_ENVIRONMENT=Production`.

## Cloudflare Tunnel

TLS is terminated by Cloudflare. The app does not need inbound ports.

Add one hostname to the existing tunnel:

```
orderbook.<domain> → http://localhost:8081
```

Then verify:

```bash
curl -sSI https://orderbook.<domain>/
curl -sS https://orderbook.<domain>/api/order-book | head -c 200
```

Do not open 80/443 in the host firewall for this app. Keep the app port on localhost.

## Operations

```bash
docker compose -f compose.yaml -f compose.prod.yaml ps
docker compose -f compose.yaml -f compose.prod.yaml logs -f app
docker compose exec db pg_dump -U bsg bsg > audit.sql
```

The `pgdata` volume survives `docker compose down`. `docker compose down -v` deletes the audit log.

## Rollback

```bash
git switch main
git pull
docker compose -f compose.yaml -f compose.prod.yaml up -d --build
```

The image is rebuilt from the checked-out commit. Database migrations are applied on startup.
