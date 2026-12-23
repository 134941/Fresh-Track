<script setup>
import { ref } from 'vue'
import { api } from '../api'
import { CATEGORIES } from '../constants'

const props = defineProps({ item: Object }) // 有 item = 编辑，没有 = 新增
const emit = defineEmits(['close', 'saved'])

const today = new Date().toISOString().slice(0, 10)
const form = ref({
  name: props.item?.name ?? '',
  category: props.item?.category ?? 1,
  location: props.item?.location ?? '',
  quantity: props.item?.quantity ?? 1,
  unit: props.item?.unit ?? '个',
  expireDate: props.item?.expireDate ?? today,
  notifyDaysBefore: props.item?.notifyDaysBefore ?? 7,
  notes: props.item?.notes ?? '',
})
const error = ref('')
const saving = ref(false)

async function save() {
  error.value = ''
  saving.value = true
  try {
    const body = { ...form.value, quantity: +form.value.quantity, notifyDaysBefore: +form.value.notifyDaysBefore }
    props.item ? await api.update(props.item.id, body) : await api.create(body)
    emit('saved')
  } catch (e) {
    error.value = e.message
  } finally {
    saving.value = false
  }
}
</script>

<template>
  <!-- 手机：贴底抽屉；电脑（sm 以上）：居中弹窗 -->
  <div class="fixed inset-0 z-50 flex items-end justify-center bg-slate-900/50 backdrop-blur-sm sm:items-center sm:p-4" @click.self="$emit('close')">
    <form class="max-h-[92vh] w-full overflow-y-auto rounded-t-3xl bg-white p-6 shadow-2xl sm:max-w-lg sm:rounded-3xl dark:bg-slate-900" @submit.prevent="save">
      <h2 class="mb-4 text-lg font-bold">{{ item ? '编辑物品' : '添加物品' }}</h2>

      <div class="space-y-3">
        <input v-model="form.name" class="input" placeholder="物品名称（如：纯牛奶）" required maxlength="100" />

        <div class="flex flex-wrap gap-2">
          <button v-for="c in CATEGORIES" :key="c.value" type="button"
            class="rounded-full px-3 py-1.5 text-sm ring-1 transition"
            :class="form.category === c.value ? 'bg-brand-500 text-white ring-brand-500' : 'ring-slate-200 dark:ring-slate-700'"
            @click="form.category = c.value">{{ c.icon }} {{ c.label }}</button>
        </div>

        <div class="grid grid-cols-2 gap-3">
          <label class="text-xs text-slate-500">过期日期
            <input v-model="form.expireDate" type="date" class="input mt-1" required /></label>
          <label class="text-xs text-slate-500">提前预警（天）
            <input v-model="form.notifyDaysBefore" type="number" min="0" max="365" class="input mt-1" /></label>
          <label class="text-xs text-slate-500">数量
            <input v-model="form.quantity" type="number" min="1" max="9999" class="input mt-1" /></label>
          <label class="text-xs text-slate-500">单位
            <input v-model="form.unit" class="input mt-1" maxlength="20" required /></label>
        </div>

        <input v-model="form.location" class="input" placeholder="存放位置（如：冰箱冷藏）" maxlength="50" />
        <textarea v-model="form.notes" class="input" rows="2" placeholder="备注（可选）" maxlength="500"></textarea>

        <p v-if="error" class="rounded-lg bg-red-50 px-3 py-2 text-sm text-red-600 dark:bg-red-500/10 dark:text-red-300">{{ error }}</p>
      </div>

      <div class="mt-5 flex justify-end gap-2">
        <button type="button" class="btn-ghost" @click="$emit('close')">取消</button>
        <button class="btn-primary" :disabled="saving">{{ saving ? '保存中…' : '保存' }}</button>
      </div>
    </form>
  </div>
</template>
