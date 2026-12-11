<template>
  <div class="flex flex-col min-h-screen">
    <div class="flex flex-1 items-center justify-center p-4">
      <slot />
    </div>
    <AppFooter />
  </div>
</template>

<script setup lang="ts">
import AppFooter from '@/components/AppFooter.vue'
</script>
