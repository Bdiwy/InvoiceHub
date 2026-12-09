<script setup lang="ts">
import { computed, onMounted, ref } from 'vue'

type FlashMessageType = 'success' | 'danger' | 'warning' | 'info'

interface Props {
  message?: string
  type?: FlashMessageType
  duration?: number
}

const props = withDefaults(defineProps<Props>(), {
  message: 'Something went wrong!',
  type: 'danger',
  duration: 3000,
})

const emit = defineEmits<{
  (e: 'close'): void
}>()

const visible = ref(true)

function close() {
  visible.value = false
  emit('close')
}

onMounted(() => {
  if (props.duration > 0) {
    setTimeout(close, props.duration)
  }
})

const classes = computed(() => {
  const variants = {
    success:
      'bg-green-100 border-green-300 text-green-800 dark:bg-green-900 dark:border-green-700 dark:text-green-100',

    danger:
      'bg-red-100 border-red-300 text-red-800 dark:bg-red-900 dark:border-red-700 dark:text-red-100',

    warning:
      'bg-yellow-100 border-yellow-300 text-yellow-800 dark:bg-yellow-900 dark:border-yellow-700 dark:text-yellow-100',

    info:
      'bg-blue-100 border-blue-300 text-blue-800 dark:bg-blue-900 dark:border-blue-700 dark:text-blue-100',
  }

  return [
    'flex',
    'items-center',
    'justify-between',
    'gap-3',
    'rounded-sm',
    'border',
    'px-4',
    'py-3',
    'shadow-sm',
    'transition-all',
    variants[props.type],
  ]
})
</script>

<template>
  <Transition
    enter-active-class="transition duration-200"
    enter-from-class="opacity-0 translate-y-2"
    enter-to-class="opacity-100 translate-y-0"
    leave-active-class="transition duration-200"
    leave-from-class="opacity-100 translate-y-0"
    leave-to-class="opacity-0 translate-y-2"
  >
    <div v-if="visible" :class="classes">
      <span class="flex-1">
        {{ props.message }}
      </span>

      <button
        type="button"
        class="text-xl leading-none opacity-70 hover:opacity-100 transition-opacity"
        aria-label="Close"
        @click="close"
      >
        &times;
      </button>
    </div>
  </Transition>
</template>