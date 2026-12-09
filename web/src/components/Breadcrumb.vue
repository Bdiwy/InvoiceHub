<script setup lang="ts">
import { RouterLink } from 'vue-router'
import { ChevronRight } from 'lucide-vue-next'
import { cn } from '@/lib/utils'

export type BreadcrumbItem = {
  label: string
  href?: string
  active?: boolean
}

defineProps<{ items: BreadcrumbItem[]; class?: string }>()
</script>

<template>
  <nav :class="cn('mb-6', $props.class)">
    <ol class="flex flex-wrap items-center gap-1">
      <li v-for="(item, index) in items" :key="index" class="flex items-center gap-1">
        <RouterLink
          v-if="item.href && !item.active"
          :to="item.href"
          class="text-sm font-medium text-secondary hover:text-secondary/80 transition-colors"
        >
          {{ item.label }}
        </RouterLink>
        <span
          v-else
          :class="
            cn(
              'text-sm font-medium transition-colors',
              item.active ? 'text-foreground font-semibold' : 'text-muted-foreground',
            )
          "
        >
          {{ item.label }}
        </span>
        <ChevronRight v-if="index < items.length - 1" class="w-4 h-4 text-muted-foreground shrink-0 rtl:rotate-180" />
      </li>
    </ol>
  </nav>
</template>
