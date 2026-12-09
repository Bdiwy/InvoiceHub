<script setup lang="ts">
import { ref } from 'vue'
import { RouterLink } from 'vue-router'
import Breadcrumb from '@/components/Breadcrumb.vue'
import AppearanceSection from '@/components/settings/AppearanceSection.vue'
import Tabs from '@/components/ui/Tabs.vue'
import TabsList from '@/components/ui/TabsList.vue'
import TabsTrigger from '@/components/ui/TabsTrigger.vue'
import TabsContent from '@/components/ui/TabsContent.vue'
import Card from '@/components/ui/Card.vue'
import CardHeader from '@/components/ui/CardHeader.vue'
import CardTitle from '@/components/ui/CardTitle.vue'
import CardDescription from '@/components/ui/CardDescription.vue'
import CardContent from '@/components/ui/CardContent.vue'
import Input from '@/components/ui/Input.vue'
import Button from '@/components/ui/Button.vue'
import { useAppI18n } from '@/composables/useAppI18n'
import { getUserDetails } from '@/lib/auth-token'

const { t } = useAppI18n()
const tab = ref('appearance')
const user = getUserDetails() as { username?: string; email?: string } | null
</script>

<template>
  <div class="space-y-6 max-w-4xl">
    <Breadcrumb :items="[{ label: t('common.dashboard'), href: '/dashboard' }, { label: t('settings.breadcrumb'), active: true }]" />
    <div>
      <h1 class="text-3xl font-bold">{{ t('settings.title') }}</h1>
      <p class="text-muted-foreground mt-2">{{ t('settings.subtitle') }}</p>
    </div>
    <Tabs v-model="tab" class="w-full gap-6">
      <TabsList class="flex h-auto w-full flex-wrap justify-start gap-1 bg-muted/60 p-1 rounded-xl">
        <TabsTrigger value="appearance">{{ t('settings.tabs.appearance') }}</TabsTrigger>
        <TabsTrigger value="profile">{{ t('settings.tabs.profile') }}</TabsTrigger>
        <TabsTrigger value="team">{{ t('settings.tabs.team') }}</TabsTrigger>
      </TabsList>
      <TabsContent value="appearance"><AppearanceSection /></TabsContent>
      <TabsContent value="profile">
        <Card>
          <CardHeader><CardTitle>{{ t('settings.profile.title') }}</CardTitle><CardDescription>{{ t('settings.profile.desc') }}</CardDescription></CardHeader>
          <CardContent class="space-y-4">
            <Input :model-value="user?.username ?? ''" readonly />
            <Input :model-value="user?.email ?? ''" type="email" readonly />
            <p class="text-xs text-muted-foreground">{{ t('settings.profileReadonly') }}</p>
          </CardContent>
        </Card>
      </TabsContent>
      <TabsContent value="team">
        <Card>
          <CardHeader>
            <CardTitle>{{ t('settings.team.title') }}</CardTitle>
            <CardDescription>{{ t('settings.team.desc') }}</CardDescription>
          </CardHeader>
          <CardContent class="flex flex-wrap gap-2">
            <RouterLink to="/settings/roles"><Button variant="outline">{{ t('settings.team.manageRoles') }}</Button></RouterLink>
          </CardContent>
        </Card>
      </TabsContent>
    </Tabs>
  </div>
</template>
