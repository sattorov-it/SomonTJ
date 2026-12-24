import { useEffect, useState } from 'react'
import { api, query, v } from '../api.js'
import { Field, Pager, Select, useAction, useOptions } from '../ui.jsx'

const emptyFilter = { title: '', description: '', userId: '', categoryId: '', cityId: '', minPrice: '', maxPrice: '', page: 1, pageSize: 10 }
const emptyAd = { id: 0, title: '', description: '', price: '', categoryId: '', cityId: '' }

export default function Ads({ user }) {
  const [mode, setMode] = useState('all')
  const [filter, setFilter] = useState(emptyFilter)
  const [applied, setApplied] = useState(emptyFilter)
  const [top, setTop] = useState(10)
  const [result, setResult] = useState(null)
  const [form, setForm] = useState(null)
  const [details, setDetails] = useState(null)
  const [myId, setMyId] = useState(null)
  const [run, message] = useAction()
  const cities = useOptions('/cities')
  const categories = useOptions('/categories')

  const setF = name => value => setFilter({ ...filter, [name]: value })
  const setA = name => value => setForm({ ...form, [name]: value })
  const name = (items, id) => items.find(x => x.id === id)?.name || id

  async function load() {
    const path = mode === 'all'
      ? v('/advertisements') + query(applied)
      : v(`/advertisements/${mode}`) + query({ top })
    setResult(await api(path))
  }

  useEffect(() => { run(async () => { await load() }) }, [mode, applied])

  useEffect(() => {
    api('/profile').then(r => setMyId(r.data.id)).catch(() => {})
  }, [])

  function search(e) {
    e.preventDefault()
    setApplied({ ...filter, page: 1 })
    // сохраняем запрос в историю поиска
    if (filter.title.trim()) api(v('/search'), 'POST', { query: filter.title.trim(), userId: 0 }).catch(() => {})
  }

  async function save(e) {
    e.preventDefault()
    const body = { ...form, price: Number(form.price), categoryId: Number(form.categoryId), cityId: Number(form.cityId), userId: 0 }
    const ok = await run(async () => {
      const res = await api(v('/advertisements'), form.id ? 'PUT' : 'POST', body)
      await load()
      return res
    })
    if (ok) setForm(null)
  }

  const open = id => run(async () => setDetails((await api(v('/advertisements/' + id))).data))
  const like = id => run(() => api(v('/favorites'), 'POST', { advertisementId: id, userId: 0 }))

  function remove(id) {
    if (!confirm('Удалить объявление?')) return
    run(async () => {
      const res = await api(v('/advertisements') + query({ id }), 'DELETE')
      await load()
      return res
    })
  }

  return (
    <>
      <div className="row">
        <h2>Объявления</h2>
        <button onClick={() => setForm(emptyAd)}>+ Подать объявление</button>
      </div>
      <div className="tabs">
        {[['all', 'Все'], ['latest', 'Новые'], ['most-favorited', 'Популярные']].map(([key, title]) =>
          <button key={key} className={mode === key ? 'active' : ''} onClick={() => { setResult(null); setMode(key) }}>{title}</button>)}
      </div>

      {mode === 'all' ? (
        <form className="card grid" onSubmit={search}>
          <Field label="Название" value={filter.title} onChange={setF('title')} />
          <Field label="Описание" value={filter.description} onChange={setF('description')} />
          <Select label="Категория" items={categories} empty="все" value={filter.categoryId} onChange={setF('categoryId')} />
          <Select label="Город" items={cities} empty="все" value={filter.cityId} onChange={setF('cityId')} />
          <Field label="Цена от" type="number" value={filter.minPrice} onChange={setF('minPrice')} />
          <Field label="Цена до" type="number" value={filter.maxPrice} onChange={setF('maxPrice')} />
          <Field label="Id автора" type="number" value={filter.userId} onChange={setF('userId')} />
          <button type="submit">Найти</button>
          <button type="button" onClick={() => { setFilter(emptyFilter); setApplied(emptyFilter) }}>Сбросить</button>
        </form>
      ) : (
        <form className="card grid" onSubmit={e => { e.preventDefault(); run(async () => { await load() }) }}>
          <Field label="Сколько показать (до 50)" type="number" min="1" max="50" value={top} onChange={setTop} />
          <button type="submit">Показать</button>
        </form>
      )}

      {message}

      {form && (
        <form className="card grid" onSubmit={save}>
          <h3>{form.id ? 'Изменить объявление' : 'Новое объявление'}</h3>
          <Field label="Название" value={form.title} onChange={setA('title')} required maxLength="200" />
          <Field label="Описание" value={form.description || ''} onChange={setA('description')} maxLength="2000" />
          <Field label="Цена" type="number" min="0" max="1000000" step="0.01" value={form.price} onChange={setA('price')} required />
          <Select label="Категория" items={categories} value={form.categoryId} onChange={setA('categoryId')} required />
          <Select label="Город" items={cities} value={form.cityId} onChange={setA('cityId')} required />
          <button type="submit">Сохранить</button>
          <button type="button" onClick={() => setForm(null)}>Отмена</button>
        </form>
      )}

      {details && (
        <div className="card">
          <h3>{details.title}</h3>
          <p>{details.description}</p>
          <p><b>{details.price} сомони</b> · {name(categories, details.categoryId)} · {name(cities, details.cityId)}</p>
          <p className="muted">№ {details.id}, автор {details.userId}, {new Date(details.createdAt).toLocaleString('ru')}</p>
          <button onClick={() => setDetails(null)}>Закрыть</button>
        </div>
      )}

      <div className="cards">
        {result?.data?.map(ad => (
          <div className="card" key={ad.id}>
            <h3>{ad.title}</h3>
            <p><b>{ad.price} сомони</b></p>
            <p className="muted">{name(categories, ad.categoryId)} · {name(cities, ad.cityId)}</p>
            <div className="actions">
              <button onClick={() => open(ad.id)}>Открыть</button>
              <button onClick={() => like(ad.id)}>В избранное</button>
              {(user.isStaff || ad.userId === myId) && <button onClick={() => setForm(ad)}>Изменить</button>}
              {user.isStaff && <button className="danger" onClick={() => remove(ad.id)}>Удалить</button>}
            </div>
          </div>
        ))}
      </div>
      {result?.data?.length === 0 && <p>Объявлений нет.</p>}
      {mode === 'all' && <Pager result={result} onPage={page => setApplied({ ...applied, page })} />}
    </>
  )
}
