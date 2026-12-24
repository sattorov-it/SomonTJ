import { useEffect, useState } from 'react'
import { api, query, v } from '../api.js'
import { Field, Pager, Select, useAction, useOptions } from '../ui.jsx'

const empty = { id: 0, fullName: '', email: '', phone: '', password: '', cityId: '' }

export default function Users() {
  const [filter, setFilter] = useState({ fullName: '', email: '', cityId: '', page: 1 })
  const [result, setResult] = useState(null)
  const [form, setForm] = useState(empty)
  const [findId, setFindId] = useState('')
  const [found, setFound] = useState(null)
  const [run, message] = useAction()
  const cities = useOptions('/cities')

  const set = name => value => setForm({ ...form, [name]: value })
  const setF = name => value => setFilter({ ...filter, [name]: value, page: 1 })

  async function load() {
    setResult(await api(v('/users') + query(filter)))
  }

  useEffect(() => { run(async () => { await load() }) }, [filter])

  async function save(e) {
    e.preventDefault()
    const ok = await run(async () => {
      const res = await api(v('/users'), form.id ? 'PUT' : 'POST', { ...form, cityId: Number(form.cityId) })
      await load()
      return res
    })
    if (ok) setForm(empty)
  }

  function find(e) {
    e.preventDefault()
    setFound(null)
    run(async () => setFound((await api(v('/users/' + findId))).data))
  }

  function remove(id) {
    if (!confirm('Удалить пользователя?')) return
    run(async () => {
      const res = await api(v('/users') + query({ id }), 'DELETE')
      await load()
      return res
    })
  }

  return (
    <>
      <h2>Пользователи</h2>
      <form className="card grid" onSubmit={save}>
        <h3>{form.id ? 'Изменить' : 'Новый пользователь'}</h3>
        <Field label="Имя" value={form.fullName} onChange={set('fullName')} required />
        <Field label="Email" type="email" value={form.email} onChange={set('email')} required />
        <Field label="Телефон" value={form.phone} onChange={set('phone')} required maxLength="20" />
        {!form.id && <Field label="Пароль (от 6)" type="password" value={form.password} onChange={set('password')} required minLength="6" />}
        <Select label="Город" items={cities} value={form.cityId} onChange={set('cityId')} required />
        <button type="submit">{form.id ? 'Сохранить' : 'Добавить'}</button>
        {form.id > 0 && <button type="button" onClick={() => setForm(empty)}>Отмена</button>}
      </form>
      <form className="card grid" onSubmit={find}>
        <Field label="Фильтр: имя" value={filter.fullName} onChange={setF('fullName')} />
        <Field label="Фильтр: email" value={filter.email} onChange={setF('email')} />
        <Select label="Фильтр: город" items={cities} empty="все" value={filter.cityId} onChange={setF('cityId')} />
        <Field label="Найти по Id" type="number" value={findId} onChange={setFindId} required />
        <button type="submit">Найти</button>
        {found && <span>№ {found.id}: <b>{found.fullName}</b>, {found.email}, {found.phone}</span>}
      </form>
      {message}
      <table>
        <thead><tr><th>Id</th><th>Имя</th><th>Email</th><th>Телефон</th><th></th></tr></thead>
        <tbody>
          {result?.data.map(u => (
            <tr key={u.id}>
              <td>{u.id}</td><td>{u.fullName}</td><td>{u.email}</td><td>{u.phone}</td>
              <td className="actions">
                <button onClick={() => setForm({ ...u, password: '' })}>Изменить</button>
                <button className="danger" onClick={() => remove(u.id)}>Удалить</button>
              </td>
            </tr>
          ))}
        </tbody>
      </table>
      <Pager result={result} onPage={page => setFilter({ ...filter, page })} />
    </>
  )
}
