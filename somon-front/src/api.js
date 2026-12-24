export function getToken() {
  return localStorage.getItem('token')
}

export function setToken(token) {
  if (token) localStorage.setItem('token', token)
  else localStorage.removeItem('token')
}

export function getVersion() {
  return localStorage.getItem('version') || '1'
}

export function setVersion(version) {
  localStorage.setItem('version', version)
}

// данные пользователя из JWT
export function getUser() {
  const token = getToken()
  if (!token) return null
  try {
    const base64 = token.split('.')[1].replace(/-/g, '+').replace(/_/g, '/')
    const bytes = Uint8Array.from(atob(base64), c => c.charCodeAt(0))
    const data = JSON.parse(new TextDecoder().decode(bytes))
    if (data.exp * 1000 < Date.now()) return null
    const roles = [].concat(data['http://schemas.microsoft.com/ws/2008/06/identity/claims/role'] || [])
    return {
      email: data['http://schemas.xmlsoap.org/ws/2005/05/identity/claims/emailaddress'],
      roles,
      isAdmin: roles.includes('Admin'),
      isStaff: roles.includes('Admin') || roles.includes('Manager')
    }
  } catch {
    return null
  }
}

export async function api(path, method = 'GET', body) {
  const headers = {}
  if (getToken()) headers.Authorization = 'Bearer ' + getToken()
  if (body) headers['Content-Type'] = 'application/json'

  const res = await fetch('/api' + path, { method, headers, body: body ? JSON.stringify(body) : undefined })
  const data = await res.json().catch(() => null)
  if (!res.ok) throw new Error(data?.message || 'Ошибка ' + res.status)
  return data
}

// путь с версией: /v1/cities
export function v(path) {
  return `/v${getVersion()}${path}`
}

// { a: 1, b: '' } -> "?a=1"
export function query(params) {
  const filled = Object.entries(params).filter(([, value]) => value !== '' && value != null)
  return '?' + new URLSearchParams(filled)
}
