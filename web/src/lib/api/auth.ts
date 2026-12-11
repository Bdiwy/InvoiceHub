import { apiRequest } from '@/lib/api-client'
import { clearTokens, getRefreshToken, setTokens, setUserDetails } from '@/lib/auth-token'
import { API_ROUTES } from '@/lib/api/routes'

/**
 * Backend AuthResponseDto. Login and refresh fill the token fields;
 * register and logout only carry a (translated) message.
 */
export type AuthResponse = {
  isSuccess: boolean
  message?: string | null
  token?: string | null
  refreshToken?: string | null
  username?: string | null
  email?: string | null
  isOwner?: boolean | null
  tenantId?: string | null
}

export type LoginBody = {
  email: string
  password: string
}

/** Backend Domain.Entities.AccountType: decides which shared owner role the new owner gets. */
export type AccountType = 'Company' | 'Individual' | 'Office'

export type RegisterBody = {
  accountType: AccountType
  username: string
  phoneNumber: string
  email: string
  password: string
}

function persistAuthResponse(data: AuthResponse): void {
  if (!data.token) return
  setTokens(data.token, data.refreshToken ?? undefined)
  setUserDetails({
    email: data.email ?? null,
    username: data.username ?? null,
    isOwner: data.isOwner ?? false,
    tenantId: data.tenantId ?? null,
  })
}

export async function loginWithPassword(body: LoginBody): Promise<AuthResponse> {
  const data = await apiRequest<AuthResponse>(API_ROUTES.auth.login, {
    method: 'POST',
    body: JSON.stringify(body),
  })
  persistAuthResponse(data)
  return data
}

/** Creates the account only: the API does not sign the user in, so send them to the login page next. */
export function registerAccount(body: RegisterBody): Promise<AuthResponse> {
  return apiRequest<AuthResponse>(API_ROUTES.auth.register, {
    method: 'POST',
    body: JSON.stringify(body),
  })
}

/** Revokes the session on the server; the local tokens are cleared even if that call fails. */
export async function logOut(): Promise<void> {
  try {
    await apiRequest<AuthResponse>(API_ROUTES.auth.logout, { method: 'POST' })
  } finally {
    clearTokens()
  }
}

let refreshInFlight: Promise<AuthResponse | null> | null = null

/**
 * Exchanges the stored refresh token for a new token pair. Concurrent callers
 * (several requests hitting 401 at once) share one request, since the server
 * rotates the refresh token and a second use of the old one would fail.
 */
export function tryRefreshToken(): Promise<AuthResponse | null> {
  const currentRefreshToken = getRefreshToken()
  if (currentRefreshToken == null) return Promise.resolve(null)

  refreshInFlight ??= (async () => {
    try {
      const data = await apiRequest<AuthResponse>(API_ROUTES.auth.refreshToken, {
        method: 'POST',
        body: JSON.stringify({ refreshToken: currentRefreshToken }),
      }, { silent: true })
      persistAuthResponse(data)
      return data.token ? data : null
    } catch {
      return null
    } finally {
      refreshInFlight = null
    }
  })()

  return refreshInFlight
}
