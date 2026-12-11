<script setup lang="ts">
import { provide, ref, watch } from 'vue'

const props = withDefaults(
  defineProps<{ modelValue?: string; defaultValue?: string; class?: string }>(),
  { defaultValue: '' },
)

const emit = defineEmits<{ 'update:modelValue': [value: string] }>()

const active = ref(props.modelValue ?? props.defaultValue)

watch(
  () => props.modelValue,
  (v) => {
    if (v !== undefined) active.value = v
  },
)

function setActive(value: string) {
  active.value = value
  emit('update:modelValue', value)
}

provide('tabs', { active, setActive })
</script>

<template>
  <div data-slot="tabs" :class="['flex flex-col gap-2', props.class]">
    <slot />
  </div>
</template>
