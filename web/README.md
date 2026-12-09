# Portal Panel — Vue frontend

Vue 3 + Vite frontend for the Portal Panel API (the parent folder of this repo): a generic, business-agnostic portal (auth, roles, settings) with i18n (en/ar) and light/dark themes.

## Requirements

- Node.js **20+** (use `nvm use 24`)

## Setup

```bash
cd web                        # from the repo root; start the API first: dotnet run --project Api
npm install
cp .env.example .env   # VITE_API_URL=http://localhost:5039 (backend `dotnet run --project Api`)
npm run dev
```

Open http://localhost:5173

## Scripts

| Command | Description |
|---------|-------------|
| `npm run dev` | Dev server |
| `npm run build` | Production build |
| `npm run preview` | Preview production build |

## Environment

| Variable | Description |
|----------|-------------|
| `VITE_API_URL` | Portal Panel API base URL. Backend dev server: `http://localhost:5039`; the API's CORS allows `http://localhost:5173` |

Without `VITE_API_URL`, login/register use a 1s demo delay and redirect to the dashboard.

## Project layout

- `src/views/` — pages
- `src/router/index.ts` — routes (`meta.layout`: `auth` | `authenticated`)
- `src/lib/api/` — API calls (`routes.ts` endpoint paths, `types.ts` response shapes, `auth.ts`, `roles.ts`)
- `src/components/` — shell (header, sidebars, footer) + UI primitives
- `src/assets/styles/globals.css` — shared Tailwind theme
- `src/messages/` — en.json / ar.json (i18n)
