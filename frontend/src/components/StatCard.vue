<script setup>
defineProps({ label: String, value: Number, icon: String, tone: String, active: Boolean })
</script>

<template>
  <button
    class="flex flex-1 items-center gap-3 rounded-2xl bg-white p-4 text-left ring-1 transition hover:-translate-y-0.5 hover:shadow-md dark:bg-slate-900"
    :class="active ? 'ring-2 ring-brand-500' : 'ring-slate-200 dark:ring-slate-800'">
    <span class="flex h-11 w-11 shrink-0 items-center justify-center rounded-xl text-xl" :class="tone">{{ icon }}</span>
    <span>
      <span class="block text-2xl leading-none font-bold">{{ value ?? '–' }}</span>
      <span class="mt-1 block text-xs text-slate-500">{{ label }}</span>
    </span>
  </button>
</template>
