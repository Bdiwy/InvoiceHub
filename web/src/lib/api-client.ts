import { clearTokens, getAccessToken } from '@/lib/auth-token'
import { getPublicApiBaseUrl, isBackendApiConfigured } from '@/lib/env'
import { hideSpinners, showSpinner } from '@/services/LoadingSpinnerService'
import { showFlash, typeFromStatus } from '@/services/flashMessagesService'
import { i18n } from '@/i18n'
import { tryRefreshToken } from './api/auth'
import { API_ROUTES } from './api/routes'
import router, { getLastVisited } from '@/router'

export type ValidationErrors = Record<string, string[]>

export interface ApiResultError {
  message?: string
  errors?: ValidationErrors
}

export class ApiError extends Error implements ApiResultError {
  constructor(
    message: string,
    public status: number,
    public body?: unknown,
    public errors?: ValidationErrors,
  ) {
    super(message)
    this.name = 'ApiError'
  }
}

export type RequestOptions = {
  /** No spinner and no flash message (background calls such as the token refresh). */
  silent?: boolean
}

// Endpoints whose 401 means "wrong credentials / bad refresh token", not "session expired":
// they must not trigger a refresh-and-retry or a redirect to the login page.
const AUTH_ENDPOINTS: readonly string[] = [
  API_ROUTES.auth.login,
  API_ROUTES.auth.register,
  API_ROUTES.auth.refreshToken,
]

const tr = (key: string) => i18n.global.t(key) as string

function joinBase(path: string): string {
  const base = getPublicApiBaseUrl()
  const p = path.startsWith('/') ? path : `/${path}`
  return `${base}${p}`
}

/** The backend's ApiErrorResponse / AuthResponseDto carry an already translated `message`. */
function messageFromBody(data: unknown): string {
  if (data && typeof data === 'object') {
    const o = data as Record<string, unknown>
    const m = o.message ?? o.title
    if (typeof m === 'string' && m.trim()) return m
    const errs = o.errors
    if (errs && typeof errs === 'object') {
      const first = Object.values(errs)[0]
      if (Array.isArray(first) && first.length) return String(first[0])
    }
  }
  if (typeof data === 'string' && data.trim()) return data
  return ''
}

async function parseBody(res: Response): Promise<unknown> {
  const text = await res.text()
  if (!text) return null
  try {
    return JSON.parse(text)
  } catch {
    return text
  }
}

function buildHeaders(init: RequestInit): Headers {
  const headers = new Headers(init.headers)

  if (!headers.has('Accept')) headers.set('Accept', 'application/json')
  // The API translates every message to this culture (Content-Language comes back).
  if (!headers.has('Accept-Language')) headers.set('Accept-Language', String(i18n.global.locale.value))
  // Sessions are stored per device type; the browser is always WEB.
  if (!headers.has('X-Device-Type')) headers.set('X-Device-Type', 'WEB')

  const token = getAccessToken()
  if (token) headers.set('Authorization', `Bearer ${token}`)

  if (typeof init.body === 'string' && !headers.has('Content-Type')) {
    headers.set('Content-Type', 'application/json')
  }

  return headers
}

async function send(path: string, init: RequestInit): Promise<Response> {
  try {
    return await fetch(joinBase(path), { ...init, headers: buildHeaders(init) })
  } catch {
    throw new ApiError(tr('statusCode.network'), 0)
  }
}

function toApiError(response: Response, body: unknown): ApiError {
  const errors =
    body && typeof body === 'object' && 'errors' in body
      ? ((body as { errors?: ValidationErrors }).errors ?? undefined)
      : undefined
  return new ApiError(messageFromBody(body) || response.statusText, response.status, body, errors)
}

async function expireSession(): Promise<never> {
  clearTokens()
  showFlash(tr('statusCode.sessionExpired'), 'danger')
  if (router.currentRoute.value.name !== 'login') await router.push({ name: 'login' })
  throw new ApiError(tr('statusCode.sessionExpired'), 401)
}

async function request<T>(path: string, init: RequestInit, options: RequestOptions, retried: boolean): Promise<T> {
  if (!isBackendApiConfigured()) throw new ApiError(tr('statusCode.apiNotConfigured'), 0)

  const response = await send(path, init)
  const isAuthEndpoint = AUTH_ENDPOINTS.includes(path)

  if (response.status === 401 && !isAuthEndpoint) {
    if (!retried && (await tryRefreshToken())) return request<T>(path, init, options, true)
    return expireSession()
  }

  const body = await parseBody(response)
  const message = messageFromBody(body)

  if (!options.silent && message) showFlash(message, typeFromStatus(response.status))

  if (response.status === 403) {
    const last = getLastVisited()
    await router.push(last ?? { name: 'forbidden' })
  }

  if (!response.ok) throw toApiError(response, body)

  return body as T
}

/**
 * fetch wrapper for the Portal Panel API: adds auth, culture and device headers,
 * refreshes the access token once on 401, flashes the API's translated message,
 * and throws ApiError (with field `errors`) for any non-2xx response.
 */
export async function apiRequest<T>(path: string, init: RequestInit = {}, options: RequestOptions = {}): Promise<T> {
  if (!options.silent) showSpinner()
  try {
    return await request<T>(path, init, options, false)
  } finally {
    if (!options.silent) hideSpinners()
  }
}

export function normalizeError(err: unknown): ApiResultError {
  if (err instanceof ApiError) return { message: err.message, errors: err.errors }
  if (err && typeof err === 'object') {
    const o = err as { message?: string; errors?: ValidationErrors }
    return { message: o.message, errors: o.errors }
  }
  return { message: tr('statusCode.unexpected') }
}
