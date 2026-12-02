# API

Base URL: `http://localhost:8080` for the local Docker stack and `http://localhost:5000` with the local development command. The live host publishes `http://localhost:8090`; see [deployment](deployment.md).

## GET /api/order-book

Returns the latest audited BTC/EUR snapshot.

```json
{
  "acquiredAtUtc": "2026-11-26T20:15:03.123+00:00",
  "exchangeTimestamp": 1795725835,
  "bestBid": 55381.94,
  "bestAsk": 55382.12,
  "spread": 0.18,
  "bids": [{ "price": 55381.94, "amount": 0.0823079 }],
  "asks": [{ "price": 55382.12, "amount": 0.014 }]
}
```

Statuses:

- `200` — snapshot available.
- `503` — no audited snapshot yet.

Bids are sorted by price descending; asks ascending. Prices and amounts are decimal values.

## GET /api/quote?amount=10

Walks the ask side and returns the cost of buying the requested BTC amount.

```json
{
  "requestedBtc": 10,
  "filledBtc": 10,
  "totalEur": 30900,
  "averagePriceEur": 3090,
  "worstPriceEur": 3300,
  "isFullyFilled": true,
  "snapshotAcquiredAtUtc": "2026-11-26T20:15:03.123+00:00",
  "fills": [
    { "priceEur": 3000, "btc": 7, "eur": 21000 },
    { "priceEur": 3300, "btc": 3, "eur": 9900 }
  ]
}
```

Statuses:

- `200` — quote returned.
- `400` — amount missing, non-positive, or greater than 1,000,000 BTC.
- `503` — no audited snapshot yet.

If the book cannot fill the request, `isFullyFilled` is `false` and `filledBtc` is less than `requestedBtc`. The quote still contains the cost of the available amount.

## GET /api/audit/snapshots?limit=20

Returns recent audit summaries, newest first. `limit` is clamped to 1–100.

```json
[
  {
    "id": 42,
    "acquiredAtUtc": "2026-11-26T20:15:03.123+00:00",
    "exchangeTimestamp": 1795725835,
    "bidCount": 100,
    "askCount": 100,
    "bestBid": 55381.94,
    "bestAsk": 55382.12
  }
]
```

The raw exchange payload stays in PostgreSQL and is not returned by the list endpoint.

## GET /api/settings

Returns the current global publish interval.

```json
{ "publishIntervalSeconds": 1 }
```

## PUT /api/settings

Sets the global publish interval. Allowed values: `1`, `3`, `10`.

```json
{ "publishIntervalSeconds": 3 }
```

Returns `200` with the applied value, or `400` for an unsupported interval. Applies immediately without a restart.

## SignalR

Hub: `/hubs/order-book`

Server message: `OrderBookUpdated`

Payload: the same shape as `GET /api/order-book`.

The server broadcasts after the snapshot has been committed to PostgreSQL. Clients refetch `GET /api/order-book` after reconnecting to cover missed messages.
