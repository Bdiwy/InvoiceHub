<script setup lang="ts">
import { computed, inject } from 'vue'
import { cn } from '@/lib/utils'

const props = defineProps<{ value: string; class?: string }>()
const tabs = inject<{ active: { value: string } }>('tabs')!
const visible = computed(() => tabs.active.value === props.value)
</script>

<template>
  <div v-show="visible" data-slot="tabs-content" :class="cn('flex-1 outline-none', props.class)">
    <slot />
  </div>
</template>
