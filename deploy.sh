#!/usr/bin/env bash
set -euo pipefail

if [ -f .deploy.env ]; then
    set -a
    . ./.deploy.env
    set +a
fi

: "${DEPLOY_HOST:?set DEPLOY_HOST, for example user@host}"
: "${DEPLOY_PATH:?set DEPLOY_PATH, for example /home/user/bsg-order-book}"

port="${DEPLOY_PORT:-8090}"

echo "Deploying to ${DEPLOY_HOST}:${DEPLOY_PATH}"

ssh "$DEPLOY_HOST" "cd '${DEPLOY_PATH}' && git fetch -q origin main && git reset -q --hard origin/main && git log -1 --format='%h %s' && docker compose -f compose.yaml -f compose.prod.yaml -f compose.lan.yaml up -d --build"

status="000"

for _ in $(seq 1 30); do
    status=$(ssh "$DEPLOY_HOST" "curl -fsS -o /dev/null -w '%{http_code}' http://localhost:${port}/api/order-book" 2>/dev/null || true)

    if [ "$status" = "200" ]; then
        break
    fi

    sleep 2
done

echo "Health check: ${status}"
