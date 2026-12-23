<script setup>
import { ref, reactive, watch, onMounted, computed } from 'vue'
import { api, auth, setAuth } from '../api'
import { CATEGORIES, UsageStatus } from '../constants'
import StatCard from '../components/StatCard.vue'
import ItemCard from '../components/ItemCard.vue'
import ItemFormModal from '../components/ItemFormModal.vue'

const dark = defineModel('dark')

const summary = ref(null)
const items = ref([])
const total = ref(0)
const loading = ref(false)
const error = ref('')
const editing = ref(null) // null 关闭；{} 新增；item 编辑
const showForm = ref(false)

// 筛选条件：expiryState 为空串表示不限
const filter = reactive({ keyword: '', category: '', expiryState: '', tab: 'inuse', page: 1 })
const pageSize = 12
const pages = computed(() => Math.max(1, Math.ceil(total.value / pageSize)))

async function load() {
  loading.value = true
  error.value = ''
  try {
    const q = { page: filter.page, pageSize }
    if (filter.keyword.trim()) q.keyword = filter.keyword.trim()
    if (filter.category) q.category = filter.category
    if (filter.expiryState !== '') q.expiryState = filter.expiryState
    // 使用中 / 历史（已用完+已丢弃）
    if (filter.tab === 'inuse') q.usageStatus = UsageStatus.InUse
    else q.includeAllUsageStatuses = true
    const [list, sum] = await Promise.all([api.list(q), api.summary()])
    items.value = filter.tab === 'inuse' ? list.items : list.items.filter((i) => i.usageStatus !== UsageStatus.InUse)
    total.value = list.totalCount
    summary.value = sum
  } catch (e) {
    error.value = e.message
  } finally {
    loading.value = false
  }
}

// 条件变化回到第 1 页；关键词做简单防抖
let timer
watch(() => [filter.category, filter.expiryState, filter.tab], () => { filter.page = 1; load() })
watch(() => filter.keyword, () => { clearTimeout(timer); timer = setTimeout(() => { filter.page = 1; load() }, 300) })
watch(() => filter.page, load)
onMounted(load)

function openForm(item = null) { editing.value = item; showForm.value = true }
async function onSaved() { showForm.value = false; await load() }
async function changeStatus(item, s) { await act(() => api.setStatus(item.id, s)) }
async function remove(item) {
  if (confirm(`确定删除「${item.name}」吗？`)) await act(() => api.remove(item.id))
}
async function act(fn) {
  try { await fn(); await load() } catch (e) { error.value = e.message }
}
function pickState(v) { filter.tab = 'inuse'; filter.expiryState = filter.expiryState === v ? '' : v }
</script>

<template>
  <header class="sticky top-0 z-30 border-b border-slate-200/70 bg-slate-50/80 backdrop-blur dark:border-slate-800 dark:bg-slate-950/80">
    <div class="mx-auto flex max-w-6xl items-center gap-3 px-4 py-3">
      <span class="flex h-9 w-9 items-center justify-center rounded-xl bg-brand-500 text-lg">🌿</span>
      <span class="text-lg font-bold">FreshTrack</span>
      <span class="flex-1"></span>
      <span class="hidden text-sm text-slate-500 sm:inline">👋 {{ auth.username }}</span>
      <button class="btn-ghost !px-3" @click="dark = !dark">{{ dark ? '☀️' : '🌙' }}</button>
      <button class="btn-ghost" @click="setAuth()">退出</button>
    </div>
  </header>

  <main class="mx-auto max-w-6xl space-y-5 px-4 py-5 pb-28">
    <!-- 统计看板：点击可直接筛选 -->
    <section class="grid grid-cols-3 gap-3">
      <StatCard label="在用物品" icon="📦" tone="bg-brand-100 dark:bg-brand-500/15" :value="summary?.totalInUse"
        :active="filter.tab === 'inuse' && filter.expiryState === ''" @click="filter.tab = 'inuse'; filter.expiryState = ''" />
      <StatCard label="即将过期" icon="⏰" tone="bg-amber-100 dark:bg-amber-500/15" :value="summary?.expiringSoonCount"
        :active="filter.expiryState === 1" @click="pickState(1)" />
      <StatCard label="已过期" icon="⚠️" tone="bg-red-100 dark:bg-red-500/15" :value="summary?.expiredCount"
        :active="filter.expiryState === 0" @click="pickState(0)" />
    </section>

    <!-- 搜索 + 标签 -->
    <section class="space-y-3">
      <div class="flex gap-2">
        <input v-model="filter.keyword" class="input" placeholder="🔍 搜索名称、位置、备注…" />
        <button class="btn-primary hidden shrink-0 sm:inline-flex" @click="openForm()">＋ 添加物品</button>
      </div>
      <div class="flex items-center gap-2 overflow-x-auto pb-1">
        <div class="mr-2 flex shrink-0 rounded-xl bg-slate-200/70 p-1 text-sm dark:bg-slate-800">
          <button v-for="t in [['inuse', '使用中'], ['history', '历史']]" :key="t[0]"
            class="rounded-lg px-3 py-1 transition" :class="filter.tab === t[0] ? 'bg-white shadow-sm dark:bg-slate-700' : 'text-slate-500'"
            @click="filter.tab = t[0]">{{ t[1] }}</button>
        </div>
        <button class="shrink-0 rounded-full px-3 py-1.5 text-sm ring-1 transition"
          :class="filter.category === '' ? 'bg-slate-800 text-white ring-slate-800 dark:bg-slate-100 dark:text-slate-900' : 'ring-slate-200 dark:ring-slate-700'"
          @click="filter.category = ''">全部</button>
        <button v-for="c in CATEGORIES" :key="c.value" class="shrink-0 rounded-full px-3 py-1.5 text-sm ring-1 transition"
          :class="filter.category === c.value ? 'bg-slate-800 text-white ring-slate-800 dark:bg-slate-100 dark:text-slate-900' : 'ring-slate-200 dark:ring-slate-700'"
          @click="filter.category = filter.category === c.value ? '' : c.value">{{ c.icon }} {{ c.label }}</button>
      </div>
    </section>

    <p v-if="error" class="rounded-xl bg-red-50 px-4 py-3 text-sm text-red-600 dark:bg-red-500/10 dark:text-red-300">{{ error }}</p>

    <!-- 物品网格：手机1列 / 平板2列 / 电脑3列 -->
    <section v-if="items.length" class="grid gap-4 sm:grid-cols-2 lg:grid-cols-3" :class="{ 'opacity-60': loading }">
      <ItemCard v-for="it in items" :key="it.id" :item="it"
        @edit="openForm(it)" @status="changeStatus(it, $event)" @remove="remove(it)" />
    </section>
    <div v-else-if="!loading" class="py-20 text-center text-slate-400">
      <div class="mb-2 text-5xl">🫙</div>
      <p>这里空空的，点击「＋」添加第一件物品吧</p>
    </div>

    <nav v-if="pages > 1" class="flex items-center justify-center gap-3 text-sm">
      <button class="btn-ghost" :disabled="filter.page <= 1" @click="filter.page--">上一页</button>
      <span class="text-slate-500">{{ filter.page }} / {{ pages }}</span>
      <button class="btn-ghost" :disabled="filter.page >= pages" @click="filter.page++">下一页</button>
    </nav>
  </main>

  <!-- 手机悬浮按钮 -->
  <button class="fixed right-5 bottom-6 z-40 flex h-14 w-14 items-center justify-center rounded-full bg-brand-500 text-3xl text-white shadow-xl shadow-brand-500/40 transition active:scale-90 sm:hidden"
    @click="openForm()">＋</button>

  <ItemFormModal v-if="showForm" :item="editing" @close="showForm = false" @saved="onSaved" />
</template>
