<script setup lang="ts">
import { useAppI18n } from '@/composables/useAppI18n'
import Breadcrumb from '@/components/Breadcrumb.vue'
const { t } = useAppI18n()
</script>
<template>
  <div class="space-y-6">
    <Breadcrumb :items="[{ label: t('common.dashboard'), href: '/dashboard' }, { label: 'Forgot Password', active: true }]" />
    <h1 class="text-3xl font-bold">Forgot Password</h1>
    <p class="text-muted-foreground">Same layout as React version.</p>
  </div>
</template>
