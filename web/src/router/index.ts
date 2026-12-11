import { logOut, tryRefreshToken } from '@/lib/api/auth'
import { clearTokens, getAccessToken } from '@/lib/auth-token'
import { showFlash } from '@/services/flashMessagesService'
import { createRouter, createWebHistory } from 'vue-router'
import { i18n } from '@/i18n'
let lastVisited: string | null = null
const router = createRouter({
  history: createWebHistory(import.meta.env.BASE_URL),
  routes: [
    { path: '/', name: 'home', component: () => import('@/views/HomeView.vue') },
    {
      path: '/login',
      name: 'login',
      component: () => import('@/views/auth/LoginView.vue'),
      meta: { layout: 'auth' },
    },
    {
      path: '/register',
      name: 'register',
      component: () => import('@/views/auth/RegisterView.vue'),
      meta: { layout: 'auth' },
    },
    {
      path: '/logout',
      name: 'logout',
      component: () => import('@/views/HomeView.vue'),
      meta: { layout: 'auth' },
      async beforeEnter() {
        // logOut clears the local tokens even when the server call fails.
        try {
          await logOut()
        } catch (error) {
          console.error('Logout request failed', error)
        }
        return { name: 'login' }
      },
    },
    {
      path: '/forgot-password',
      name: 'forgot-password',
      component: () => import('@/views/auth/ForgotPasswordView.vue'),
      meta: { layout: 'auth' },
    },
    {
      path: '/:pathMatch(.*)*',
      name: 'not-found',
      component: () => import('@/views/errors/NotFoundView.vue'),
    },
    {
      path: '/403',
      name: 'forbidden',
      component: () => import('@/views/errors/ForbiddenView.vue'),
      meta: { layout: 'authenticated' },
    },
    {
      path: '/dashboard',
      name: 'dashboard',
      component: () => import('@/views/DashboardView.vue'),
      meta: { layout: 'authenticated' },
    },
    {
      path: '/settings',
      name: 'settings',
      component: () => import('@/views/SettingsView.vue'),
      meta: { layout: 'authenticated' },
    },
    {
      path: '/settings/roles',
      name: 'settings-roles',
      component: () => import('@/views/SettingsRolesView.vue'),
      meta: { layout: 'authenticated' },
    },
  ],
})

router.beforeEach(async (to, from, next) =>  {
  const isAuthenticated = getAccessToken()
  if (to.meta.layout === 'authenticated' && !isAuthenticated) {
   const refreshedToken = await tryRefreshToken()
    
    if (refreshedToken) {
      return next()
    }

    clearTokens()
    if (from.name !== 'register' && from.name !== 'logout')
      showFlash(i18n.global.t('statusCode.loginRequired'), 'danger')
    
    return next({ name: 'login' })
  }

  if (to.meta.layout === 'auth' && isAuthenticated && to.name !== 'logout') 
      return next({ name: 'dashboard' }) 
  

  if (from.meta.layout === 'authenticated') {
    lastVisited = from.fullPath
  }

  next()
})

export function getLastVisited() {
  return lastVisited
}
export default router
