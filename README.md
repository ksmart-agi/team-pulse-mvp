# Team Pulse MVP

Minimal anonymous “Team Pulse” tool:
- Engineers submit an anonymous pulse (score 1–5), optional comment, required category
- Leadership sees **aggregated** summary only (no raw comments/rows)

## Repo layout
- `backend/` — .NET 10 Web API (DDD-ish vertical slice: Domain/Application/Infrastructure/API)
- `frontend/` — Nuxt 4 app (Submit + Summary pages)
- `sql/` — T-SQL reporting artifact

## Quick start (Windows)

### Backend
Prereqs: .NET 10 SDK

```powershell
cd backend
# restore + run
# (use your preferred .NET 10 preview SDK)
dotnet restore
dotnet run --project src/TeamPulse.Api
```

Backend URL: `http://localhost:5000`

### Frontend
Prereqs: Node.js 20+ (or 22+), pnpm recommended

```powershell
cd frontend
pnpm install
pnpm dev
```

Frontend URL: `http://localhost:3000`

## API
- `POST /api/pulse`
- `GET /api/pulse/summary`
- `GET /api/pulse/categories`

See `backend/` for request/response shapes.
