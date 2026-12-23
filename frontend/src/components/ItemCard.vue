<script setup>
import { categoryOf, EXPIRY, daysText, UsageStatus } from '../constants'

defineProps({ item: Object })
defineEmits(['edit', 'status', 'remove'])
</script>

<template>
  <div class="group rounded-2xl bg-white p-4 ring-1 ring-slate-200 transition hover:shadow-lg hover:shadow-slate-200/70 dark:bg-slate-900 dark:ring-slate-800 dark:hover:shadow-none">
    <div class="flex items-start gap-3">
      <span class="flex h-12 w-12 shrink-0 items-center justify-center rounded-xl text-2xl" :class="categoryOf(item.category).tint">
        {{ categoryOf(item.category).icon }}
      </span>
      <div class="min-w-0 flex-1">
        <h3 class="truncate font-semibold">{{ item.name }}</h3>
        <p class="truncate text-xs text-slate-500">
          {{ categoryOf(item.category).label }}<template v-if="item.location"> · {{ item.location }}</template>
          · {{ item.quantity }}{{ item.unit }}
        </p>
      </div>
      <span class="shrink-0 rounded-full px-2.5 py-1 text-xs font-medium" :class="EXPIRY[item.expiryState].cls">
        {{ daysText(item.daysRemaining) }}
      </span>
    </div>

    <p class="mt-3 text-xs text-slate-400">到期日 {{ item.expireDate }}</p>
    <p v-if="item.notes" class="mt-1 line-clamp-2 text-xs text-slate-500">{{ item.notes }}</p>

    <div class="mt-3 flex gap-1 border-t border-slate-100 pt-3 text-xs dark:border-slate-800">
      <template v-if="item.usageStatus === UsageStatus.InUse">
        <button class="btn-ghost !px-2.5 !py-1.5 !text-xs" @click="$emit('status', UsageStatus.Finished)">✅ 已用完</button>
        <button class="btn-ghost !px-2.5 !py-1.5 !text-xs" @click="$emit('status', UsageStatus.Discarded)">🗑 丢弃</button>
      </template>
      <button v-else class="btn-ghost !px-2.5 !py-1.5 !text-xs" @click="$emit('status', UsageStatus.InUse)">↩️ 恢复使用</button>
      <span class="flex-1"></span>
      <button class="btn-ghost !px-2.5 !py-1.5 !text-xs" @click="$emit('edit')">编辑</button>
      <button class="btn-ghost !px-2.5 !py-1.5 !text-xs text-red-500" @click="$emit('remove')">删除</button>
    </div>
  </div>
</template>
