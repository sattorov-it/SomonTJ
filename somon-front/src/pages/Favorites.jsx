import { useEffect, useState } from 'react'
import { api, query, v } from '../api.js'
import { Field, Pager, useAction } from '../ui.jsx'

export default function Favorites() {
  const [filter, setFilter] = useState({ userId: '', advertisementId: '', page: 1 })
  const [result, setResult] = useState(null)
  const [adId, setAdId] = useState('')
  const [run, message] = useAction()

  async function load() {
    const res = await api(v('/favorites') + query(filter))
    // к каждой записи подгружаем само объявление
    res.data = await Promise.all(res.data.map(async f => {
      const ad = await api(v('/advertisements/' + f.advertisementId)).catch(() => null)
      return { ...f, ad: ad?.data }
    }))
    setResult(res)
  }

  useEffect(() => { run(async () => { await load() }) }, [filter])

  function add(e) {
    e.preventDefault()
    run(async () => {
      const res = await api(v('/favorites'), 'POST', { advertisementId: Number(adId), userId: 0 })
      await load()
      return res
    })
  }

  const remove = id => run(async () => {
    const res = await api(v('/favorites') + query({ id }), 'DELETE')
    await load()
    return res
  })

  return (
    <>
      <h2>Избранное</h2>
      <form className="card grid" onSubmit={add}>
        <Field label="Добавить по № объявления" type="number" value={adId} onChange={setAdId} required />
        <button type="submit">Добавить</button>
        <Field label="Фильтр: № объявления" type="number" value={filter.advertisementId}
          onChange={x => setFilter({ ...filter, advertisementId: x, page: 1 })} />
        <Field label="Фильтр: Id пользователя" type="number" value={filter.userId}
          onChange={x => setFilter({ ...filter, userId: x, page: 1 })} />
      </form>
      {message}
      <table>
        <thead><tr><th>Объявление</th><th>Цена</th><th>Пользователь</th><th></th></tr></thead>
        <tbody>
          {result?.data.map(f => (
            <tr key={f.id}>
              <td>{f.ad?.title || '№ ' + f.advertisementId}</td>
              <td>{f.ad?.price}</td>
              <td>{f.userId}</td>
              <td><button className="danger" onClick={() => remove(f.id)}>Убрать</button></td>
            </tr>
          ))}
        </tbody>
      </table>
      <Pager result={result} onPage={page => setFilter({ ...filter, page })} />
    </>
  )
}
