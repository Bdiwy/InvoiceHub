<script setup lang="ts">
import { RouterLink, useRoute } from 'vue-router'
import {
  LayoutDashboard,
  ShieldCheck,
  Settings,
  ChevronRight,
  X,
} from 'lucide-vue-next'
import { cn } from '@/lib/utils'
import { useAppI18n } from '@/composables/useAppI18n'
import { getUserDetails } from '@/lib/auth-token'

defineProps<{ open: boolean }>()
defineEmits<{ close: [] }>()

const route = useRoute()
const { t } = useAppI18n()
const user = getUserDetails() as { username?: string; email?: string } | null

const navigationItems = [
  { labelKey: 'common.dashboard', href: '/dashboard', icon: LayoutDashboard },
  { labelKey: 'common.roles', href: '/settings/roles', icon: ShieldCheck },
  { labelKey: 'common.settings', href: '/settings', icon: Settings },
]

function isActive(href: string) {
  if (href === '/dashboard') return route.path.startsWith('/dashboard')
  return route.path === href
}
</script>

<template>
  <div v-if="open" class="fixed inset-0 bg-black/50 z-30 md:hidden" @click="$emit('close')" />
  <aside
    :class="
      cn(
        'fixed md:static start-0 top-0 h-screen md:h-auto w-64 bg-primary text-primary-foreground z-40 transition-all duration-300 flex flex-col',
        open ? 'translate-x-0' : '-translate-x-full rtl:translate-x-full md:translate-x-0 md:rtl:translate-x-0',
      )
    "
  >
    <button
      type="button"
      class="md:hidden absolute top-4 end-4 p-2 hover:bg-secondary/20 rounded-md"
      aria-label="Close sidebar"
      @click="$emit('close')"
    >
      <X class="w-5 h-5" />
    </button>
    <div class="px-4 py-4 border-b border-sidebar-border">
      <h2 class="text-lg font-bold">{{ t('common.brand') }}</h2>
      <p class="text-xs text-primary-foreground/70 mt-1">{{ t('common.dashboard') }}</p>
    </div>
    <nav class="flex-1 px-2 py-4 space-y-1 overflow-y-auto">
      <RouterLink
        v-for="item in navigationItems"
        :key="item.href"
        :to="item.href"
        :class="
          cn(
            'flex items-center gap-3 px-3 py-2 rounded-md text-sm font-medium transition-colors',
            isActive(item.href) ? 'bg-secondary text-secondary-foreground' : 'text-primary-foreground hover:bg-secondary/10',
          )
        "
      >
        <component :is="item.icon" class="w-5 h-5 shrink-0" />
        <span class="flex-1">{{ t(item.labelKey) }}</span>
        <ChevronRight v-if="isActive(item.href)" class="w-4 h-4" />
      </RouterLink>
    </nav>
    <div class="px-4 py-4 border-t border-sidebar-border">
      <div class="flex items-center gap-2 p-2 rounded-md bg-secondary/10">
        <div class="w-8 h-8 rounded bg-accent flex items-center justify-center text-primary text-xs font-bold">{{ user?.username?.charAt(0).toUpperCase() || 'U' }}</div>
        <div class="flex-1 min-w-0">
          <p class="text-xs font-medium truncate">{{ user?.username }}</p>
          <p class="text-xs text-primary-foreground/70 truncate">{{ user?.email }}</p>
        </div>
      </div>
    </div>
  </aside>
</template>
