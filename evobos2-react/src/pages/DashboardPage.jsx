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
  // Merge shop and fuel by date for a single LineChart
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

export default function DashboardPage() {
  const [data, setData] = useState(null)
  const [loading, setLoading] = useState(true)
  const [error, setError] = useState(null)

  useEffect(() => {
    get('/dashboard')
      .then(setData)
      .catch(e => setError(e.message))
      .finally(() => setLoading(false))
  }, [])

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
      <div className="mb-4">
        <h4 className="fw-bold mb-0" style={{ color: '#0f1629' }}>Dashboard</h4>
        <p className="text-muted small mb-0">Last 7 days snapshot</p>
      </div>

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
