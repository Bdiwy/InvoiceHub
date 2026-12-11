<script setup>
import { useAppI18n } from '@/composables/useAppI18n'

const { t } = useAppI18n()
</script>

<template>
  <div class="error-page">
    <h1>🔍 404</h1>
    <p>{{ t('page_not_found') }}</p>
    <router-link to="/" class="btn">{{t("return_home")}}</router-link>
  </div>
</template>


<style scoped>
.error-page {
  display: flex;
  flex-direction: column;
  align-items: center;
  justify-content: center;
  height: 100vh;
  text-align: center;
  background: linear-gradient(135deg, #3a3e74, #0f0870);
  color: #fff;
}
h1 {
  font-size: 6rem;
  margin: 0;
}
p {
  font-size: 1.5rem;
  margin: 1rem 0;
}
.btn {
  color: #fff;
  padding: 0.8rem 1.5rem;
  border-radius: 8px;
  text-decoration: none;
  font-weight: bold;
  transition: 0.3s;
}
.btn:hover {
  background: #272664;
}
</style>
