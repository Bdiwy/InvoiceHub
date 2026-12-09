<script setup lang="ts">
import { computed, ref } from 'vue'
import { useI18n } from 'vue-i18n'
import { Eye, EyeOff } from 'lucide-vue-next'
import { cn } from '@/lib/utils'
import Input from './ui/Input.vue'

interface Props {
  modelValue: string | number | boolean | null
  name: string
  icon?: any
  type?: 'text'| 'password'| 'email'| 'number'| 'date'| 'search'
  placeholder?: string
  error?: string
  required?: boolean
  class?: string
  field: string
  label?: string
}

const props = withDefaults(defineProps<Props>(), {
  type: 'text',
  placeholder: '',
  required: false,
})

type ModelValue = string | number | boolean | null

const emit = defineEmits<{
  (e: 'update:modelValue', value: ModelValue): void
}>()

const { t } = useI18n()

const showPassword = ref(false)

const inputType = computed(() => {
  if (props.type !== 'password')
    return props.type

  return showPassword.value ? 'text' : 'password'
})

const model = computed<ModelValue>({
  get: () => props.modelValue,
  set: value => emit('update:modelValue', value),
})
</script>

<template>
  <div class="flex flex-col gap-1.5 w-full">

    <label
      :for="name"
      class="text-sm font-medium text-foreground"
    >
      {{ t(`login.${name.toLowerCase()}`) }}
    </label>

    <div class="relative flex items-center">

      <component
        :is="icon"
        v-if="icon"
        class="absolute start-3 top-1/2 -translate-y-1/2 h-5 w-5 text-muted-foreground z-10"
      />

      <Input
        :id="name"
        v-model="model"
        :type="inputType"
        :placeholder="placeholder"
        :required="required"
        :class="cn(
          icon && 'ps-10',
          props.type === 'password' && 'pe-10',
          props.class
        )"
      />

      <button
        v-if="props.type === 'password'"
        type="button"
        class="absolute end-3 top-1/2 -translate-y-1/2 z-10"
        @click="showPassword = !showPassword"
      >
        <EyeOff
          v-if="showPassword"
          class="h-5 w-5 text-muted-foreground"
        />

        <Eye
          v-else
          class="h-5 w-5 text-muted-foreground"
        />
      </button>

    </div>

    <p 
      v-if="error" 
      class="text-xs font-medium text-destructive mt-0.5"
    >
      {{ error }}
    </p>

  </div>
</template>