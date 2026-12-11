<script setup lang="ts">
import { useAppI18n } from '@/composables/useAppI18n'

const { t } = useAppI18n()
const currentYear = new Date().getFullYear()
</script>

<template>
  <footer class="border-t border-sidebar-border bg-sidebar mt-12">
    <div class="max-w-7xl mx-auto px-4 sm:px-6 py-8 sm:py-12">
      <div class="grid grid-cols-1 sm:grid-cols-2 lg:grid-cols-4 gap-8">
        <div>
          <h3 class="font-bold text-lg text-foreground mb-4">{{ t('common.brand') }}</h3>
          <p class="text-sm text-muted-foreground">{{ t('footer.tagline') }}</p>
        </div>
        <div>
          <h4 class="font-semibold text-foreground mb-4">{{ t('footer.product') }}</h4>
          <ul class="space-y-2 text-sm">
            <li><a href="#" class="text-muted-foreground hover:text-foreground">{{ t('footer.features') }}</a></li>
            <li><a href="#" class="text-muted-foreground hover:text-foreground">{{ t('footer.pricing') }}</a></li>
            <li><a href="#" class="text-muted-foreground hover:text-foreground">{{ t('footer.security') }}</a></li>
          </ul>
        </div>
        <div>
          <h4 class="font-semibold text-foreground mb-4">{{ t('footer.company') }}</h4>
          <ul class="space-y-2 text-sm">
            <li><a href="#" class="text-muted-foreground hover:text-foreground">{{ t('footer.about') }}</a></li>
            <li><a href="#" class="text-muted-foreground hover:text-foreground">{{ t('footer.blog') }}</a></li>
            <li><a href="#" class="text-muted-foreground hover:text-foreground">{{ t('footer.contact') }}</a></li>
          </ul>
        </div>
        <div>
          <h4 class="font-semibold text-foreground mb-4">{{ t('footer.legal') }}</h4>
          <ul class="space-y-2 text-sm">
            <li><a href="#" class="text-muted-foreground hover:text-foreground">{{ t('footer.privacy') }}</a></li>
            <li><a href="#" class="text-muted-foreground hover:text-foreground">{{ t('footer.terms') }}</a></li>
          </ul>
        </div>
      </div>
      <div class="mt-8 pt-8 border-t border-border flex flex-col sm:flex-row justify-between items-center text-sm text-muted-foreground gap-4">
        <p>&copy; {{ currentYear }} {{ t('common.brand') }}. {{ t('common.allRightsReserved') }}</p>
        <div class="flex gap-6">
          <a href="#" class="hover:text-foreground">{{ t('footer.twitter') }}</a>
          <a href="#" class="hover:text-foreground">{{ t('footer.linkedin') }}</a>
          <a href="#" class="hover:text-foreground">{{ t('footer.github') }}</a>
        </div>
      </div>
    </div>
  </footer>
</template>
