// 枚举集中放这里：后端是数字，前端要中文名/图标/颜色。改一处全站生效。
export const CATEGORIES = [
  { value: 1, label: '食品', icon: '🥛', tint: 'bg-orange-100 dark:bg-orange-500/15' },
  { value: 2, label: '药品', icon: '💊', tint: 'bg-sky-100 dark:bg-sky-500/15' },
  { value: 3, label: '护肤品', icon: '🧴', tint: 'bg-pink-100 dark:bg-pink-500/15' },
  { value: 4, label: '日用品', icon: '🧻', tint: 'bg-violet-100 dark:bg-violet-500/15' },
  { value: 5, label: '其他', icon: '📦', tint: 'bg-slate-100 dark:bg-slate-500/15' },
]
export const categoryOf = (v) => CATEGORIES.find((c) => c.value === v) ?? CATEGORIES[4]

export const UsageStatus = { InUse: 0, Finished: 1, Discarded: 2 }

// ExpiryState: 0 已过期, 1 即将过期, 2 正常
export const EXPIRY = {
  0: { label: '已过期', cls: 'bg-red-100 text-red-700 dark:bg-red-500/15 dark:text-red-300' },
  1: { label: '即将过期', cls: 'bg-amber-100 text-amber-700 dark:bg-amber-500/15 dark:text-amber-300' },
  2: { label: '正常', cls: 'bg-emerald-100 text-emerald-700 dark:bg-emerald-500/15 dark:text-emerald-300' },
}

export function daysText(d) {
  if (d < 0) return `已过期 ${-d} 天`
  if (d === 0) return '今天到期'
  return `还剩 ${d} 天`
}
