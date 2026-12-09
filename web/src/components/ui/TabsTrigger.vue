<script setup lang="ts">
import { computed, inject } from 'vue'
import { cn } from '@/lib/utils'

const props = defineProps<{ value: string; class?: string }>()
const tabs = inject<{ active: { value: string }; setActive: (v: string) => void }>('tabs')!

const isActive = computed(() => tabs.active.value === props.value)
</script>

<template>
  <button
    type="button"
    data-slot="tabs-trigger"
    :data-state="isActive ? 'active' : 'inactive'"
    :class="
      cn(
        'data-[state=active]:bg-background dark:data-[state=active]:text-foreground focus-visible:border-ring focus-visible:ring-ring/50 text-foreground dark:text-muted-foreground inline-flex h-[calc(100%-1px)] flex-1 items-center justify-center gap-1.5 rounded-md border border-transparent px-2 py-1 text-sm font-medium whitespace-nowrap transition-[color,box-shadow] focus-visible:ring-[3px] disabled:pointer-events-none disabled:opacity-50 data-[state=active]:shadow-sm',
        props.class,
      )
    "
    @click="tabs.setActive(value)"
  >
    <slot />
  </button>
</template>
