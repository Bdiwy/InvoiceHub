<script setup lang="ts">
import { computed, onBeforeUnmount, onMounted, ref, watch } from 'vue'
import { ArrowDownAZ, ArrowUpAZ, Check, Pencil, Plus, Search, Trash2, X } from 'lucide-vue-next'
import Breadcrumb from '@/components/Breadcrumb.vue'
import Button from '@/components/ui/Button.vue'
import Input from '@/components/ui/Input.vue'
import Card from '@/components/ui/Card.vue'
import CardHeader from '@/components/ui/CardHeader.vue'
import CardTitle from '@/components/ui/CardTitle.vue'
import CardDescription from '@/components/ui/CardDescription.vue'
import CardContent from '@/components/ui/CardContent.vue'
import { useAppI18n } from '@/composables/useAppI18n'
import { normalizeError } from '@/lib/api-client'
import { createRole, deleteRole, listRoles, updateRole, type Role, type RoleSortField } from '@/lib/api/roles'
import type { Paginated } from '@/lib/api/types'
import { formatApiDate } from '@/lib/utils'

const { t, ti, locale } = useAppI18n()

const PAGE_SIZE = 10

const result = ref<Paginated<Role> | null>(null)
const loading = ref(false)
const search = ref('')
const page = ref(1)
const sort = ref<RoleSortField>('CreatedAt')
const sortDirection = ref<'asc' | 'desc'>('desc')

const newName = ref('')
const createError = ref('')
const creating = ref(false)

const editingId = ref<string | null>(null)
const editName = ref('')
const editError = ref('')

const roles = computed(() => result.value?.items ?? [])

async function load() {
  loading.value = true
  try {
    result.value = await listRoles({
      page: page.value,
      pageSize: PAGE_SIZE,
      search: search.value,
      sort: sort.value,
      sortDirection: sortDirection.value,
    })
    // Deleting the last role of the last page leaves the page empty: step back.
    if (result.value.items.length === 0 && page.value > 1 && result.value.totalPages < page.value) {
      page.value = Math.max(1, result.value.totalPages)
    }
  } catch {
    // apiRequest already flashed the API's message.
  } finally {
    loading.value = false
  }
}

let searchTimer: ReturnType<typeof setTimeout> | undefined
watch(search, () => {
  clearTimeout(searchTimer)
  searchTimer = setTimeout(() => {
    if (page.value === 1) load()
    else page.value = 1
  }, 300)
})
watch([page, sort, sortDirection], load)
onMounted(load)
onBeforeUnmount(() => clearTimeout(searchTimer))

function toggleSort(field: RoleSortField) {
  if (sort.value === field) {
    sortDirection.value = sortDirection.value === 'asc' ? 'desc' : 'asc'
  } else {
    sort.value = field
    sortDirection.value = field === 'Name' ? 'asc' : 'desc'
  }
}

/** First field error for Name, else the API's message (e.g. a 409 "already exists"). */
function nameError(err: unknown): string {
  const { message, errors } = normalizeError(err)
  return errors?.Name?.[0] ?? message ?? ''
}

async function submitCreate() {
  createError.value = ''
  creating.value = true
  try {
    await createRole({ name: newName.value.trim() })
    newName.value = ''
    await load()
  } catch (err) {
    createError.value = nameError(err)
  } finally {
    creating.value = false
  }
}

function startEdit(role: Role) {
  editingId.value = role.Id
  editName.value = role.Name
  editError.value = ''
}

function cancelEdit() {
  editingId.value = null
  editError.value = ''
}

async function submitEdit(role: Role) {
  const name = editName.value.trim()
  if (name === role.Name) return cancelEdit()
  editError.value = ''
  try {
    const updated = await updateRole(role.Id, { name })
    Object.assign(role, updated)
    cancelEdit()
  } catch (err) {
    editError.value = nameError(err)
  }
}

async function remove(role: Role) {
  if (!window.confirm(ti('roles.confirmDelete', { name: role.Name }))) return
  try {
    await deleteRole(role.Id)
    await load()
  } catch {
    // apiRequest already flashed the API's message.
  }
}
</script>

<template>
  <div class="space-y-6">
    <Breadcrumb
      :items="[
        { label: t('common.dashboard'), href: '/dashboard' },
        { label: t('settings.breadcrumb'), href: '/settings' },
        { label: t('roles.title'), active: true },
      ]"
    />
    <div>
      <h1 class="text-3xl font-bold text-foreground">{{ t('roles.title') }}</h1>
      <p class="text-muted-foreground mt-1">{{ t('roles.subtitle') }}</p>
    </div>

    <Card class="bg-card border-border">
      <CardHeader>
        <CardTitle>{{ t('roles.newRole') }}</CardTitle>
      </CardHeader>
      <CardContent>
        <form class="flex flex-col gap-2 sm:flex-row sm:items-start" @submit.prevent="submitCreate">
          <div class="flex-1">
            <Input v-model="newName" :placeholder="t('roles.namePlaceholder')" maxlength="300" />
            <p v-if="createError" class="text-xs text-destructive mt-1">{{ createError }}</p>
          </div>
          <Button type="submit" :disabled="creating || !newName.trim()">
            <Plus class="w-4 h-4" />
            {{ t('common.create') }}
          </Button>
        </form>
      </CardContent>
    </Card>

    <Card class="bg-card border-border">
      <CardHeader>
        <div class="flex flex-col gap-3 sm:flex-row sm:items-center sm:justify-between">
          <div>
            <CardTitle>{{ t('roles.title') }}</CardTitle>
            <CardDescription v-if="result">{{ ti('roles.total', { count: result.totalCount }) }}</CardDescription>
          </div>
          <div class="relative w-full sm:w-64">
            <Search class="absolute start-3 top-1/2 -translate-y-1/2 w-4 h-4 text-muted-foreground" />
            <Input v-model="search" type="search" class="ps-9" :placeholder="t('roles.searchPlaceholder')" />
          </div>
        </div>
      </CardHeader>
      <CardContent>
        <div class="overflow-x-auto">
          <table class="w-full min-w-[560px]">
            <thead>
              <tr class="border-b border-border">
                <th class="text-start py-3 px-4 font-medium text-sm text-muted-foreground">
                  <button type="button" class="inline-flex items-center gap-1 hover:text-foreground" @click="toggleSort('Name')">
                    {{ t('common.name') }}
                    <template v-if="sort === 'Name'">
                      <ArrowDownAZ v-if="sortDirection === 'asc'" class="w-4 h-4" />
                      <ArrowUpAZ v-else class="w-4 h-4" />
                    </template>
                  </button>
                </th>
                <th class="text-start py-3 px-4 font-medium text-sm text-muted-foreground">
                  <button type="button" class="inline-flex items-center gap-1 hover:text-foreground" @click="toggleSort('CreatedAt')">
                    {{ t('roles.createdAt') }}
                    <template v-if="sort === 'CreatedAt'">
                      <ArrowDownAZ v-if="sortDirection === 'asc'" class="w-4 h-4" />
                      <ArrowUpAZ v-else class="w-4 h-4" />
                    </template>
                  </button>
                </th>
                <th class="text-end py-3 px-4 font-medium text-sm text-muted-foreground">{{ t('common.actions') }}</th>
              </tr>
            </thead>
            <tbody>
              <tr v-for="role in roles" :key="role.Id" class="border-b border-border hover:bg-muted/50 transition-colors">
                <td class="py-3 px-4 text-sm font-medium text-foreground">
                  <form v-if="editingId === role.Id" class="flex items-start gap-2" @submit.prevent="submitEdit(role)">
                    <div class="flex-1">
                      <Input v-model="editName" maxlength="300" @keydown.esc="cancelEdit" />
                      <p v-if="editError" class="text-xs text-destructive mt-1">{{ editError }}</p>
                    </div>
                    <Button type="submit" size="icon" variant="ghost" :aria-label="t('common.save')" :disabled="!editName.trim()">
                      <Check class="w-4 h-4" />
                    </Button>
                    <Button type="button" size="icon" variant="ghost" :aria-label="t('common.cancel')" @click="cancelEdit">
                      <X class="w-4 h-4" />
                    </Button>
                  </form>
                  <span v-else>{{ role.Name }}</span>
                </td>
                <td class="py-3 px-4 text-sm text-muted-foreground">{{ formatApiDate(role.CreatedAt, String(locale)) }}</td>
                <td class="py-3 px-4">
                  <span v-if="role.IsShared" class="flex justify-end text-xs text-muted-foreground">{{ t('roles.builtIn') }}</span>
                  <div v-else class="flex justify-end gap-1">
                    <Button size="icon" variant="ghost" :aria-label="t('roles.rename')" :title="t('roles.rename')" @click="startEdit(role)">
                      <Pencil class="w-4 h-4" />
                    </Button>
                    <Button size="icon" variant="ghost" class="text-destructive" :aria-label="t('common.delete')" :title="t('common.delete')" @click="remove(role)">
                      <Trash2 class="w-4 h-4" />
                    </Button>
                  </div>
                </td>
              </tr>
              <tr v-if="!loading && roles.length === 0">
                <td colspan="3" class="py-8 text-center text-sm text-muted-foreground">
                  {{ search.trim() ? t('roles.noMatches') : t('roles.empty') }}
                </td>
              </tr>
            </tbody>
          </table>
        </div>

        <div v-if="result && result.totalPages > 1" class="flex items-center justify-between gap-2 pt-4">
          <span class="text-sm text-muted-foreground">{{ ti('roles.pageOf', { page: result.currentPage, total: result.totalPages }) }}</span>
          <div class="flex gap-2">
            <Button variant="outline" size="sm" :disabled="!result.hasPrevious" @click="page--">{{ t('roles.previous') }}</Button>
            <Button variant="outline" size="sm" :disabled="!result.hasNext" @click="page++">{{ t('roles.next') }}</Button>
          </div>
        </div>
      </CardContent>
    </Card>
  </div>
</template>
