<script setup lang="ts">
import { RouterLink } from 'vue-router'
import { ArrowRight, CheckCircle2, Zap, Shield, BarChart3, Clock } from 'lucide-vue-next'
import AppFooter from '@/components/AppFooter.vue'
import ThemeToggle from '@/components/ThemeToggle.vue'
import Button from '@/components/ui/Button.vue'
import { useAppI18n } from '@/composables/useAppI18n'
import { cn } from '@/lib/utils'
import { getAccessToken } from '@/lib/auth-token'

const { t } = useAppI18n()

const features = [
  { icon: Zap, titleKey: 'home.f1Title', descKey: 'home.f1Desc' },
  { icon: Clock, titleKey: 'home.f2Title', descKey: 'home.f2Desc' },
  { icon: BarChart3, titleKey: 'home.f3Title', descKey: 'home.f3Desc' },
  { icon: Shield, titleKey: 'home.f4Title', descKey: 'home.f4Desc' },
  { icon: CheckCircle2, titleKey: 'home.f5Title', descKey: 'home.f5Desc' },
  { icon: ArrowRight, titleKey: 'home.f6Title', descKey: 'home.f6Desc' },
]
</script>

<template>
  <div class="landing-scroll">
    <div class="relative flex min-h-[100dvh] flex-col bg-gradient-to-b from-slate-50 via-[#f0f5fc] to-background dark:from-[#0a0f18] dark:via-[#0d1520] dark:to-background">
      <div class="pointer-events-none absolute inset-0 overflow-hidden" aria-hidden>
        <div class="landing-hero-blob -left-24 -top-24 h-[min(28rem,80vw)] w-[min(28rem,80vw)] bg-[#3b82f6]/35 dark:bg-[#2563eb]/20" style="animation-delay: 0s" />
        <div class="landing-hero-blob right-[-20%] top-1/3 h-[min(22rem,70vw)] w-[min(22rem,70vw)] bg-[#6366f1]/25 dark:bg-[#6366f1]/15" style="animation-delay: -7s" />
        <div class="landing-hero-blob bottom-0 left-1/3 h-64 w-64 bg-[#0ea5e9]/20 dark:bg-[#0ea5e9]/10" style="animation-delay: -12s" />
        <div class="absolute inset-0 bg-[linear-gradient(to_bottom,transparent_0%,var(--background)_95%)] dark:bg-[linear-gradient(to_bottom,transparent_0%,#0a0f18_95%)]" />
      </div>

      <header class="sticky top-0 z-50 border-b border-white/10 bg-[#0f1419]/80 shadow-sm backdrop-blur-xl dark:border-white/5 dark:bg-[#0a0d14]/85">
        <nav class="mx-auto flex max-w-7xl items-center justify-between px-4 py-3.5 sm:px-6 sm:py-4">
          <RouterLink to="/" class="group flex items-center gap-2.5 text-lg font-bold">
            <span class="relative flex h-9 w-9 items-center justify-center rounded-xl bg-white/10 shadow-inner ring-1 ring-white/10 transition-transform duration-500 group-hover:scale-105">
              <svg class="h-6 w-6" viewBox="0 0 200 240" xmlns="http://www.w3.org/2000/svg">
                <path d="M 100 20 C 140 60 160 110 160 150 C 160 190 130 220 100 220 C 70 220 40 190 40 150 C 40 110 60 60 100 20 Z" fill="#e0e7ff" />
                <text x="100" y="85" font-size="50" font-weight="bold" fill="#FF9500" text-anchor="middle">P</text>
              </svg>
            </span>
            <span class="text-white">{{ t('common.brand') }}</span>
          </RouterLink>
          <div  v-if="!getAccessToken()" class="flex items-center gap-2 sm:gap-4">
            <ThemeToggle trigger-class-name="text-white hover:bg-white/10" />
            <RouterLink to="/login" class="rounded-lg px-3 py-2 text-sm text-white/90 transition-colors hover:bg-white/10 hover:text-white">{{ t('home.signIn') }}</RouterLink>
            <RouterLink to="/register">
              <Button class="rounded-xl bg-gradient-to-r from-[#0b6bcb] to-[#004b96] px-5 shadow-lg shadow-blue-900/25">{{ t('home.getStarted') }}</Button>
            </RouterLink>
          </div>
          <div  v-else class="flex items-center gap-2 sm:gap-4">
            <ThemeToggle trigger-class-name="text-white hover:bg-white/10" />
            <RouterLink to="/dashboard" class="rounded-lg px-3 py-2 text-sm text-white/90 transition-colors hover:bg-white/10 hover:text-white">{{ t('home.backToDashboard') }}</RouterLink>
            <RouterLink to="/logout" class="rounded-lg px-3 py-2 text-sm text-white/90 transition-colors hover:bg-white/10 hover:text-white">{{ t('header.logout') }}</RouterLink>
          </div>
        </nav>
      </header>

      <section class="relative z-10 mx-auto w-full max-w-7xl flex-1 px-4 pb-16 pt-12 text-center sm:px-6 sm:pb-24 sm:pt-16 md:pt-20">
        <div class="mx-auto mb-14 max-w-4xl space-y-8 sm:mb-20">
          <div class="landing-fade-up inline-flex items-center gap-2 rounded-full border border-[#0066cc]/20 bg-white/60 px-4 py-1.5 text-xs font-medium text-[#004b96] shadow-sm backdrop-blur-sm dark:border-blue-400/20 dark:bg-white/5 dark:text-blue-300" style="animation-delay: 80ms">
            <span class="relative flex h-2 w-2"><span class="absolute inline-flex h-full w-full animate-ping rounded-full bg-[#0066cc] opacity-40" /><span class="relative inline-flex h-2 w-2 rounded-full bg-[#0066cc]" /></span>
            {{ t('common.brand') }}
          </div>
          <h1 class="landing-fade-up text-balance text-4xl font-bold leading-[1.1] tracking-tight text-foreground sm:text-5xl md:text-6xl" style="animation-delay: 140ms">
            {{ t('home.heroLine1') }}
            <span class="bg-gradient-to-r from-[#0066cc] via-[#004b96] to-[#003d5c] bg-clip-text text-transparent">{{ t('home.heroHighlight') }}</span>
          </h1>
          <p class="landing-fade-up mx-auto max-w-2xl text-pretty text-lg leading-relaxed text-muted-foreground sm:text-xl" style="animation-delay: 220ms">{{ t('home.heroSub') }}</p>
          <div class="landing-fade-up flex flex-col items-center justify-center gap-4 sm:flex-row sm:gap-5" style="animation-delay: 300ms">
            <RouterLink to="/register" class="group">
              <Button size="lg" class="h-12 min-w-[200px] rounded-2xl bg-gradient-to-r from-[#0b6bcb] to-[#004b96] px-8 text-base font-semibold shadow-xl">
                {{ t('home.startTrial') }}
                <ArrowRight class="ms-2 inline h-5 w-5 transition-transform duration-300 group-hover:translate-x-1 rtl:rotate-180" />
              </Button>
            </RouterLink>
            <RouterLink to="/login">
              <Button size="lg" variant="outline" class="h-12 min-w-[160px] rounded-2xl border-2 border-[#004b96]/30 bg-white/50 backdrop-blur-sm">{{ t('home.signIn') }}</Button>
            </RouterLink>
          </div>
        </div>
        <div class="landing-fade-up relative mx-auto max-w-5xl" style="animation-delay: 420ms">
          <div class="landing-shimmer-border absolute -inset-px rounded-[1.75rem] opacity-60 dark:opacity-40" />
          <div class="relative overflow-hidden rounded-3xl border border-white/60 bg-white/70 p-1 shadow-2xl shadow-blue-900/10 ring-1 ring-black/5 backdrop-blur-xl dark:border-white/10 dark:bg-slate-900/60">
            <div class="rounded-2xl bg-gradient-to-br from-slate-50 to-indigo-50/80 p-8 dark:from-slate-800/50 dark:to-indigo-950/40 sm:p-12">
              <div class="landing-preview-float mx-auto flex aspect-video max-h-[420px] items-center justify-center rounded-2xl bg-gradient-to-br from-[#004b96]/15 via-blue-100/50 to-indigo-100/60 shadow-inner">
                <div class="text-center">
                  <p class="bg-gradient-to-r from-[#004b96] to-[#003d5c] bg-clip-text text-lg font-semibold text-transparent">{{ t('home.dashboardPreview') }}</p>
                </div>
              </div>
            </div>
          </div>
        </div>
      </section>

      <section class="relative z-10 border-t border-[#0066cc]/10 bg-gradient-to-b from-white/90 to-[#f4f8fc] py-20 dark:border-white/5 dark:from-slate-950/90 dark:to-[#0c1220]">
        <div class="mx-auto max-w-7xl px-4 sm:px-6">
          <div class="mb-14 text-center sm:mb-16">
            <h2 class="landing-fade-up mb-4 text-3xl font-bold tracking-tight sm:text-4xl">
              <span class="bg-gradient-to-r from-[#0066cc] to-[#003d5c] bg-clip-text text-transparent">{{ t('home.featuresTitle') }}</span>
            </h2>
            <p class="landing-fade-up mx-auto max-w-2xl text-lg text-muted-foreground">{{ t('home.featuresSub') }}</p>
          </div>
          <div class="grid grid-cols-1 gap-6 md:grid-cols-2 lg:grid-cols-3 lg:gap-8">
            <div
              v-for="(feature, i) in features"
              :key="feature.titleKey"
              :class="cn('landing-fade-up landing-card-lift group rounded-2xl border border-blue-200/60 bg-white/80 p-6 shadow-sm dark:border-blue-900/40 dark:bg-slate-900/50')"
              :style="{ animationDelay: `${240 + i * 85}ms` }"
            >
              <div class="mb-4 inline-flex rounded-xl bg-gradient-to-br from-[#004b96]/10 to-indigo-500/10 p-3 ring-1 ring-[#0066cc]/10">
                <component :is="feature.icon" class="h-7 w-7 text-[#0066cc] dark:text-blue-400" />
              </div>
              <h3 class="mb-2 text-lg font-bold text-foreground">{{ t(feature.titleKey) }}</h3>
              <p class="text-sm leading-relaxed text-muted-foreground sm:text-base">{{ t(feature.descKey) }}</p>
            </div>
          </div>
        </div>
      </section>

      <section class="relative z-10 overflow-hidden py-20">
        <div class="absolute inset-0 bg-gradient-to-br from-[#004b96] via-[#0a4d8c] to-[#022a4a]" />
        <div class="landing-fade-up relative mx-auto max-w-4xl px-4 text-center sm:px-6">
          <h2 class="mb-4 text-3xl font-bold text-white sm:text-4xl">{{ t('home.ctaTitle') }}</h2>
          <p class="mb-10 text-lg text-blue-100/95">{{ t('home.ctaSub') }}</p>
          <RouterLink to="/register">
            <Button size="lg" class="h-14 rounded-2xl bg-gradient-to-r from-amber-500 to-orange-500 px-10 text-base font-semibold text-white shadow-xl">
              {{ t('home.ctaButton') }}
              <ArrowRight class="ms-2 inline h-5 w-5" />
            </Button>
          </RouterLink>
        </div>
      </section>

      <div class="relative z-10 bg-background"><AppFooter /></div>
    </div>
  </div>
</template>
