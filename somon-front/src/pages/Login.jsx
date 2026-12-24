import { useState } from 'react'
import { api, setToken } from '../api.js'
import { Field, useAction } from '../ui.jsx'

const titles = { login: 'Вход', register: 'Регистрация', forgot: 'Забыли пароль', reset: 'Новый пароль' }
const empty = { fullName: '', email: '', password: '', userId: '', token: '', newPassword: '' }

export default function Login({ onLogin }) {
  const [mode, setMode] = useState('login')
  const [form, setForm] = useState(empty)
  const [run, message] = useAction()

  const set = name => value => setForm({ ...form, [name]: value })

  function submit(e) {
    e.preventDefault()
    const { fullName, email, password, userId, token, newPassword } = form
    run(async () => {
      if (mode === 'login') {
        const res = await api('/auth/login', 'POST', { email, password })
        setToken(res.token)
        onLogin()
        return
      }
      if (mode === 'register') return api('/auth/register', 'POST', { fullName, email, password })
      if (mode === 'forgot') return api('/auth/forgot-password', 'POST', { email })
      return api('/auth/reset-password', 'POST', { userId: userId.trim(), token: token.trim(), newPassword })
    })
  }

  return (
    <form className="card login" onSubmit={submit}>
      <h1>SomonTJ</h1>
      <h2>{titles[mode]}</h2>
      {mode === 'register' && <Field label="Имя" value={form.fullName} onChange={set('fullName')} required />}
      {mode !== 'reset' && <Field label="Email" type="email" value={form.email} onChange={set('email')} required />}
      {(mode === 'login' || mode === 'register') &&
        <Field label="Пароль" type="password" value={form.password} onChange={set('password')} required />}
      {mode === 'reset' && <>
        <Field label="UserId из письма" value={form.userId} onChange={set('userId')} required />
        <Field label="Token из письма" value={form.token} onChange={set('token')} required />
        <Field label="Новый пароль" type="password" value={form.newPassword} onChange={set('newPassword')} required />
      </>}
      <button type="submit">{titles[mode]}</button>
      {message}
      <div className="links">
        {Object.keys(titles).filter(k => k !== mode).map(k =>
          <button type="button" className="link" key={k} onClick={() => setMode(k)}>{titles[k]}</button>)}
      </div>
    </form>
  )
}
