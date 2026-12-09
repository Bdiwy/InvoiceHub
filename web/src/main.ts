import { createApp } from 'vue'
import App from './App.vue'
import router from './router'
import { i18n, setAppLocale } from './i18n'
import { initTheme } from './composables/useTheme'
import type { Locale } from './lib/i18n/utils'
import './assets/styles/globals.css'

initTheme()
setAppLocale(i18n.global.locale.value as Locale)

createApp(App).use(router).use(i18n).mount('#app')
