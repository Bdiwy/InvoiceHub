<script setup lang="ts">
import { onMounted, ref } from 'vue'
import { Laptop, Moon, Sun } from 'lucide-vue-next'
import { useTheme, type Theme } from '@/composables/useTheme'
import { useAppI18n } from '@/composables/useAppI18n'
import Button from '@/components/ui/Button.vue'
import { cn } from '@/lib/utils'

defineProps<{ triggerClassName?: string }>()

const { setTheme } = useTheme()
const { t } = useAppI18n()
const mounted = ref(false)
const open = ref(false)

onMounted(() => {
  mounted.value = true
})

function pick(value: Theme) {
  setTheme(value)
  open.value = false
}
</script>

<template>
  <div class="relative">
    <Button
      variant="ghost"
      size="icon"
      :class="cn('relative h-9 w-9', triggerClassName)"
      :aria-label="t('themeToggle.aria')"
      :disabled="!mounted"
      @click="open = !open"
    >
      <Sun class="h-5 w-5 scale-100 rotate-0 transition-all dark:scale-0 dark:-rotate-90" />
      <Moon class="absolute h-5 w-5 scale-0 rotate-90 transition-all dark:scale-100 dark:rotate-0" />
    </Button>
    <div
      v-if="open"
      class="absolute end-0 mt-2 min-w-[10rem] rounded-md border border-border bg-popover p-1 shadow-lg z-50"
    >
      <button
        v-for="opt in (['light', 'dark', 'system'] as Theme[])"
        :key="opt"
        type="button"
        class="flex w-full items-center gap-2 rounded-sm px-2 py-1.5 text-sm hover:bg-muted"
        @click="pick(opt)"
      >
        <Sun v-if="opt === 'light'" class="me-2 h-4 w-4" />
        <Moon v-else-if="opt === 'dark'" class="me-2 h-4 w-4" />
        <Laptop v-else class="me-2 h-4 w-4" />
        {{ t(`theme.${opt}`) }}
      </button>
    </div>
  </div>
</template>
