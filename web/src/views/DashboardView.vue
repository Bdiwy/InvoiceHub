<script setup lang="ts">
import { computed, onMounted, ref } from 'vue'
import { RouterLink } from 'vue-router'
import { ShieldCheck, UserRound, KeyRound } from 'lucide-vue-next'
import Breadcrumb from '@/components/Breadcrumb.vue'
import Button from '@/components/ui/Button.vue'
import Card from '@/components/ui/Card.vue'
import CardHeader from '@/components/ui/CardHeader.vue'
import CardTitle from '@/components/ui/CardTitle.vue'
import CardDescription from '@/components/ui/CardDescription.vue'
import CardContent from '@/components/ui/CardContent.vue'
import { useAppI18n } from '@/composables/useAppI18n'
import { getUserDetails } from '@/lib/auth-token'
import { isBackendApiConfigured } from '@/lib/env'
import { listRoles, type Role } from '@/lib/api/roles'
import { formatApiDate } from '@/lib/utils'

const { t, locale } = useAppI18n()

const user = getUserDetails() as { username?: string; email?: string; isOwner?: boolean } | null
const roleCount = ref<number | null>(null)
const latestRoles = ref<Role[]>([])

const overviewCards = computed(() => [
  {
    titleKey: 'dashboard.cardRoles',
    value: roleCount.value ?? '—',
    sub: '',
    icon: ShieldCheck,
    color: 'text-purple-600',
  },
  {
    titleKey: 'dashboard.cardAccount',
    value: user?.username ?? '—',
    sub: user?.email ?? '',
    icon: UserRound,
    color: 'text-blue-600',
  },
  {
    titleKey: 'dashboard.cardAccess',
    value: user?.isOwner ? t('dashboard.owner') : t('dashboard.member'),
    sub: '',
    icon: KeyRound,
    color: 'text-emerald-600',
  },
])

onMounted(async () => {
  if (!isBackendApiConfigured()) return
  try {
    const result = await listRoles({ pageSize: 5, sort: 'CreatedAt', sortDirection: 'desc' })
    roleCount.value = result.totalCount
    latestRoles.value = result.items
  } catch {
    // apiRequest already flashed the API's message.
  }
})
</script>

<template>
  <div class="space-y-6">
    <Breadcrumb
      :items="[
        { label: t('dashboard.breadcrumbHome'), href: '/dashboard' },
        { label: t('dashboard.title'), active: true },
      ]"
    />
    <div class="flex flex-col gap-4 sm:flex-row sm:items-center sm:justify-between">
      <div>
        <h1 class="text-3xl font-bold text-foreground">{{ t('dashboard.title') }}</h1>
        <p class="text-muted-foreground mt-1">{{ t('dashboard.subtitle') }}</p>
      </div>
      <RouterLink to="/settings/roles">
        <Button class="bg-primary hover:bg-primary/90 w-full sm:w-auto">{{ t('dashboard.manageRoles') }}</Button>
      </RouterLink>
    </div>
    <div class="grid grid-cols-1 md:grid-cols-3 gap-6">
      <Card v-for="card in overviewCards" :key="card.titleKey" class="bg-card border-border hover:shadow-md transition-shadow">
        <CardHeader class="pb-3">
          <div class="flex items-start justify-between gap-2">
            <CardTitle class="text-sm font-medium text-muted-foreground leading-snug">{{ t(card.titleKey) }}</CardTitle>
            <component :is="card.icon" :class="`w-5 h-5 shrink-0 ${card.color}`" />
          </div>
        </CardHeader>
        <CardContent>
          <div class="space-y-1">
            <p class="text-2xl font-bold text-foreground truncate">{{ card.value }}</p>
            <p v-if="card.sub" class="text-sm text-muted-foreground truncate">{{ card.sub }}</p>
          </div>
        </CardContent>
      </Card>
    </div>
    <Card class="bg-card border-border">
      <CardHeader>
        <div class="flex flex-col gap-3 sm:flex-row sm:items-center sm:justify-between">
          <div>
            <CardTitle>{{ t('dashboard.recentRolesTitle') }}</CardTitle>
            <CardDescription>{{ t('dashboard.recentRolesDesc') }}</CardDescription>
          </div>
          <RouterLink to="/settings/roles">
            <Button variant="outline" class="border-border hover:bg-muted w-full sm:w-auto">{{ t('common.viewAll') }}</Button>
          </RouterLink>
        </div>
      </CardHeader>
      <CardContent>
        <div class="overflow-x-auto">
          <table class="w-full min-w-[480px]">
            <thead>
              <tr class="border-b border-border">
                <th class="text-start py-3 px-4 font-medium text-sm text-muted-foreground">{{ t('common.name') }}</th>
                <th class="text-start py-3 px-4 font-medium text-sm text-muted-foreground">{{ t('roles.createdAt') }}</th>
              </tr>
            </thead>
            <tbody>
              <tr v-for="role in latestRoles" :key="role.Id" class="border-b border-border hover:bg-muted/50 transition-colors">
                <td class="py-3 px-4 text-sm font-medium text-foreground">{{ role.Name }}</td>
                <td class="py-3 px-4 text-sm text-muted-foreground">{{ formatApiDate(role.CreatedAt, String(locale)) }}</td>
              </tr>
              <tr v-if="latestRoles.length === 0">
                <td colspan="2" class="py-8 text-center text-sm text-muted-foreground">{{ t('roles.empty') }}</td>
              </tr>
            </tbody>
          </table>
        </div>
      </CardContent>
    </Card>
  </div>
</template>
