<script setup>
import { ref } from 'vue'
import { api, setAuth } from '../api'

const dark = defineModel('dark')
const mode = ref('login') // login | register
const form = ref({ username: '', password: '' })
const error = ref('')
const loading = ref(false)

async function submit() {
  error.value = ''
  loading.value = true
  try {
    const r = await (mode.value === 'login' ? api.login : api.register)(form.value)
    setAuth(r.token, r.username)
  } catch (e) {
    error.value = e.message
  } finally {
    loading.value = false
  }
}
</script>

<template>
  <div class="relative flex min-h-screen items-center justify-center overflow-hidden p-4">
    <div class="pointer-events-none absolute -top-32 -left-32 h-96 w-96 rounded-full bg-brand-500/20 blur-3xl"></div>
    <div class="pointer-events-none absolute -right-32 -bottom-32 h-96 w-96 rounded-full bg-sky-400/20 blur-3xl"></div>
    <button class="btn-ghost absolute top-4 right-4" @click="dark = !dark">{{ dark ? '☀️' : '🌙' }}</button>

    <div class="relative w-full max-w-sm rounded-3xl bg-white/80 p-8 shadow-xl shadow-slate-200/60 ring-1 ring-slate-200/70 backdrop-blur dark:bg-slate-900/80 dark:shadow-none dark:ring-slate-800">
      <div class="mb-6 text-center">
        <div class="mx-auto mb-3 flex h-14 w-14 items-center justify-center rounded-2xl bg-brand-500 text-2xl shadow-lg shadow-brand-500/30">🌿</div>
        <h1 class="text-2xl font-bold">FreshTrack</h1>
        <p class="mt-1 text-sm text-slate-500">生活物品与临期管家</p>
      </div>

      <div class="mb-5 grid grid-cols-2 rounded-xl bg-slate-100 p-1 text-sm dark:bg-slate-800">
        <button v-for="m in [['login', '登录'], ['register', '注册']]" :key="m[0]"
          class="rounded-lg py-2 font-medium transition"
          :class="mode === m[0] ? 'bg-white shadow-sm dark:bg-slate-700' : 'text-slate-500'"
          @click="mode = m[0]; error = ''">{{ m[1] }}</button>
      </div>

      <form class="space-y-3" @submit.prevent="submit">
        <input v-model="form.username" class="input" placeholder="用户名" autocomplete="username" required />
        <input v-model="form.password" type="password" class="input" placeholder="密码" required
          :autocomplete="mode === 'login' ? 'current-password' : 'new-password'" />
        <p v-if="error" class="rounded-lg bg-red-50 px-3 py-2 text-sm text-red-600 dark:bg-red-500/10 dark:text-red-300">{{ error }}</p>
        <button class="btn-primary w-full" :disabled="loading">
          {{ loading ? '请稍候…' : mode === 'login' ? '登录' : '注册并登录' }}
        </button>
      </form>
    </div>
  </div>
</template>
