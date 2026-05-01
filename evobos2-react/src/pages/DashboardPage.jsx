import { useEffect, useState } from 'react'
import { get } from '../api'
import {
  LineChart, Line, XAxis, YAxis, CartesianGrid, Tooltip, Legend,
  PieChart, Pie, Cell, ResponsiveContainer
} from 'recharts'

const PIE_COLORS = [
  '#4361ee', '#3a0ca3', '#7209b7', '#f72585', '#4cc9f0',
  '#06d6a0', '#ffd166', '#ef476f', '#118ab2', '#073b4c'
]

const fmt = v => `£${Number(v).toFixed(2)}`

function DaySalesChart({ shopData, fuelData }) {
  const merged = shopData.map((s, i) => ({
    date: s.date.slice(5), // "MM-DD"
    shop: Number(s.total.toFixed(2)),
    fuel: Number((fuelData[i]?.total ?? 0).toFixed(2))
  }))

  return (
    <ResponsiveContainer width="100%" height={260}>
      <LineChart data={merged} margin={{ top: 8, right: 16, left: 10, bottom: 4 }}>
        <CartesianGrid strokeDasharray="3 3" stroke="#e9ecef" />
        <XAxis dataKey="date" tick={{ fontSize: 11 }} />
        <YAxis tickFormatter={v => `£${v}`} tick={{ fontSize: 11 }} width={64} />
        <Tooltip formatter={(val) => fmt(val)} />
        <Legend />
        <Line type="monotone" dataKey="shop" name="Shop Sales" stroke="#4361ee" strokeWidth={2} dot={{ r: 3 }} />
        <Line type="monotone" dataKey="fuel" name="Fuel Sales" stroke="#f72585" strokeWidth={2} dot={{ r: 3 }} />
      </LineChart>
    </ResponsiveContainer>
  )
}

const RADIAN = Math.PI / 180
function PieLabel({ cx, cy, midAngle, innerRadius, outerRadius, percent }) {
  if (percent < 0.04) return null
  const radius = innerRadius + (outerRadius - innerRadius) * 0.55
  const x = cx + radius * Math.cos(-midAngle * RADIAN)
  const y = cy + radius * Math.sin(-midAngle * RADIAN)
  return (
    <text x={x} y={y} fill="white" textAnchor="middle" dominantBaseline="central" fontSize={11} fontWeight={600}>
      {`${(percent * 100).toFixed(0)}%`}
    </text>
  )
}

function DeptPieChart({ data, title }) {
  return (
    <div className="d-flex flex-column align-items-center">
      <div className="fw-semibold mb-2" style={{ fontSize: '0.9rem', color: '#0f1629' }}>{title}</div>
      <ResponsiveContainer width={220} height={220}>
        <PieChart>
          <Pie
            data={data}
            dataKey="total"
            nameKey="departmentDescription"
            cx="50%"
            cy="50%"
            outerRadius={100}
            labelLine={false}
            label={<PieLabel />}
          >
            {data.map((_, i) => (
              <Cell key={i} fill={PIE_COLORS[i % PIE_COLORS.length]} />
            ))}
          </Pie>
          <Tooltip formatter={(v) => fmt(v)} />
        </PieChart>
      </ResponsiveContainer>
    </div>
  )
}

function StatCard({ icon, label, value, color }) {
  return (
    <div className="data-card p-3 d-flex align-items-center gap-3">
      <div style={{
        width: 44, height: 44, borderRadius: 10, background: `${color}18`,
        display: 'flex', alignItems: 'center', justifyContent: 'center', flexShrink: 0
      }}>
        <i className={`bi ${icon}`} style={{ fontSize: '1.3rem', color }} />
      </div>
      <div>
        <div className="text-muted" style={{ fontSize: '0.72rem', textTransform: 'uppercase', letterSpacing: '0.06em' }}>{label}</div>
        <div className="fw-bold" style={{ fontSize: '1.15rem', color: '#0f1629' }}>{value}</div>
      </div>
    </div>
  )
}

export default function DashboardPage({ user }) {
  const [data, setData] = useState(null)
  const [loading, setLoading] = useState(true)
  const [error, setError] = useState(null)

  // Filter state — only editable for Owner role
  const [siteGroups, setSiteGroups] = useState([])
  const [sites, setSites] = useState([])
  const [selectedGroupId, setSelectedGroupId] = useState('')
  const [selectedSiteId, setSelectedSiteId] = useState('')

  const isOwner = user?.role === 'Owner'
  const isAreaManager = user?.role === 'AreaManager'
  const isSiteOwner = user?.role === 'SiteOwner'

  // Load site groups and sites for Owner/AreaManager dropdowns
  useEffect(() => {
    if (!isOwner && !isAreaManager) return

    fetch('/api/evobos2/site-groups', {
      headers: { Authorization: `Bearer ${localStorage.getItem('evobos2_token')}` }
    })
      .then(r => r.json())
      .then(groups => {
        setSiteGroups(groups)
        // AreaManager is locked to their group
        if (isAreaManager && user?.siteGroupId) {
          setSelectedGroupId(String(user.siteGroupId))
        }
      })
      .catch(() => {})
  }, [isOwner, isAreaManager, user])

  // Load sites when group selection changes
  useEffect(() => {
    if (!isOwner && !isAreaManager) return

    const groupParam = selectedGroupId ? `?siteGroupId=${selectedGroupId}` : ''
    fetch(`/api/evobos2/site-groups/sites${groupParam}`, {
      headers: { Authorization: `Bearer ${localStorage.getItem('evobos2_token')}` }
    })
      .then(r => r.json())
      .then(setSites)
      .catch(() => {})

    // Clear site selection when group changes
    setSelectedSiteId('')
  }, [selectedGroupId, isOwner, isAreaManager])

  // Fetch dashboard data based on current filters
  useEffect(() => {
    setLoading(true)
    setError(null)

    let params = ''
    if (isSiteOwner && user?.siteId) {
      params = `?siteId=${user.siteId}`
    } else if (isAreaManager && !selectedSiteId) {
      if (user?.siteGroupId) params = `?siteGroupId=${user.siteGroupId}`
    } else if (selectedSiteId) {
      params = `?siteId=${selectedSiteId}`
    } else if (selectedGroupId) {
      params = `?siteGroupId=${selectedGroupId}`
    }

    get(`/dashboard${params}`)
      .then(setData)
      .catch(e => setError(e.message))
      .finally(() => setLoading(false))
  }, [selectedGroupId, selectedSiteId, user, isSiteOwner, isAreaManager])

  // Derive a label for who is viewing
  const viewingLabel = (() => {
    if (isSiteOwner) return null // no label needed, always their site
    if (selectedSiteId) {
      const s = sites.find(s => String(s.id) === String(selectedSiteId))
      return s ? `Viewing: ${s.name}` : null
    }
    if (selectedGroupId) {
      const g = siteGroups.find(g => String(g.id) === String(selectedGroupId))
      return g ? `Viewing: ${g.name} region` : null
    }
    return 'Viewing: All Sites'
  })()

  if (loading) return (
    <div className="text-center py-5">
      <div className="spinner-border text-primary" role="status" />
    </div>
  )

  if (error) return <div className="alert alert-danger">{error}</div>

  const totalShop = data.shopSalesByDay.reduce((s, d) => s + d.total, 0)
  const totalFuel = data.fuelSalesByDay.reduce((s, d) => s + d.total, 0)
  const totalAll = totalShop + totalFuel

  return (
    <div>
      <div className="mb-4 d-flex flex-wrap align-items-start justify-content-between gap-3">
        <div>
          <h4 className="fw-bold mb-0" style={{ color: '#0f1629' }}>Dashboard</h4>
          <p className="text-muted small mb-0">Last 7 days snapshot</p>
        </div>

        {/* Site group / site filter dropdowns — Owner only */}
        {isOwner && (
          <div className="d-flex gap-2 flex-wrap">
            <select
              className="form-select form-select-sm"
              style={{ minWidth: 160 }}
              value={selectedGroupId}
              onChange={e => setSelectedGroupId(e.target.value)}
            >
              <option value="">All Groups</option>
              {siteGroups.map(g => (
                <option key={g.id} value={g.id}>{g.name}</option>
              ))}
            </select>
            <select
              className="form-select form-select-sm"
              style={{ minWidth: 200 }}
              value={selectedSiteId}
              onChange={e => setSelectedSiteId(e.target.value)}
            >
              <option value="">All Sites</option>
              {sites.map(s => (
                <option key={s.id} value={s.id}>{s.name}</option>
              ))}
            </select>
          </div>
        )}

        {/* AreaManager sees a site dropdown within their group */}
        {isAreaManager && (
          <div className="d-flex gap-2 flex-wrap align-items-center">
            <span className="badge bg-primary bg-opacity-10 text-primary px-2 py-1" style={{ fontSize: '0.78rem' }}>
              {siteGroups.find(g => String(g.id) === String(user?.siteGroupId))?.name ?? 'Region'}
            </span>
            <select
              className="form-select form-select-sm"
              style={{ minWidth: 200 }}
              value={selectedSiteId}
              onChange={e => setSelectedSiteId(e.target.value)}
            >
              <option value="">All Sites in Region</option>
              {sites.map(s => (
                <option key={s.id} value={s.id}>{s.name}</option>
              ))}
            </select>
          </div>
        )}
      </div>

      {viewingLabel && (
        <div className="mb-3">
          <span className="badge bg-secondary bg-opacity-10 text-secondary px-3 py-2" style={{ fontSize: '0.78rem' }}>
            <i className="bi bi-geo-alt me-1" />
            {viewingLabel}
          </span>
        </div>
      )}

      {/* Summary cards */}
      <div className="row g-3 mb-4">
        <div className="col-sm-4">
          <StatCard icon="bi-cart3" label="Total Sales" value={fmt(totalAll)} color="#4361ee" />
        </div>
        <div className="col-sm-4">
          <StatCard icon="bi-shop" label="Shop Sales" value={fmt(totalShop)} color="#06d6a0" />
        </div>
        <div className="col-sm-4">
          <StatCard icon="bi-fuel-pump" label="Fuel Sales" value={fmt(totalFuel)} color="#f72585" />
        </div>
      </div>

      {/* Sales trend line chart */}
      <div className="data-card mb-4">
        <div className="card-header-bar">
          <h6 className="card-title">Daily Sales — Last 7 Days</h6>
        </div>
        <div className="p-3">
          <DaySalesChart shopData={data.shopSalesByDay} fuelData={data.fuelSalesByDay} />
        </div>
      </div>

      {/* Department split pie charts */}
      <div className="data-card">
        <div className="card-header-bar">
          <h6 className="card-title">Department Split — Last 7 Days</h6>
        </div>
        <div className="p-3 d-flex gap-4 flex-wrap justify-content-around">
          {data.shopDepartmentSplit.length === 0
            ? <p className="text-muted small mb-0">No shop sales data for this period.</p>
            : <DeptPieChart data={data.shopDepartmentSplit} title="Shop Sales" />}
          {data.fuelDepartmentSplit.length === 0
            ? <p className="text-muted small mb-0">No fuel sales data for this period.</p>
            : <DeptPieChart data={data.fuelDepartmentSplit} title="Fuel Sales" />}
        </div>
      </div>
    </div>
  )
}
