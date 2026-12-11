import { readonly, ref } from 'vue'

export type FlashMessageType =
  | 'success'
  | 'danger'
  | 'warning'
  | 'info'

export interface FlashMessage {
  message: string
  type: FlashMessageType
  duration: number
}

const flash = ref<FlashMessage | null>(null)

export function showFlash(
  message: string,
  type: FlashMessageType = 'info',
  duration = 3000,
) {
  flash.value = {
    message,
    type,
    duration,
  }
}

export function hideFlash() {
  flash.value = null
}

export function useFlashState() {
  return readonly(flash)
}

export function typeFromStatus(status: number): FlashMessageType {
  if (status >= 500) return 'danger'
  if (status === 403) return 'warning'
  if (status === 404) return 'warning'
  if (status === 422) return 'warning'
  if (status >= 400) return 'danger'

  return 'success'
}