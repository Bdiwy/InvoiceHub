<script setup lang="ts">
import { ref } from 'vue'
import { useRouter, RouterLink } from 'vue-router'
import { Mail, Lock} from 'lucide-vue-next'
import { useAppI18n } from '@/composables/useAppI18n'
import { loginWithPassword } from '@/lib/api/auth'
import { isBackendApiConfigured } from '@/lib/env'
import Button from '@/components/ui/Button.vue'
import CardHeader from '@/components/ui/CardHeader.vue'
import CardTitle from '@/components/ui/CardTitle.vue'
import CardDescription from '@/components/ui/CardDescription.vue'
import CardContent from '@/components/ui/CardContent.vue'
import { useFormErrors } from '@/composables/useFormErrors'
import FormInput from '@/components/FormInput.vue'

const { t } = useAppI18n()
const router = useRouter()
const loading = ref(false)
const formErrors = useFormErrors()
const formData = ref({ email: '', password: '' })

async function handleSubmit() {
  loading.value = true
  formErrors.clear()
  try {
    if (isBackendApiConfigured()) {
      await loginWithPassword({
        email: formData.value.email.trim(),
        password: formData.value.password,
      })
    } else {
      await new Promise((r) => setTimeout(r, 1000))
    }
    router.push('/dashboard')
  } catch (err) {
    
    formErrors.set(err)
  } finally {
    loading.value = false
  }
}
</script>

<template>
  <div class="w-full max-w-md">
    <div
      class="border-border rounded-t-lg shadow-lg pb-5 bg-gradient-to-br from-blue-100 to-indigo-100 dark:from-slate-900 dark:to-slate-800">
      <CardHeader
        class="space-y-2 text-center p-6 bg-gradient-to-r from-[#004b96] to-  [#003d5c] text-white rounded-t-lg px-6 py-6">
        <div class="flex justify-center mb-4">
          <img src="/logo2.png" class="w-16 h-16" alt="">

        </div>
        <CardTitle class="text-2xl font-bold text-white">{{ t('common.brand') }}</CardTitle>
        <CardDescription class="text-blue-100">{{ t('login.subtitle') }}</CardDescription>
      </CardHeader>
      <CardContent class="pt-4">
        <form class="space-y-6" @submit.prevent="handleSubmit">
          <p v-if="formErrors.hasHeaderMessage.value"
            class="rounded-md border border-destructive/50 bg-destructive/10 px-3 py-2 text-sm text-destructive">{{
              formErrors.summary }}</p>
           <FormInput
                v-model="formData.email"
                field="Email"
                name="Email"
                type="email"
                :icon="Mail"
                :error="formErrors.get('Email')"
            />
          <FormInput
              v-model="formData.password"
              name="Password"
              field="Password"
              type="password"
              :icon="Lock"
              :error="formErrors.get('Password')"
          />
          <div class="flex items-center justify-between text-sm">
            <label class="flex items-center gap-2 text-foreground">
              <input type="checkbox" class="w-4 h-4 rounded border-border" />
              {{ t('login.remember') }}
            </label>
            <RouterLink to="/forgot-password" class="text-secondary hover:text-primary">{{ t('login.forgot') }}
            </RouterLink>
          </div>
          <Button type="submit" :disabled="loading"
            class="w-full bg-gradient-to-r from-[#004b96] to-[#003d5c] hover:from-[#003d5c] hover:to-[#002a42] text-white font-semibold h-10">
            {{ loading ? t('login.signingIn') : t('login.signIn') }}
          </Button>
          <div v-if="!isBackendApiConfigured()"
            class="p-3 bg-blue-100 dark:bg-blue-900/20 rounded-md border border-blue-200 dark:border-blue-800">
            <p class="text-xs font-semibold text-[#004b96] mb-2">{{ t('login.demoTitle') }}</p>
            <p class="text-xs text-slate-600 dark:text-slate-300">{{ t('login.demoEmail') }}</p>
            <p class="text-xs text-slate-600 dark:text-slate-300">{{ t('login.demoPass') }}</p>
          </div>
        </form>
        <p class="mt-6 text-center text-sm text-muted-foreground">
          {{ t('login.noAccount') }}
          <RouterLink to="/register" class="text-[#004b96] hover:text-[#003d5c] font-semibold">{{ t('login.signUp') }}
          </RouterLink>
        </p>
      </CardContent>
    </div>
  </div>
</template>
