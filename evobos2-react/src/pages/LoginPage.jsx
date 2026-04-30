import { useState } from 'react'
import { login } from '../api'

const TEST_ACCOUNTS = [
  { label: 'Owner', username: 'owner', password: 'Owner123!', icon: 'bi-person-fill-gear', color: '#1a73e8' },
  { label: 'Area Manager', username: 'areamanager', password: 'Area123!', icon: 'bi-people-fill', color: '#0d7a4e' },
  { label: 'Site Owner', username: 'siteowner', password: 'Site123!', icon: 'bi-building', color: '#7b3fe4' },
]

export default function LoginPage({ onLogin }) {
  const [username, setUsername] = useState('')
  const [password, setPassword] = useState('')
  const [error, setError] = useState(null)
  const [loading, setLoading] = useState(false)

  const prefill = (u, p) => {
    setUsername(u)
    setPassword(p)
    setError(null)
  }

  const handleSubmit = async e => {
    e.preventDefault()
    setError(null)
    setLoading(true)
    try {
      const data = await login(username, password)
      onLogin(data)
    } catch (err) {
      setError(err.message)
    } finally {
      setLoading(false)
    }
  }

  return (
    <div style={{
      minHeight: '100vh',
      display: 'flex',
      alignItems: 'center',
      justifyContent: 'center',
      background: '#0f1629',
    }}>
      <div style={{
        background: '#fff',
        borderRadius: 12,
        padding: '40px 36px',
        width: '100%',
        maxWidth: 400,
        boxShadow: '0 8px 32px rgba(0,0,0,0.25)',
      }}>
        <div style={{ textAlign: 'center', marginBottom: 28 }}>
          <div style={{
            width: 52, height: 52, borderRadius: 14,
            background: 'linear-gradient(135deg,#1a73e8,#0d47a1)',
            display: 'inline-flex', alignItems: 'center', justifyContent: 'center',
            marginBottom: 14,
          }}>
            <i className="bi bi-fuel-pump" style={{ fontSize: 26, color: '#fff' }} />
          </div>
          <h4 style={{ fontWeight: 700, margin: 0 }}>EvoBos2 EPOS</h4>
          <p style={{ color: '#888', fontSize: '0.85rem', marginTop: 4 }}>Sign in to continue</p>
        </div>

        {/* Quick-select test accounts */}
        <div style={{ marginBottom: 20 }}>
          <p style={{ fontSize: '0.75rem', color: '#aaa', textTransform: 'uppercase', letterSpacing: '0.06em', marginBottom: 8 }}>
            Quick select
          </p>
          <div style={{ display: 'flex', gap: 8 }}>
            {TEST_ACCOUNTS.map(acc => (
              <button
                key={acc.username}
                type="button"
                onClick={() => prefill(acc.username, acc.password)}
                style={{
                  flex: 1,
                  border: `2px solid ${username === acc.username ? acc.color : '#e5e7eb'}`,
                  borderRadius: 8,
                  padding: '8px 6px',
                  background: username === acc.username ? `${acc.color}12` : '#fafafa',
                  cursor: 'pointer',
                  transition: 'all 0.15s',
                  textAlign: 'center',
                }}
              >
                <i className={`bi ${acc.icon}`} style={{ fontSize: 18, color: acc.color, display: 'block', marginBottom: 4 }} />
                <span style={{ fontSize: '0.72rem', fontWeight: 600, color: '#444', display: 'block' }}>{acc.label}</span>
              </button>
            ))}
          </div>
        </div>

        {error && (
          <div className="alert alert-danger py-2 px-3" style={{ fontSize: '0.85rem' }}>{error}</div>
        )}

        <form onSubmit={handleSubmit}>
          <div className="mb-3">
            <label className="form-label fw-medium" style={{ fontSize: '0.85rem' }}>Username</label>
            <input
              className="form-control"
              type="text"
              value={username}
              onChange={e => setUsername(e.target.value)}
              placeholder="Enter username"
              required
              autoFocus
            />
          </div>
          <div className="mb-4">
            <label className="form-label fw-medium" style={{ fontSize: '0.85rem' }}>Password</label>
            <input
              className="form-control"
              type="password"
              value={password}
              onChange={e => setPassword(e.target.value)}
              placeholder="Enter password"
              required
            />
          </div>
          <button
            className="btn btn-primary w-100"
            type="submit"
            disabled={loading}
            style={{ fontWeight: 600 }}
          >
            {loading ? <span className="spinner-border spinner-border-sm me-2" /> : null}
            Sign In
          </button>
        </form>
      </div>
    </div>
  )
}
