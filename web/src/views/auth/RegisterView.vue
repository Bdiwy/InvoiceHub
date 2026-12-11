<script setup lang="ts">
import { ref } from 'vue'
import { useRouter, RouterLink } from 'vue-router'
import { useAppI18n } from '@/composables/useAppI18n'
import { ApiError } from '@/lib/api-client'
import { registerAccount, type AccountType } from '@/lib/api/auth'
import { isBackendApiConfigured } from '@/lib/env'
import Button from '@/components/ui/Button.vue'
import Input from '@/components/ui/Input.vue'
import Card from '@/components/ui/Card.vue'
import CardHeader from '@/components/ui/CardHeader.vue'
import CardTitle from '@/components/ui/CardTitle.vue'
import CardDescription from '@/components/ui/CardDescription.vue'
import CardContent from '@/components/ui/CardContent.vue'

const { t } = useAppI18n()
const router = useRouter()
const loading = ref(false)
const submitError = ref<string | null>(null)
const accountTypes: AccountType[] = ['Company', 'Individual', 'Office']
const formData = ref({ AccountType: 'Company' as AccountType, Username: '', PhoneNumber: '', Email: '', password: '', confirmPassword: '' })
const errors = ref<Record<string, string>>({})

function validateForm() {
  const next: Record<string, string> = {}
  if (!formData.value.Username.trim()) next.Username = t('register.errName')
  if (!formData.value.PhoneNumber.trim()) next.PhoneNumber = t('register.errPhone')
  if (!formData.value.Email.includes('@')) next.Email = t('register.errEmail')
  if (formData.value.password.length < 8) next.password = t('register.errPass')
  if (formData.value.password !== formData.value.confirmPassword) next.confirmPassword = t('register.errMatch')
  errors.value = next
  return Object.keys(next).length === 0
}

async function handleSubmit() {
  if (!validateForm()) return
  submitError.value = null
  errors.value = {}
  loading.value = true

  try {
    if (isBackendApiConfigured()) {
      // The API only creates the account (its success message is flashed); the user signs in next.
      await registerAccount({
        accountType: formData.value.AccountType,
        username: formData.value.Username.trim(),
        phoneNumber: formData.value.PhoneNumber.trim(),
        email: formData.value.Email.trim(),
        password: formData.value.password,
      })
      router.push({ name: 'login' })
    } else {
      await new Promise((r) => setTimeout(r, 1000))
      router.push('/dashboard')
    }
  } catch (err) {
    if (err instanceof ApiError) {
      const backendErrors = err.errors
      // 400 = validation, 409 = email / username / phone number already in use; both are keyed by field.
      if ((err.status === 400 || err.status === 409) && backendErrors) {
        const nextErrors: Record<string, string> = {}

        Object.keys(backendErrors).forEach((key) => {
          if (backendErrors[key] && backendErrors[key].length > 0) {
            const errorMessage = backendErrors[key][0]
            const lowerKey = key.toLowerCase()

            if (lowerKey === 'accounttype') {
              nextErrors.AccountType = errorMessage
            } else if (lowerKey === 'username' || lowerKey === 'fullname') {
              nextErrors.Username = errorMessage
            } else if (lowerKey === 'phonenumber' || lowerKey === 'company' || lowerKey === 'companyname') {
              nextErrors.PhoneNumber = errorMessage
            } else if (lowerKey === 'email' || lowerKey === 'emailaddress') {
              nextErrors.Email = errorMessage
            } else if (lowerKey === 'password') {
              nextErrors.password = errorMessage
            } else {
              nextErrors[key] = errorMessage
            }
          }
        })

        errors.value = nextErrors
      } else {
        submitError.value = err.status === 0 ? t('register.networkError') : err.message || t('register.apiError')
      }
    } else {
      submitError.value = t('register.networkError')
    }
  } finally {
    loading.value = false
  }
}
</script>

<template>
  <div class="w-full max-w-md">
    <Card :class="'border-border shadow-lg py-6'">
      <CardHeader class="space-y-2 text-center">
        <CardTitle class="text-2xl font-bold">{{ t('register.joinTitle') }}</CardTitle>
        <CardDescription>{{ t('register.joinDesc') }}</CardDescription>
      </CardHeader>
      <CardContent>
        <form class="space-y-4" @submit.prevent="handleSubmit">
          <p v-if="submitError" class="text-sm text-destructive">{{ submitError }}</p>
          <fieldset class="space-y-2">
            <legend class="text-sm font-medium">{{ t('register.accountType') }}</legend>
            <div class="grid grid-cols-3 gap-2">
              <label v-for="type in accountTypes" :key="type"
                class="flex cursor-pointer items-center justify-center rounded-md border px-3 py-2 text-sm transition-colors has-[:focus-visible]:ring-2 has-[:focus-visible]:ring-ring"
                :class="formData.AccountType === type ? 'border-primary bg-primary text-primary-foreground' : 'border-border bg-input hover:bg-muted'">
                <input v-model="formData.AccountType" type="radio" name="accountType" :value="type" class="sr-only" />
                {{ t(`register.accountType${type}`) }}
              </label>
            </div>
            <p v-if="errors.AccountType" class="text-xs text-destructive">{{ errors.AccountType }}</p>
          </fieldset>
          <div class="space-y-2">
            <label class="text-sm font-medium">{{ t('register.fullName') }}</label>
            <Input v-model="formData.Username" class="border-border bg-input" />
            <p v-if="errors.Username" class="text-xs text-destructive">{{ errors.Username }}</p>
          </div>
          <div class="space-y-2">
            <label class="text-sm font-medium">{{ t('register.phoneNumber') }}</label>
            <Input v-model="formData.PhoneNumber" class="border-border bg-input" />
            <p v-if="errors.PhoneNumber" class="text-xs text-destructive">{{ errors.PhoneNumber }}</p>
          </div>
          <div class="space-y-2">
            <label class="text-sm font-medium">{{ t('register.email') }}</label>
            <Input v-model="formData.Email" type="email" class="border-border bg-input" />
            <p v-if="errors.Email" class="text-xs text-destructive">{{ errors.Email }}</p>
          </div>
          <div class="space-y-2">
            <label class="text-sm font-medium">{{ t('register.password') }}</label>
            <Input v-model="formData.password" type="password" class="border-border bg-input" />
            <p v-if="errors.password" class="text-xs text-destructive">{{ errors.password }}</p>
          </div>
          <div class="space-y-2">
            <label class="text-sm font-medium">{{ t('register.confirmPassword') }}</label>
            <Input v-model="formData.confirmPassword" type="password" class="border-border bg-input" />
            <p v-if="errors.confirmPassword" class="text-xs text-destructive">{{ errors.confirmPassword }}</p>
          </div>
          <Button type="submit" :disabled="loading" class="w-full bg-primary">{{ loading ? t('register.creating') :
            t('register.create') }}</Button>
        </form>
        <p class="mt-6 text-center text-sm">
          {{ t('register.hasAccount') }} <RouterLink to="/login" class="font-semibold text-secondary">{{
            t('register.signIn') }}</RouterLink>
        </p>
      </CardContent>
    </Card>
  </div>
</template>
