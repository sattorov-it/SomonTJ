import { useEffect, useState } from 'react'
import { api } from '../api.js'
import { Field, Select, useAction, useOptions } from '../ui.jsx'

export default function Profile() {
  const [form, setForm] = useState({ fullName: '', phone: '', cityId: '' })
  const [id, setId] = useState(null)
  const [run, message] = useAction()
  const cities = useOptions('/cities')

  const set = name => value => setForm(old => ({ ...old, [name]: value }))

  async function load() {
    const { data } = await api('/profile')
    setId(data.id)
    setForm({ fullName: data.fullName, phone: data.phone, cityId: data.cityId })
  }

  useEffect(() => { run(async () => { await load() }) }, [])

  function save(e) {
    e.preventDefault()
    run(async () => {
      const res = await api('/profile', 'PUT', { ...form, cityId: Number(form.cityId) })
      await load()
      return res
    })
  }

  return (
    <>
      <h2>Профиль {id && <span className="muted">№ {id}</span>}</h2>
      <p>Заполните профиль, чтобы подавать объявления и пользоваться избранным.</p>
      <form className="card grid" onSubmit={save}>
        <Field label="Имя" value={form.fullName} onChange={set('fullName')} required maxLength="100" />
        <Field label="Телефон" value={form.phone} onChange={set('phone')} required maxLength="20" />
        <Select label="Город" items={cities} value={form.cityId} onChange={set('cityId')} required />
        <button type="submit">Сохранить</button>
      </form>
      {message}
    </>
  )
}
