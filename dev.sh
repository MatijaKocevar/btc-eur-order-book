#!/usr/bin/env bash
set -euo pipefail

cd "$(dirname "$0")"

docker compose up -d db

npm --prefix src/BsgOrderBook.Web/ClientApp run dev &
vite_pid=$!

cleanup() {
    kill "$vite_pid" 2>/dev/null || true
}
trap cleanup EXIT INT TERM

dotnet watch run --project src/BsgOrderBook.Web --urls http://localhost:5000
