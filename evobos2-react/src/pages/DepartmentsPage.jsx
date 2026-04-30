import { useState, useEffect } from 'react'
import { get } from '../api'

export default function DepartmentsPage() {
  const [data, setData] = useState(null)
  const [loading, setLoading] = useState(true)
  const [error, setError] = useState(null)
  const [search, setSearch] = useState('')

  useEffect(() => {
    get('/stockdepartments').then(setData).catch(e => setError(e.message)).finally(() => setLoading(false))
  }, [])

  const filtered = data
    ? data.filter(d => !search || d.departmentDescription.toLowerCase().includes(search.toLowerCase()) || d.departmentId.toLowerCase().includes(search.toLowerCase()))
    : []

  return (
    <div>
      <div className="d-flex align-items-center justify-content-between mb-4">
        <div>
          <h4 className="fw-bold mb-0" style={{ color: '#0f1629' }}>Stock Departments</h4>
          <p className="text-muted small mb-0">All product departments and their tax configurations</p>
        </div>
        {data && <span className="badge bg-primary bg-opacity-10 text-primary px-3 py-2">{data.length} departments</span>}
      </div>

      <div className="data-card">
        <div className="card-header-bar">
          <h6 className="card-title">Departments</h6>
          <input
            type="text"
            className="form-control form-control-sm"
            style={{ width: 220 }}
            placeholder="Search departments..."
            value={search}
            onChange={e => setSearch(e.target.value)}
          />
        </div>

        {error && <div className="alert alert-danger m-3">{error}</div>}

        {loading ? (
          <div className="text-center py-5"><div className="spinner-border text-primary" /></div>
        ) : (
          <div className="table-responsive">
            <table className="table mb-0">
              <thead>
                <tr>
                  <th>ID</th>
                  <th>Description</th>
                  <th className="d-none d-md-table-cell">Tax Scheme</th>
                  <th className="d-none d-md-table-cell">Tax ID</th>
                  <th className="d-none d-lg-table-cell">APACS</th>
                  <th className="text-center">Fuel</th>
                  <th className="text-end d-none d-sm-table-cell">Req. Margin</th>
                </tr>
              </thead>
              <tbody>
                {filtered.map(dept => (
                  <tr key={dept.departmentId}>
                    <td><code className="text-primary fw-semibold">{dept.departmentId}</code></td>
                    <td className="fw-medium">{dept.departmentDescription}</td>
                    <td className="d-none d-md-table-cell text-muted">{dept.taxSchemeId}</td>
                    <td className="d-none d-md-table-cell text-muted">{dept.taxId}</td>
                    <td className="d-none d-lg-table-cell text-muted">{dept.apacsCode}</td>
                    <td className="text-center">
                      {dept.fuel
                        ? <span className="badge bg-warning text-dark"><i className="bi bi-fuel-pump" /> Fuel</span>
                        : <span className="text-muted">—</span>}
                    </td>
                    <td className="text-end d-none d-sm-table-cell">
                      {dept.requiredMargin != null
                        ? <span className="badge bg-light text-dark border">{dept.requiredMargin}%</span>
                        : <span className="text-muted">—</span>}
                    </td>
                  </tr>
                ))}
              </tbody>
            </table>
          </div>
        )}
      </div>
    </div>
  )
}
