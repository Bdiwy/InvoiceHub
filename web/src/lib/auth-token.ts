const ACCESS_KEY = 'portal-panel-access-token'
const REFRESH_KEY = 'portal-panel-refresh-token'
const User_Details = 'portal-panel-user-details'

export function getAccessToken(): string | null {
  if (typeof window === 'undefined') return null
  return window.localStorage.getItem(ACCESS_KEY)
}

export function setTokens(access: string, refresh?: string): void {
  window.localStorage.setItem(ACCESS_KEY, access)
  if (refresh) window.localStorage.setItem(REFRESH_KEY, refresh)
}

export function setUserDetails(userData: any): void {
  window.localStorage.setItem(User_Details, JSON.stringify({ ...userData }))
}

export function getUserDetails(): any | null {
  if (typeof window === 'undefined') return null
  const userData = window.localStorage.getItem(User_Details)
  return userData ? JSON.parse(userData) : null
}

export function clearTokens(): void {
  window.localStorage.removeItem(ACCESS_KEY)
  window.localStorage.removeItem(REFRESH_KEY)
  window.localStorage.removeItem(User_Details)
}
export function getRefreshToken():string | null{
  if (typeof window === 'undefined') return null
  return window.localStorage.getItem(REFRESH_KEY) 
}