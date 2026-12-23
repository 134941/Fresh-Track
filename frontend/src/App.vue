<script setup>
import { ref, watchEffect } from 'vue'
import { auth } from './api'
import LoginView from './views/LoginView.vue'
import DashboardView from './views/DashboardView.vue'

// 深色模式：跟随系统，用户手动切换后记住
const dark = ref(
  localStorage.getItem('ft_dark') !== null
    ? localStorage.getItem('ft_dark') === '1'
    : window.matchMedia('(prefers-color-scheme: dark)').matches,
)
watchEffect(() => {
  document.documentElement.classList.toggle('dark', dark.value)
  localStorage.setItem('ft_dark', dark.value ? '1' : '0')
})
</script>

<template>
  <DashboardView v-if="auth.token" v-model:dark="dark" />
  <LoginView v-else v-model:dark="dark" />
</template>
