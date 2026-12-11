<script setup lang="ts">
import { ref } from 'vue'
import AppHeader from '@/components/AppHeader.vue'
import SidebarNav from '@/components/SidebarNav.vue'
import LeftSidebar from '@/components/LeftSidebar.vue'
import RightSidebar from '@/components/RightSidebar.vue'
import FooterBar from '@/components/FooterBar.vue'
import SectionLoadingSpinner from '@/components/SectionLoadingSpinner.vue'
import {useSectionSpinner} from '@/services/LoadingSpinnerService'
const spinner = useSectionSpinner()

const mainSidebarOpen = ref(false)
const leftSidebarOpen = ref(true)
const rightSidebarOpen = ref(true)
</script>

<template>
  <div class="h-screen w-screen overflow-hidden flex flex-col bg-background">
    <AppHeader @sidebar-toggle="mainSidebarOpen = !mainSidebarOpen" />
    <div class="flex flex-1 overflow-hidden gap-3 p-3 bg-background">
      <LeftSidebar :open="leftSidebarOpen" @toggle="leftSidebarOpen = !leftSidebarOpen" />
      <div
        class="relative flex-1 flex flex-col overflow-hidden rounded-2xl border border-border bg-card shadow-sm dark:border-transparent dark:bg-[#0c161fc2] dark:shadow-none"
      >
        <div class="flex md:hidden">
          <SidebarNav :open="mainSidebarOpen" @close="mainSidebarOpen = false" />
        </div>
        <SectionLoadingSpinner v-if="spinner"/>  
        <main class="flex-1 overflow-y-auto overflow-x-hidden scrollbar-hide">
          <div class="w-full px-4 sm:px-6 py-6">
            <slot />
          </div>
        </main>
      </div>
      <RightSidebar :open="rightSidebarOpen" @toggle="rightSidebarOpen = !rightSidebarOpen" />
    </div>
    <FooterBar />
  </div>
</template>

