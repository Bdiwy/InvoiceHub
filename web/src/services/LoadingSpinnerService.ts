import { getAccessToken } from '@/lib/auth-token'
import { readonly, ref } from 'vue'


export interface FullScreenSpinner {
  duration: number
}
export interface SmallSpinner {
  duration: number
}

const fullScreenSpinner = ref<FullScreenSpinner | null>(null)

const sectionSpinner = ref<SmallSpinner | null>(null)

export function showSpinner(
  duration = 10000,
) {
  const isAuthenticated = getAccessToken();
  if(isAuthenticated)
  {
    sectionSpinner.value = {
      duration,
    }
  }else{

    fullScreenSpinner.value = {
      duration,
    }
  }
  
}

export function hideSpinners() {
  fullScreenSpinner.value = null
  sectionSpinner.value = null
}
export function hideFullScreenSpinner() {
  fullScreenSpinner.value = null
}
export function hideSectionSpinner() {
  sectionSpinner.value = null
}

export function useFullScreenSpinner() {
  return readonly(fullScreenSpinner)
}

export function useSectionSpinner() {
  return readonly(sectionSpinner)
}