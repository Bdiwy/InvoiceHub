// Keep in sync with the backend controllers (Api/Controllers in the repo root).
export const API_ROUTES = {
  auth: {
    login: '/api/auth/login',
    register: '/api/auth/register',
    logout: '/api/auth/logout',
    refreshToken: '/api/auth/refresh-token',
  },
  roles: {
    list: '/api/roles',
    item: (id: string) => `/api/roles/${encodeURIComponent(id)}`,
  },
} as const
