import { useEffect, useState } from 'react'
import { api, query, v } from '../api.js'
import { Field, Pager, useAction } from '../ui.jsx'

// общая страница для городов и категорий
export default function Dictionary({ user, path, title }) {
  const [filter, setFilter] = useState({ name: '', hasAdvertisements: '', page: 1 })
  const [result, setResult] = useState(null)
  const [form, setForm] = useState({ id: 0, name: '' })
  const [findId, setFindId] = useState('')
  const [found, setFound] = useState(null)
  const [run, message] = useAction()

  async function load() {
    setResult(await api(v(path) + query(filter)))
  }

  useEffect(() => { run(async () => { await load() }) }, [filter])

  async function save(e) {
    e.preventDefault()
    const ok = await run(async () => {
      const res = await api(v(path), form.id ? 'PUT' : 'POST', form)
      await load()
      return res
    })
    if (ok) setForm({ id: 0, name: '' })
  }

  function find(e) {
    e.preventDefault()
    setFound(null)
    run(async () => setFound((await api(v(`${path}/${findId}`))).data))
  }

  function remove(id) {
    if (!confirm('Удалить?')) return
    run(async () => {
      const res = await api(v(path) + query({ id }), 'DELETE')
      await load()
      return res
    })
  }

  return (
    <>
      <h2>{title}</h2>
      {user.isStaff && (
        <form className="card grid" onSubmit={save}>
          <Field label={form.id ? 'Новое название' : 'Название'} value={form.name}
            onChange={name => setForm({ ...form, name })} required maxLength="100" />
          <button type="submit">{form.id ? 'Сохранить' : 'Добавить'}</button>
          {form.id > 0 && <button type="button" onClick={() => setForm({ id: 0, name: '' })}>Отмена</button>}
        </form>
      )}
      <form className="card grid" onSubmit={find}>
        <Field label="Фильтр по названию" value={filter.name} onChange={name => setFilter({ ...filter, name, page: 1 })} />
        <label>
          Объявления
          <select value={filter.hasAdvertisements} onChange={e => setFilter({ ...filter, hasAdvertisements: e.target.value, page: 1 })}>
            <option value="">все</option>
            <option value="true">есть</option>
            <option value="false">нет</option>
          </select>
        </label>
        <Field label="Найти по Id" type="number" value={findId} onChange={setFindId} required />
        <button type="submit">Найти</button>
        {found && <span>№ {found.id}: <b>{found.name}</b></span>}
      </form>
      {message}
      <table>
        <thead><tr><th>Id</th><th>Название</th><th></th></tr></thead>
        <tbody>
          {result?.data.map(x => (
            <tr key={x.id}>
              <td>{x.id}</td>
              <td>{x.name}</td>
              <td className="actions">
                {user.isStaff && <button onClick={() => setForm(x)}>Изменить</button>}
                {user.isAdmin && <button className="danger" onClick={() => remove(x.id)}>Удалить</button>}
              </td>
            </tr>
          ))}
        </tbody>
      </table>
      <Pager result={result} onPage={page => setFilter({ ...filter, page })} />
    </>
  )
}
