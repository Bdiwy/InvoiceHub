<script setup lang="ts">
import { onMounted, ref } from 'vue'
import { Laptop, Moon, Sun } from 'lucide-vue-next'
import { useTheme } from '@/composables/useTheme'
import { useAppI18n } from '@/composables/useAppI18n'
import type { Locale } from '@/lib/i18n/utils'
import Card from '@/components/ui/Card.vue'
import CardHeader from '@/components/ui/CardHeader.vue'
import CardTitle from '@/components/ui/CardTitle.vue'
import CardDescription from '@/components/ui/CardDescription.vue'
import CardContent from '@/components/ui/CardContent.vue'
import { cn } from '@/lib/utils'

const { locale, setLocale, t } = useAppI18n()
const { theme, setTheme } = useTheme()
const mounted = ref(false)

onMounted(() => {
  mounted.value = true
})

const languageOptions = [
  { code: 'en' as Locale, title: 'settings.appearance.englishTitle', sub: 'settings.appearance.englishSub' },
  { code: 'ar' as Locale, title: 'settings.appearance.arabicTitle', sub: 'settings.appearance.arabicSub' },
]

const themeOptions = [
  { id: 'light' as const, icon: Sun, title: 'theme.light', desc: 'theme.lightDesc' },
  { id: 'dark' as const, icon: Moon, title: 'theme.dark', desc: 'theme.darkDesc' },
  { id: 'system' as const, icon: Laptop, title: 'theme.system', desc: 'theme.systemDesc' },
]
</script>

<template>
  <Card class="border-border bg-card overflow-hidden shadow-sm">
    <CardHeader class="border-b border-border bg-muted/30 pb-4">
      <div class="flex items-center gap-2">
        <div class="flex h-10 w-10 items-center justify-center rounded-xl bg-primary/10 text-primary">
          <Sun class="h-5 w-5" />
        </div>
        <div>
          <CardTitle class="text-xl">{{ t('settings.appearance.cardTitle') }}</CardTitle>
          <CardDescription class="mt-1">{{ t('settings.appearance.cardDesc') }}</CardDescription>
        </div>
      </div>
    </CardHeader>
    <CardContent class="space-y-8 pt-6">
      <div>
        <h3 class="text-sm font-semibold text-foreground mb-1">{{ t('settings.appearance.languageTitle') }}</h3>
        <p class="text-xs text-muted-foreground mb-4">{{ t('settings.appearance.languageHint') }}</p>
        <div class="grid grid-cols-1 sm:grid-cols-2 gap-3">
          <button
            v-for="opt in languageOptions"
            :key="opt.code"
            type="button"
            :class="
              cn(
                'rounded-xl border-2 p-4 text-start transition-all hover:bg-muted/50',
                locale === opt.code ? 'border-primary bg-primary/5 shadow-sm' : 'border-border bg-background',
              )
            "
            @click="setLocale(opt.code)"
          >
            <p class="font-semibold text-foreground">{{ t(opt.title) }}</p>
            <p class="text-sm text-muted-foreground mt-1">{{ t(opt.sub) }}</p>
          </button>
        </div>
      </div>
      <div>
        <h3 class="text-sm font-semibold text-foreground mb-1">{{ t('settings.appearance.themeTitle') }}</h3>
        <p class="text-xs text-muted-foreground mb-4">{{ t('settings.appearance.themeHint') }}</p>
        <div class="grid grid-cols-1 sm:grid-cols-3 gap-3">
          <button
            v-for="{ id, icon: Icon, title, desc } in themeOptions"
            :key="id"
            type="button"
            :disabled="!mounted"
            :class="
              cn(
                'rounded-xl border-2 p-4 text-start transition-all hover:bg-muted/50 disabled:opacity-60',
                mounted && theme === id ? 'border-primary bg-primary/5 shadow-sm' : 'border-border bg-background',
              )
            "
            @click="setTheme(id)"
          >
            <component :is="Icon" class="h-6 w-6 text-primary mb-2" />
            <p class="font-semibold text-foreground">{{ t(title) }}</p>
            <p class="text-xs text-muted-foreground mt-1 leading-snug">{{ t(desc) }}</p>
          </button>
        </div>
      </div>
    </CardContent>
  </Card>
</template>
