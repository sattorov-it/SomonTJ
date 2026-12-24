import { useEffect, useState } from 'react'
import { api, v } from './api.js'

// выполняет действие и показывает сообщение об успехе или ошибке
export function useAction() {
  const [message, setMessage] = useState(null)

  async function run(action) {
    setMessage(null)
    try {
      const res = await action()
      if (res?.message) setMessage({ text: res.message })
      return true
    } catch (e) {
      setMessage({ text: e.message, error: true })
      return false
    }
  }

  const view = message && <p className={message.error ? 'msg error' : 'msg'}>{message.text}</p>
  return [run, view]
}

// список для выпадающих полей (города, категории)
export function useOptions(path) {
  const [items, setItems] = useState([])

  useEffect(() => {
    api(v(path) + '?pageSize=100').then(r => setItems(r.data)).catch(() => setItems([]))
  }, [path])

  return items
}

export function Field({ label, value, onChange, type = 'text', ...rest }) {
  return (
    <label>
      {label}
      <input type={type} value={value} onChange={e => onChange(e.target.value)} {...rest} />
    </label>
  )
}

export function Select({ label, value, onChange, items, empty = '— выберите —', required }) {
  return (
    <label>
      {label}
      <select value={value} onChange={e => onChange(e.target.value)} required={required}>
        <option value="">{empty}</option>
        {items.map(x => <option key={x.id} value={x.id}>{x.name}</option>)}
      </select>
    </label>
  )
}

export function Pager({ result, onPage }) {
  if (!result) return null
  return (
    <div className="pager">
      <button disabled={result.page <= 1} onClick={() => onPage(result.page - 1)}>Назад</button>
      <span>Страница {result.page} из {result.totalPages || 1} · всего {result.totalRecords}</span>
      <button disabled={result.page >= result.totalPages} onClick={() => onPage(result.page + 1)}>Вперёд</button>
    </div>
  )
}
