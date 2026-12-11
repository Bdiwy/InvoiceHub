import { apiRequest } from '@/lib/api-client'
import { API_ROUTES } from '@/lib/api/routes'
import { toQueryString, type ItemResponse, type ListQuery, type Paginated } from '@/lib/api/types'

/** A role as the API returns it (only the entity's [IncludeInResponse] properties). */
export type Role = {
  Id: string
  Name: string
  /** One of the three built-in owner roles, shared by every account: read-only (the API answers 403). */
  IsShared: boolean
  CreatedById: string
  CreatedAt: string
}

export type RoleInput = {
  name: string
}

/** Searchable / sortable fields, as whitelisted in the backend's RoleQueryConfiguration. */
export type RoleSortField = 'Name' | 'CreatedAt'

export function listRoles(query: ListQuery = {}) {
  return apiRequest<Paginated<Role>>(`${API_ROUTES.roles.list}${toQueryString(query)}`)
}

export async function getRole(id: string) {
  const res = await apiRequest<ItemResponse<Role>>(API_ROUTES.roles.item(id))
  return res.data
}

export async function createRole(input: RoleInput) {
  const res = await apiRequest<ItemResponse<Role>>(API_ROUTES.roles.list, {
    method: 'POST',
    body: JSON.stringify(input),
  })
  return res.data
}

export async function updateRole(id: string, input: RoleInput) {
  const res = await apiRequest<ItemResponse<Role>>(API_ROUTES.roles.item(id), {
    method: 'PUT',
    body: JSON.stringify(input),
  })
  return res.data
}

export function deleteRole(id: string) {
  return apiRequest<null>(API_ROUTES.roles.item(id), { method: 'DELETE' })
}
