<script setup lang="ts">
import { ref } from 'vue'
import { ChevronUp, Download, Share2, HelpCircle, MessageSquare, Settings } from 'lucide-vue-next'
import Button from '@/components/ui/Button.vue'
import { cn } from '@/lib/utils'
import { useAppI18n } from '@/composables/useAppI18n'

const { t } = useAppI18n()
const expanded = ref(false)

const actions = [
  { icon: Download, labelKey: 'footerBar.export' as const, color: 'text-blue-500' },
  { icon: Share2, labelKey: 'footerBar.share' as const, color: 'text-green-500' },
  { icon: MessageSquare, labelKey: 'footerBar.support' as const, color: 'text-purple-500' },
  { icon: HelpCircle, labelKey: 'footerBar.help' as const, color: 'text-yellow-500' },
]
</script>

<template>
  <footer
    :class="
      cn(
        'border-t border-sidebar-border bg-sidebar transition-all duration-300 shrink-0',
        expanded ? 'max-h-none overflow-y-auto' : 'h-[60px]',
      )
    "
  >
    <div class="w-full px-4 sm:px-6">
      <div v-if="expanded" class="py-6 space-y-4">
        <div>
          <h3 class="text-sm font-semibold text-sidebar-foreground mb-3">{{ t('footerBar.quickActions') }}</h3>
          <div class="grid grid-cols-2 md:grid-cols-4 gap-3">
            <Button
              v-for="(action, idx) in actions"
              :key="idx"
              variant="outline"
              class="flex items-center gap-2 w-full justify-start border-sidebar-border hover:bg-sidebar-primary/20 text-sidebar-foreground"
            >
              <component :is="action.icon" :class="cn('w-4 h-4', action.color)" />
              <span class="text-sm">{{ t(action.labelKey) }}</span>
            </Button>
          </div>
        </div>
        <div class="grid grid-cols-2 md:grid-cols-4 gap-4 py-4 border-t border-sidebar-border">
          <div>
            <p class="text-xs text-sidebar-foreground/70">{{ t('footerBar.apiVersion') }}</p>
            <p class="text-sm font-medium text-sidebar-foreground">v2.1.0</p>
          </div>
          <div>
            <p class="text-xs text-sidebar-foreground/70">{{ t('footerBar.lastSync') }}</p>
            <p class="text-sm font-medium text-sidebar-foreground">{{ t('footerBar.justNow') }}</p>
          </div>
          <div>
            <p class="text-xs text-sidebar-foreground/70">{{ t('footerBar.status') }}</p>
            <p class="text-sm font-medium text-emerald-600 dark:text-green-400">{{ t('footerBar.online') }}</p>
          </div>
          <div>
            <p class="text-xs text-sidebar-foreground/70">{{ t('footerBar.storageUsed') }}</p>
            <p class="text-sm font-medium text-sidebar-foreground">245 MB / 1 GB</p>
          </div>
        </div>
        <div class="flex flex-wrap gap-4 py-4 border-t border-sidebar-border text-xs">
          <a href="#" class="text-sidebar-foreground/70 hover:text-sidebar-foreground transition-colors">{{ t('footerBar.documentation') }}</a>
          <a href="#" class="text-sidebar-foreground/70 hover:text-sidebar-foreground transition-colors">{{ t('footerBar.apiDocs') }}</a>
          <a href="#" class="text-sidebar-foreground/70 hover:text-sidebar-foreground transition-colors">{{ t('footerBar.statusPage') }}</a>
          <a href="#" class="text-sidebar-foreground/70 hover:text-sidebar-foreground transition-colors">{{ t('footer.terms') }}</a>
          <a href="#" class="text-sidebar-foreground/70 hover:text-sidebar-foreground transition-colors">{{ t('footer.privacy') }}</a>
        </div>
      </div>

      <div class="flex items-center justify-between h-[60px] px-2 gap-2">
        <div class="flex items-center gap-3 flex-1 min-w-0">
          <span class="text-xs text-sidebar-foreground/70 truncate">
            {{ t('footerBar.footerStatusLine') }}
            <span class="text-emerald-600 dark:text-green-400 font-medium">{{ t('footerBar.online') }}</span>
          </span>
        </div>
        <div class="flex items-center gap-2 shrink-0">
          <template v-if="!expanded">
            <button type="button" class="p-2 hover:bg-sidebar-primary/20 rounded-md transition-colors" :title="t('footerBar.settingsTitle')">
              <Settings class="w-4 h-4 text-sidebar-foreground/70" />
            </button>
            <button type="button" class="p-2 hover:bg-sidebar-primary/20 rounded-md transition-colors" :title="t('footerBar.helpTitle')">
              <HelpCircle class="w-4 h-4 text-sidebar-foreground/70" />
            </button>
          </template>
          <button
            type="button"
            class="p-2 hover:bg-sidebar-primary/20 rounded-md transition-colors"
            :aria-label="expanded ? t('footerBar.collapseFooter') : t('footerBar.expandFooter')"
            @click="expanded = !expanded"
          >
            <ChevronUp :class="cn('w-4 h-4 text-sidebar-foreground/70 transition-transform', expanded && 'rotate-180')" />
          </button>
        </div>
      </div>
    </div>
  </footer>
</template>
