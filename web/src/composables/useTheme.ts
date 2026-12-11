import { computed, onMounted, ref, watch } from 'vue'

export type Theme = 'light' | 'dark' | 'system'

const STORAGE_KEY = 'portal-panel-theme'
const theme = ref<Theme>('system')
const resolved = ref<'light' | 'dark'>('light')
let initialized = false

function systemPreference(): 'light' | 'dark' {
  return window.matchMedia('(prefers-color-scheme: dark)').matches ? 'dark' : 'light'
}

function applyTheme(value: Theme) {
  const next = value === 'system' ? systemPreference() : value
  resolved.value = next
  document.documentElement.classList.toggle('dark', next === 'dark')
}

export function initTheme() {
  if (initialized) return
  initialized = true
  try {
    const stored = localStorage.getItem(STORAGE_KEY) as Theme | null
    if (stored === 'light' || stored === 'dark' || stored === 'system') {
      theme.value = stored
    }
  } catch {
    /* ignore */
  }
  applyTheme(theme.value)
  window.matchMedia('(prefers-color-scheme: dark)').addEventListener('change', () => {
    if (theme.value === 'system') applyTheme('system')
  })
}

export function useTheme() {
  onMounted(() => initTheme())

  watch(theme, (value) => {
    applyTheme(value)
    try {
      localStorage.setItem(STORAGE_KEY, value)
    } catch {
      /* ignore */
    }
  })

  return {
    theme,
    resolved: computed(() => resolved.value),
    setTheme: (value: Theme) => {
      theme.value = value
    },
  }
}
