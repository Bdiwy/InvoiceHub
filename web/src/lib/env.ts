const rawApiUrl = (import.meta.env.VITE_API_URL ?? '').trim()

/**
 * Base URL prepended to API paths. `VITE_API_URL=/` means "same origin" (Docker: Caddy proxies /api/*),
 * which gives an empty base so requests go to /api/... on the page's own host.
 */
export function getPublicApiBaseUrl(): string {
  return rawApiUrl.replace(/\/+$/, '')
}

/** False only when VITE_API_URL is unset: the app then runs its demo auth flow. */
export function isBackendApiConfigured(): boolean {
  return rawApiUrl.length > 0
}
