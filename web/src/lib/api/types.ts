// Response shapes of the Portal Panel API.

/** Every failed request: `{ status, error, message, errors? }`. `message` and `errors` are already translated. */
export type ApiErrorBody = {
  status: number
  error: string
  message: string
  errors?: Record<string, string[]>
}

/** GET list endpoints (BaseController.GetAll). Item keys are the entity's PascalCase property names. */
export type Paginated<T> = {
  items: T[]
  currentPage: number
  totalPages: number
  pageSize: number
  totalCount: number
  hasPrevious: boolean
  hasNext: boolean
}

/** GET/POST/PUT single-item endpoints. */
export type ItemResponse<T> = {
  data: T
}

/** Query-string options read by the backend's QueryOptionsMiddleware. Only whitelisted fields are accepted. */
export type ListQuery = {
  page?: number
  pageSize?: number
  search?: string
  filter?: Record<string, string>
  sort?: string
  sortDirection?: 'asc' | 'desc'
}

export function toQueryString(query: ListQuery = {}): string {
  const params = new URLSearchParams()
  if (query.page) params.set('page', String(query.page))
  if (query.pageSize) params.set('pageSize', String(query.pageSize))
  if (query.search?.trim()) params.set('search', query.search.trim())
  if (query.filter) {
    const pairs = Object.entries(query.filter)
      .filter(([, v]) => v !== '')
      .map(([k, v]) => `${k}:${v}`)
    if (pairs.length) params.set('filter', pairs.join(','))
  }
  if (query.sort) {
    params.set('sort', query.sort)
    params.set('sort-direction', query.sortDirection ?? 'asc')
  }
  const qs = params.toString()
  return qs ? `?${qs}` : ''
}
