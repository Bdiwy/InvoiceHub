# Portal Panel — Vue frontend

Vue 3 + Vite + TypeScript + Tailwind v4 frontend for the **Portal Panel API**, which lives in the same repo: the backend is the parent folder (`../Api`, `../src`, see `../CLAUDE.md`). It is a generic, business-agnostic portal: auth, dashboard, settings, roles. **Do not add domain-specific (business) pages unless asked.**

## Commands

```bash
npm install
npm run dev        # http://localhost:5173
npm run build      # vite build (does not type-check)
npx vue-tsc --noEmit -p tsconfig.json   # type-check
```

Node 20+ (`.nvmrc`). No test setup yet.

## Linking to the backend

- `.env`: `VITE_API_URL=http://localhost:5039` (backend: `dotnet run --project Api` from the repo root, http profile). Read via `src/lib/env.ts`.
- Backend CORS policy `AllowFront` only allows `http://localhost:5173`; `vite.config.ts` pins that port (`strictPort`). Change both sides together.
- Every request sends `Accept-Language` (current locale; the API translates its messages) and `X-Device-Type: WEB` (sessions are per device type).
- `VITE_API_URL=/` means same origin (requests go to `/api/...` on the page's host). The Docker image is built that way: Caddy (`../caddy/Caddyfile`, :8080) proxies `/api/*` to the API and the rest to this app (`Dockerfile`, served by Caddy via `Caddyfile`, SPA fallback to `index.html`).
- From the repo root, `./run.sh` starts the API and this dev server together (restarting them if already running).
- Without `VITE_API_URL`, auth falls back to a demo flow.

## Structure

- `src/router/index.ts`: routes; `meta.layout` is `'auth'` (AuthLayout) or `'authenticated'` (AuthenticatedLayout). The guard redirects unauthenticated users to `/login` after trying a token refresh.
- `src/lib/api-client.ts`: `apiRequest<T>(path, init, { silent })` fetch wrapper. On 401 (except login/register/refresh) it refreshes the token once and retries, else clears tokens and goes to `/login`. It flashes the API's `message` (already translated: never pass it through `t()`) and throws `ApiError` with field `errors` for non-2xx. `normalizeError` turns that into `{ message, errors }` for forms.
- `src/lib/api/`: `routes.ts` (`API_ROUTES`), `types.ts` (`Paginated<T>`, `ItemResponse<T>`, `ApiErrorBody`, `ListQuery` → query string), `auth.ts` (login/register/logout/refresh), `roles.ts` (roles CRUD).
- Backend shapes: lists are `{ items, currentPage, totalPages, pageSize, totalCount, hasPrevious, hasNext }`, single items `{ data }`. Item keys are **PascalCase** (`Id`, `Name`, `CreatedAt`), and only the entity's `[IncludeInResponse]` properties are present. Errors are `{ status, error, message, errors? }` with `errors` keyed by PascalCase field (`Name`, `Email`). Register returns no tokens: send the user to `/login`.
- `src/lib/auth-token.ts`: tokens + user details in localStorage (keys prefixed `portal-panel-`).
- `src/services/`: flash messages and loading spinner services.
- `src/components/ui/`: shadcn-style primitives (Button, Card, Input, Tabs…). Shell: `AppHeader`, `SidebarNav`, `LeftSidebar`, `RightSidebar`, `FooterBar`.
- `src/views/`: pages. `DashboardView` and `SettingsRolesView` use the roles API and the stored login details; `RightSidebar` (activity) still uses placeholder data until an endpoint exists. There is no users/profile endpoint yet, so the settings profile tab is read-only.

## Conventions

- **i18n**: every user-visible string goes through `useAppI18n().t(...)`. Add each key to **both** `src/messages/en.json` and `src/messages/ar.json` (same key set). Arabic is RTL: use logical Tailwind classes (`ms-`, `me-`, `ps-`, `start`, `end`, `rtl:`) rather than `left/right`.
- Imports use the `@/` alias for `src/`.
- Brand name comes from `common.brand` ("Portal Panel"); don't hard-code it in templates.

## Adding a page

1. View in `src/views/`, using `Breadcrumb` + the `t()` helper.
2. Route in `src/router/index.ts` with `meta: { layout: 'authenticated' }`.
3. Nav entries in `SidebarNav.vue` and `LeftSidebar.vue`.
4. Endpoint path in `API_ROUTES`, a typed client in `src/lib/api/<resource>.ts` calling `apiRequest`.
5. i18n keys in both message files.
