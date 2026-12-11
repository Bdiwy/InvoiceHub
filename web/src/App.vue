<script setup lang="ts">
import { computed } from 'vue'
import { RouterView, useRoute } from 'vue-router'
import AuthLayout from '@/layouts/AuthLayout.vue'
import AuthenticatedLayout from '@/layouts/AuthenticatedLayout.vue'
import FlashMessage from '@/components/FlashMessage.vue'
import {useFlashState,hideFlash} from '@/services/flashMessagesService'
import FullScreenLoadingSpinner from '@/components/FullScreenLoadingSpinner.vue'
import {useFullScreenSpinner} from '@/services/LoadingSpinnerService'

const flash = useFlashState()
const spinner = useFullScreenSpinner()

const route = useRoute()

const layout = computed(() => {
  if (route.meta.layout === 'auth') return AuthLayout
  if (route.meta.layout === 'authenticated') return AuthenticatedLayout
  return null
})
</script>

<template>
<div
    class="fixed top-5 right-5 z-50 w-96 max-w-[calc(100vw-2rem)]"
>
    <FlashMessage
        v-if="flash"
        :message="flash.message"
        :type="flash.type"
        :duration="flash.duration"
        @close="hideFlash"
    />
    <FullScreenLoadingSpinner  v-show="spinner"/>
</div>

  <component :is="layout" v-if="layout">
    <RouterView />
  </component>
  <RouterView v-else />
</template>
