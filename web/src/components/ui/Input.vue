<script setup lang="ts">
import { cn } from '@/lib/utils'

// Two root nodes (input + error text): forward attributes and listeners (maxlength, readonly, @keydown…) to the input.
defineOptions({ inheritAttrs: false })

const props = defineProps<{
  modelValue?: string | number | boolean | null
  type?: string
  class?: string
  placeholder?: string
  id?: string
  name?: string
  required?: boolean
  min?: string | number
  step?: string | number
  defaultValue?: string | number
  error?: string
}>()
type ModelValue = string | number | boolean | null
const emit = defineEmits<{
  'update:modelValue': [value: ModelValue]
}>()
function onInput(event: Event) {
  const target = event.target as HTMLInputElement
  const type = props.type ?? 'text'

  switch (type) {
    case 'number':
      emit('update:modelValue', Number(target.value))
      break

    case 'checkbox':
      emit('update:modelValue', target.checked)
      break

    default:
      emit('update:modelValue', target.value)
      break
  }
}
</script>

<template>
  <input
    :id="id"
    :name="name"
    :type="type ?? 'text'"
    :placeholder="placeholder"
    :required="required"
    :min="min"
    :step="step"
    v-bind="$attrs"
    data-slot="input"
    :value="modelValue ?? defaultValue"
    :class="
      cn(
        'file:text-foreground placeholder:text-muted-foreground selection:bg-primary selection:text-primary-foreground dark:bg-input/30 border-input h-9 w-full min-w-0 rounded-md border bg-transparent px-3 py-1 text-base shadow-xs transition-[color,box-shadow] outline-none file:inline-flex file:h-7 file:border-0 file:bg-transparent file:text-sm file:font-medium disabled:pointer-events-none disabled:cursor-not-allowed disabled:opacity-50 md:text-sm',
        'focus-visible:border-ring focus-visible:ring-ring/50 focus-visible:ring-[3px]',
        'aria-invalid:ring-destructive/20 dark:aria-invalid:ring-destructive/40 aria-invalid:border-destructive',
        props.class,
      )
    "
    @input="onInput"
  />
   <p
    v-if="error"
    class="text-sm text-red-500"
  >
    {{ error }}
  </p>
</template>
