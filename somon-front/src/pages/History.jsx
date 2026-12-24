import { useEffect, useState } from 'react'
import { api, query, v } from '../api.js'
import { Field, Pager, useAction } from '../ui.jsx'

export default function History() {
  const [filter, setFilter] = useState({ userId: '', query: '', page: 1 })
  const [result, setResult] = useState(null)
  const [text, setText] = useState('')
  const [userId, setUserId] = useState('')
  const [run, message] = useAction()

  async function load() {
    setResult(await api(v('/search') + query(filter)))
  }

  useEffect(() => { run(async () => { await load() }) }, [filter])

  const change = action => run(async () => {
    const res = await action()
    await load()
    return res
  })

  async function clear(e) {
    e.preventDefault()
    // пустое поле = своя история
    change(async () => {
      const id = userId || (await api('/profile')).data.id
      return api(v('/search/by-user') + query({ userId: id }), 'DELETE')
    })
  }

  return (
    <>
      <h2>История поиска</h2>
      <form className="card grid" onSubmit={e => { e.preventDefault(); change(() => api(v('/search'), 'POST', { query: text, userId: 0 })) }}>
        <Field label="Новый запрос" value={text} onChange={setText} required maxLength="200" />
        <button type="submit">Добавить</button>
        <Field label="Фильтр по тексту" value={filter.query} onChange={x => setFilter({ ...filter, query: x, page: 1 })} />
        <Field label="Фильтр: Id пользователя" type="number" value={filter.userId}
          onChange={x => setFilter({ ...filter, userId: x, page: 1 })} />
      </form>
      <form className="card grid" onSubmit={clear}>
        <Field label="Id пользователя (пусто = я)" type="number" value={userId} onChange={setUserId} />
        <button className="danger" type="submit">Очистить всю историю</button>
      </form>
      {message}
      <table>
        <thead><tr><th>Запрос</th><th>Когда</th><th>Пользователь</th><th></th></tr></thead>
        <tbody>
          {result?.data.map(s => (
            <tr key={s.id}>
              <td>{s.query}</td>
              <td>{new Date(s.createdAt).toLocaleString('ru')}</td>
              <td>{s.userId}</td>
              <td><button className="danger" onClick={() => change(() => api(v('/search') + query({ id: s.id }), 'DELETE'))}>Удалить</button></td>
            </tr>
          ))}
        </tbody>
      </table>
      <Pager result={result} onPage={page => setFilter({ ...filter, page })} />
    </>
  )
}
