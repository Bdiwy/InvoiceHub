<script setup lang="ts">
import { ChevronRight, UserPlus, ShieldCheck, LogIn } from 'lucide-vue-next'
import { cn } from '@/lib/utils'
import { useAppI18n } from '@/composables/useAppI18n'

const { open } = defineProps<{ open: boolean }>()
defineEmits<{ toggle: [] }>()
const { t } = useAppI18n()

const recentActivities = [
  { id: 1, messageKey: 'activity.userRegistered' as const, timeKey: 'activity.hoursAgo2' as const, icon: UserPlus, color: 'text-blue-500' },
  { id: 2, messageKey: 'activity.roleUpdated' as const, timeKey: 'activity.hoursAgo4' as const, icon: ShieldCheck, color: 'text-purple-500' },
  { id: 4, messageKey: 'activity.newLogin' as const, timeKey: 'activity.daysAgo2' as const, icon: LogIn, color: 'text-yellow-500' },
]
</script>

<template>
  <aside
    :class="
      cn(
        'hidden md:flex h-full bg-sidebar border-s border-sidebar-border transition-all duration-300 flex-col shrink-0',
        open ? 'w-64' : 'w-20',
      )
    "
  >
    <div class="flex items-center justify-between px-4 py-3 border-b border-sidebar-border">
      <button
        type="button"
        class="p-1.5 hover:bg-sidebar-primary/20 rounded-md transition-colors"
        :aria-label="t('activity.toggleRight')"
        @click="$emit('toggle')"
      >
        <ChevronRight :class="cn('w-4 h-4 transition-transform text-sidebar-foreground', open && 'rotate-180')" />
      </button>
      <span v-if="open" class="text-sm font-semibold text-sidebar-foreground">{{ t('activity.title') }}</span>
    </div>

    <div class="flex-1 overflow-y-auto">
      <div v-if="open" class="p-3 space-y-3">
        <div class="text-xs font-semibold text-sidebar-foreground/70 uppercase tracking-wider">
          {{ t('activity.recentActivity') }}
        </div>
        <div
          v-for="activity in recentActivities"
          :key="activity.id"
          class="p-3 rounded-lg border border-sidebar-border hover:bg-sidebar-primary/20 transition-colors shadow-soft"
        >
          <div class="flex items-start gap-3">
            <component :is="activity.icon" :class="cn('w-4 h-4 mt-0.5 shrink-0', activity.color)" />
            <div class="flex-1 min-w-0">
              <p class="text-xs font-medium text-sidebar-foreground truncate">{{ t(activity.messageKey) }}</p>
              <p class="text-xs text-sidebar-foreground/70 mt-1">{{ t(activity.timeKey) }}</p>
            </div>
          </div>
        </div>
      </div>
      <div v-else class="flex flex-col items-center gap-4 py-6 px-2">
        <div class="flex flex-col gap-2">
          <button
            v-for="activity in recentActivities"
            :key="activity.id"
            type="button"
            class="p-2 rounded-md hover:bg-sidebar-primary/20 transition-colors text-sidebar-foreground/70 hover:text-sidebar-foreground"
            :title="t(activity.messageKey)"
          >
            <component :is="activity.icon" :class="cn('w-5 h-5', activity.color)" />
          </button>
        </div>
      </div>
    </div>

    <div v-if="open" class="px-3 py-3 border-t border-sidebar-border bg-sidebar-primary/10">
      <div class="grid grid-cols-2 gap-2 text-xs">
        <div>
          <p class="text-sidebar-foreground/70">{{ t('activity.activeUsers') }}</p>
          <p class="font-semibold text-sidebar-foreground">24</p>
        </div>
        <div>
          <p class="text-sidebar-foreground/70">{{ t('activity.pendingInvites') }}</p>
          <p class="font-semibold text-sidebar-foreground">3</p>
        </div>
      </div>
    </div>
  </aside>
</template>
