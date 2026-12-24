import { useState } from 'react'
import { api, getUser, getVersion, setToken, setVersion } from './api.js'
import Admin from './pages/Admin.jsx'
import Ads from './pages/Ads.jsx'
import Dictionary from './pages/Dictionary.jsx'
import Favorites from './pages/Favorites.jsx'
import History from './pages/History.jsx'
import Login from './pages/Login.jsx'
import Profile from './pages/Profile.jsx'
import Users from './pages/Users.jsx'

export default function App() {
  const [user, setUser] = useState(getUser())
  const [page, setPage] = useState('ads')
  const [version, setApiVersion] = useState(getVersion())

  if (!user) return <Login onLogin={() => setUser(getUser())} />

  const pages = {
    ads: ['Объявления', <Ads user={user} />],
    favorites: ['Избранное', <Favorites />],
    history: ['История поиска', <History />],
    cities: ['Города', <Dictionary key="cities" user={user} path="/cities" title="Города" />],
    categories: ['Категории', <Dictionary key="categories" user={user} path="/categories" title="Категории" />],
    profile: ['Профиль', <Profile />]
  }
  if (user.isAdmin) {
    pages.users = ['Пользователи', <Users />]
    pages.admin = ['Админ', <Admin />]
  }

  function changeVersion(value) {
    setVersion(value)
    setApiVersion(value)
  }

  async function logout() {
    await api('/auth/logout', 'POST').catch(() => {})
    setToken(null)
    setPage('ads')
    setUser(null)
  }

  return (
    <>
      <header>
        <b>SomonTJ</b>
        <nav>
          {Object.entries(pages).map(([key, [title]]) => (
            <button key={key} className={key === page ? 'active' : ''} onClick={() => setPage(key)}>{title}</button>
          ))}
        </nav>
        <select value={version} onChange={e => changeVersion(e.target.value)} title="Версия API">
          <option value="1">API v1</option>
          <option value="2">API v2</option>
        </select>
        <span>{user.email}</span>
        <button onClick={logout}>Выйти</button>
      </header>
      <main key={version + page}>{pages[page][1]}</main>
    </>
  )
}
