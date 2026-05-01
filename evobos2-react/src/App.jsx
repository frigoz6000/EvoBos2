import { useState } from 'react'
import { Routes, Route, NavLink, useNavigate } from 'react-router-dom'
import DashboardPage from './pages/DashboardPage'
import AdminPage from './pages/AdminPage'
import StockItemsPage from './pages/StockItemsPage'
import ItemDetailPage from './pages/ItemDetailPage'
import ItemSearchPage from './pages/ItemSearchPage'
import ItemStockCardPage from './pages/ItemStockCardPage'
import SalesPage from './pages/SalesPage'
import DepartmentsPage from './pages/DepartmentsPage'
import CustomersPage from './pages/CustomersPage'
import SalesByItemPage from './pages/SalesByItemPage'
import LoginPage from './pages/LoginPage'
import { getToken, getCurrentUser, logout } from './api'

const navItems = [
  { to: '/', icon: 'bi-speedometer2', label: 'Dashboard', end: true },
  { to: '/stock-items', icon: 'bi-box-seam', label: 'Stock Items' },
  { to: '/item-search', icon: 'bi-search', label: 'Item Search' },
  { to: '/sales', icon: 'bi-receipt', label: 'Transactions' },
  { to: '/sales-by-item', icon: 'bi-bar-chart-line', label: 'Sales by Item' },
  { to: '/departments', icon: 'bi-grid-3x3-gap', label: 'Departments' },
  { to: '/customers', icon: 'bi-people', label: 'Customers' },
  { to: '/admin', icon: 'bi-tools', label: 'Admin' },
]

async function pushToGitHub() {
  const res = await fetch('/api/git/push', {
    method: 'POST',
    headers: {
      Authorization: `Bearer ${localStorage.getItem('evobos2_token')}`,
    },
  })
  const data = await res.json().catch(() => ({}))
  return { ok: res.ok, message: data.message || (res.ok ? 'Pushed!' : 'Push failed.') }
}

export default function App() {
  const [sidebarOpen, setSidebarOpen] = useState(false)
  const [authed, setAuthed] = useState(!!getToken())
  const [currentUser, setCurrentUser] = useState(getCurrentUser())
  const [pushing, setPushing] = useState(false)
  const [pushStatus, setPushStatus] = useState(null) // null | 'ok' | 'err'
  const navigate = useNavigate()

  const handleUpload = async () => {
    setPushing(true)
    setPushStatus(null)
    try {
      const { ok } = await pushToGitHub()
      setPushStatus(ok ? 'ok' : 'err')
    } catch {
      setPushStatus('err')
    } finally {
      setPushing(false)
      setTimeout(() => setPushStatus(null), 3000)
    }
  }

  if (!authed) {
    return <LoginPage onLogin={(data) => { setAuthed(true); setCurrentUser(getCurrentUser()) }} />
  }

  const handleLogout = () => {
    logout()
    setAuthed(false)
    setCurrentUser(null)
  }

  const handleSearch = e => {
    if (e.key === 'Enter' && e.target.value.trim()) {
      navigate(`/?search=${encodeURIComponent(e.target.value.trim())}`)
      setSidebarOpen(false)
    }
  }

  return (
    <>
      {/* Mobile overlay */}
      <div
        className={`sidebar-overlay${sidebarOpen ? ' open' : ''}`}
        onClick={() => setSidebarOpen(false)}
      />

      {/* Sidebar */}
      <aside className={`sidebar${sidebarOpen ? ' open' : ''}`}>
        <div className="sidebar-brand">
          <div className="brand-icon"><i className="bi bi-fuel-pump" /></div>
          EvoBos2
        </div>
        <nav className="sidebar-nav">
          {navItems.map(item => (
            <NavLink
              key={item.to}
              to={item.to}
              end={item.end}
              className={({ isActive }) => `nav-link${isActive ? ' active' : ''}`}
              onClick={() => setSidebarOpen(false)}
            >
              <i className={`bi ${item.icon}`} />
              {item.label}
            </NavLink>
          ))}
        </nav>
        <div style={{ padding: '16px 20px', fontSize: '0.72rem', color: 'rgba(255,255,255,0.25)', borderTop: '1px solid rgba(255,255,255,0.07)' }}>
          EvoBos2 EPOS v1.0
        </div>
      </aside>

      {/* Main */}
      <div className="main-wrapper">
        <header className="topbar">
          <button
            className="btn btn-sm btn-light d-md-none me-2"
            onClick={() => setSidebarOpen(o => !o)}
          >
            <i className="bi bi-list fs-5" />
          </button>
          <div className="search-box">
            <i className="bi bi-search" />
            <input
              type="text"
              className="form-control"
              placeholder="Search stock items..."
              onKeyDown={handleSearch}
            />
          </div>
          <div className="ms-auto d-flex align-items-center gap-2">
            <span className="badge bg-success bg-opacity-10 text-success px-3 py-2" style={{ fontSize: '0.78rem' }}>
              <i className="bi bi-circle-fill me-1" style={{ fontSize: '0.5rem' }} />
              Connected
            </span>
            <button
              className={`btn btn-sm ${pushStatus === 'ok' ? 'btn-success' : pushStatus === 'err' ? 'btn-danger' : 'btn-outline-primary'}`}
              onClick={handleUpload}
              disabled={pushing}
              title="Upload to GitHub"
            >
              {pushing
                ? <><span className="spinner-border spinner-border-sm me-1" role="status" /><span>Uploading...</span></>
                : pushStatus === 'ok'
                  ? <><i className="bi bi-check-lg me-1" />Uploaded</>
                  : pushStatus === 'err'
                    ? <><i className="bi bi-exclamation-triangle me-1" />Failed</>
                    : <><i className="bi bi-cloud-upload me-1" />Upload</>
              }
            </button>
            <button
              className="btn btn-sm btn-outline-secondary"
              onClick={handleLogout}
              title="Sign out"
            >
              <i className="bi bi-box-arrow-right" />
            </button>
          </div>
        </header>

        <main className="page-content">
          <Routes>
            <Route path="/" element={<DashboardPage user={currentUser} />} />
            <Route path="/stock-items" element={<StockItemsPage />} />
            <Route path="/items/:itemId" element={<ItemDetailPage />} />
            <Route path="/item-search" element={<ItemSearchPage />} />
            <Route path="/stock-card/:itemId" element={<ItemStockCardPage />} />
            <Route path="/sales" element={<SalesPage />} />
            <Route path="/sales-by-item" element={<SalesByItemPage />} />
            <Route path="/departments" element={<DepartmentsPage />} />
            <Route path="/customers" element={<CustomersPage />} />
            <Route path="/admin" element={<AdminPage />} />
          </Routes>
        </main>
      </div>
    </>
  )
}
