<script setup lang="ts">
import { useAppI18n } from '@/composables/useAppI18n'

const { t } = useAppI18n()

const props = defineProps<{
  label: string
  for?: string
}>()
</script>

<template>
  <div class="space-y-2">
    <label :for="props.for" class="text-sm font-medium text-foreground">
      {{ t(props.label) }}
    </label>
    <slot />
  </div>
</template>
