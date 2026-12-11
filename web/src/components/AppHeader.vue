<script setup lang="ts">
import { ref } from 'vue'
import { RouterLink } from 'vue-router'
import { Search, Bell, Settings, LogOut, Menu } from 'lucide-vue-next'
import ThemeToggle from '@/components/ThemeToggle.vue'
import { useAppI18n } from '@/composables/useAppI18n'
import { getUserDetails } from '@/lib/auth-token'

defineEmits<{ sidebarToggle: [] }>()

const { t } = useAppI18n()
const showUserMenu = ref(false)
const userInitial = (getUserDetails()?.username as string | undefined)?.charAt(0).toUpperCase() || 'U'
</script>

<template>
  <header class="sticky top-0 z-40 bg-sidebar border-b border-sidebar-border">
    <div class="flex h-16 items-center gap-4 px-4 sm:px-6">
      <button
        type="button"
        class="flex md:hidden items-center justify-center w-10 h-10 rounded hover:bg-sidebar-accent text-sidebar-foreground"
        :aria-label="t('header.toggleSidebar')"
        @click="$emit('sidebarToggle')"
      >
        <Menu class="w-5 h-5" />
      </button>

      <RouterLink to="/" class="flex items-center gap-2 font-bold text-lg shrink-0">
        <img class="w-6 h-6" src="/logo2.png" alt="">
        <span class="hidden sm:inline text-sidebar-foreground">{{ t('common.brand') }}</span>
      </RouterLink>

      <div
        class="flex-1 max-w-md hidden sm:flex items-center gap-2 rounded-full border border-sidebar-border bg-muted px-4 py-2 shadow-soft hover:shadow-md transition-shadow"
      >
        <Search class="w-4 h-4 text-sidebar-foreground/70 shrink-0" />
        <input
          type="text"
          :placeholder="t('header.searchPlaceholder')"
          class="flex-1 bg-transparent text-sm outline-none placeholder:text-sidebar-foreground/70 text-sidebar-foreground"
        />
      </div>

      <div class="flex items-center gap-3 ms-auto">
        <ThemeToggle trigger-class-name="text-sidebar-foreground hover:bg-sidebar-accent" />
        <button type="button" class="relative p-2 hover:bg-sidebar-accent rounded-md transition-colors text-sidebar-foreground">
          <Bell class="w-5 h-5" />
          <span class="absolute top-1 end-1 w-2 h-2 bg-accent rounded-full" />
        </button>

        <div class="relative">
          <button
            type="button"
            class="flex items-center gap-2 px-3 py-2 rounded-md hover:bg-sidebar-accent transition-colors"
            @click="showUserMenu = !showUserMenu"
          >
            <div
              class="w-8 h-8 rounded-full bg-gradient-to-br from-primary to-secondary flex items-center justify-center text-primary-foreground text-sm font-bold"
            >
              {{ userInitial }}
            </div>
            <span class="hidden sm:inline text-sm text-sidebar-foreground">{{ t('header.account') }}</span>
          </button>
          <div
            v-if="showUserMenu"
            class="absolute end-0 mt-2 w-48 bg-popover text-popover-foreground border border-border rounded-md shadow-lg"
          >
            <RouterLink
              to="/settings"
              class="flex items-center gap-2 px-4 py-2 text-sm text-foreground hover:bg-muted"
              @click="showUserMenu = false"
            >
              <Settings class="w-4 h-4" />
              {{ t('header.settings') }}
            </RouterLink>
            
            <RouterLink
              to="/logout"
              class="flex items-center gap-2 px-4 py-2 text-sm text-foreground hover:bg-muted"
              @click="showUserMenu = false"
            >
              <LogOut class="w-4 h-4" />
              {{ t('header.logout') }}
            </RouterLink>
          </div>
        </div>
      </div>
    </div>
  </header>
</template>
