# Live Coding Practice: Game Store API

You have 90 minutes. Treat this like an interview task: first understand the existing code, then fix a reported bug, then implement a small feature.

## Context

This repository contains a .NET 8 minimal API for a game store. The API exposes:

- `GET /api/games`
- `GET /api/games/{id}`
- `POST /api/orders/quote`

The domain is intentionally small, but the exercise mirrors common senior .NET work: REST APIs, clean service logic, domain rules, and regression checks.

## Your Tasks

### 1. Find and fix the bug

Customer support reports that `POST /api/orders/quote` sometimes gives Gold and Silver customers too much discount when the cart contains pre-order games.

Expected behavior:

- Loyalty discount applies to released games only.
- Pre-order games still appear in the quote and still contribute to subtotal.
- Pre-order games do not contribute to the discountable amount.
- The final total is `subtotal - discount`.

### 2. Implement the feature

Product wants `GET /api/games` to support tag filtering.

Expected behavior:

- Query parameter: `tags`
- Format: comma-separated values, for example `?tags=rpg,search`
- Matching is case-insensitive.
- A game must contain all requested tags to match.
- Empty tag entries should be ignored.
- Tag filtering should happen before sorting and pagination.

## Suggested Timebox

- 10 minutes: run the app and inspect the API shape.
- 20 minutes: reproduce and fix the quote bug.
- 35 minutes: implement tag filtering.
- 15 minutes: refactor only if useful and add/update checks.
- 10 minutes: prepare a short explanation of your changes and tradeoffs.

## Commands

Build the solution:

```powershell
dotnet build
```

Run the API:

```powershell
dotnet run
```

Run the practice checks:

```powershell
dotnet run --project PracticeChecks
```

The practice checks are expected to fail before your fix. They should pass after you complete both tasks.

## API Examples

Get available RPG games:

```http
GET /api/games?genre=RPG&availableOnly=true
```

Get games tagged with both `rpg` and `search`:

```http
GET /api/games?tags=rpg,search&availableOnly=true
```

Quote an order:

```http
POST /api/orders/quote
Content-Type: application/json

{
  "customerId": "customer-42",
  "loyaltyTier": "Gold",
  "lines": [
    { "gameId": "a6ef57f2-a1f5-4f4b-8d1d-fbd7f5b35731", "quantity": 1 },
    { "gameId": "301f1a0a-16c5-4a55-92b5-a2338c7108df", "quantity": 1 }
  ]
}
```
