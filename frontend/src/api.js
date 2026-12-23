import { reactive } from 'vue'

const BASE = 'http://localhost:5044/api'

// 登录状态：reactive 对象，所有组件共享；token 存 localStorage，刷新页面不掉线
export const auth = reactive({
  token: localStorage.getItem('ft_token') || '',
  username: localStorage.getItem('ft_user') || '',
})

export function setAuth(token = '', username = '') {
  auth.token = token
  auth.username = username
  token ? localStorage.setItem('ft_token', token) : localStorage.removeItem('ft_token')
  username ? localStorage.setItem('ft_user', username) : localStorage.removeItem('ft_user')
}

// 统一请求：自动带 JWT；401 自动登出；把后端 ProblemDetails / 校验错误转成可读文字
async function request(path, { method = 'GET', body } = {}) {
  const res = await fetch(BASE + path, {
    method,
    headers: {
      ...(body ? { 'Content-Type': 'application/json' } : {}),
      ...(auth.token ? { Authorization: `Bearer ${auth.token}` } : {}),
    },
    body: body ? JSON.stringify(body) : undefined,
  })
  if (res.status === 204) return null
  const data = await res.json().catch(() => null)
  if (!res.ok) {
    if (res.status === 401 && auth.token) setAuth()
    if (res.status === 429) throw new Error('尝试次数过多，请稍后再试')
    const errs = data?.errors ? Object.values(data.errors).flat().join('；') : ''
    throw new Error(errs || data?.detail || data?.title || `请求失败（${res.status}）`)
  }
  return data
}

export const api = {
  login: (b) => request('/auth/login', { method: 'POST', body: b }),
  register: (b) => request('/auth/register', { method: 'POST', body: b }),
  summary: () => request('/items/summary'),
  list: (q) => request('/items?' + new URLSearchParams(q)),
  create: (b) => request('/items', { method: 'POST', body: b }),
  update: (id, b) => request(`/items/${id}`, { method: 'PUT', body: b }),
  setStatus: (id, usageStatus) =>
    request(`/items/${id}/usage-status`, { method: 'PATCH', body: { usageStatus } }),
  remove: (id) => request(`/items/${id}`, { method: 'DELETE' }),
}
