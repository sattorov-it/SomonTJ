import { useState } from 'react'
import { api, query } from '../api.js'
import { Field, useAction } from '../ui.jsx'

export default function Admin() {
  const [role, setRole] = useState({ email: '', role: 'Manager' })
  const [sales, setSales] = useState('')
  const [mail, setMail] = useState({ to: '', subject: '', body: '' })
  const [run, message] = useAction()

  const submit = action => e => {
    e.preventDefault()
    run(action)
  }

  const send = () => api('/email/send', 'POST', {
    ...mail,
    to: mail.to.split(',').map(x => x.trim()).filter(Boolean)
  })

  return (
    <>
      <h2>Админ</h2>
      {message}
      <form className="card grid" onSubmit={submit(() => api('/auth/assign-role', 'POST', role))}>
        <h3>Назначить роль</h3>
        <Field label="Email" type="email" value={role.email} onChange={email => setRole({ ...role, email })} required />
        <label>
          Роль
          <select value={role.role} onChange={e => setRole({ ...role, role: e.target.value })}>
            <option>Admin</option>
            <option>Manager</option>
            <option>Customer</option>
          </select>
        </label>
        <button type="submit">Назначить</button>
      </form>
      <form className="card grid" onSubmit={submit(() => api('/auth/add-sales' + query({ email: sales }), 'POST'))}>
        <h3>Добавить в отдел Sales</h3>
        <Field label="Email" type="email" value={sales} onChange={setSales} required />
        <button type="submit">Добавить</button>
      </form>
      <form className="card grid" onSubmit={submit(send)}>
        <h3>Отправить письмо</h3>
        <Field label="Кому (через запятую)" value={mail.to} onChange={to => setMail({ ...mail, to })} required />
        <Field label="Тема" value={mail.subject} onChange={subject => setMail({ ...mail, subject })} required maxLength="200" />
        <Field label="Текст" value={mail.body} onChange={body => setMail({ ...mail, body })} required />
        <button type="submit">Отправить</button>
      </form>
    </>
  )
}
