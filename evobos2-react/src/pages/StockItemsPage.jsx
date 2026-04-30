import { useState, useEffect, useCallback } from 'react'
import { useNavigate, useSearchParams } from 'react-router-dom'
import { get } from '../api'

export default function StockItemsPage() {
  const [searchParams] = useSearchParams()
  const [search, setSearch] = useState(searchParams.get('search') || '')
  const [query, setQuery] = useState(searchParams.get('search') || '')
  const [data, setData] = useState(null)
  const [page, setPage] = useState(1)
  const [loading, setLoading] = useState(false)
  const [error, setError] = useState(null)
  const navigate = useNavigate()

  // Sync with topbar search
  useEffect(() => {
    const s = searchParams.get('search') || ''
    setSearch(s)
    setQuery(s)
    setPage(1)
  }, [searchParams])

  const load = useCallback(async () => {
    setLoading(true)
    setError(null)
    try {
      const qs = new URLSearchParams({ page, pageSize: 50 })
      if (query) qs.set('search', query)
      setData(await get(`/stockitems?${qs}`))
    } catch (e) {
      setError(e.message)
    } finally {
      setLoading(false)
    }
  }, [query, page])

  useEffect(() => { load() }, [load])

  const handleSearch = e => {
    e.preventDefault()
    setPage(1)
    setQuery(search)
  }

  const statusBadge = status => status === 1
    ? <span className="badge bg-success bg-opacity-10 text-success">Active</span>
    : <span className="badge bg-secondary bg-opacity-10 text-secondary">Inactive</span>

  return (
    <div>
      {/* Page header */}
      <div className="d-flex align-items-center justify-content-between mb-4">
        <div>
          <h4 className="fw-bold mb-0" style={{ color: '#0f1629' }}>Stock Items</h4>
          <p className="text-muted small mb-0">Browse and search the EvoBos2 product catalogue</p>
        </div>
        {data && <span className="badge bg-primary bg-opacity-10 text-primary px-3 py-2">{data.total.toLocaleString()} items</span>}
      </div>

      <div className="data-card">
        <div className="card-header-bar">
          <h6 className="card-title">All Items</h6>
          <form onSubmit={handleSearch} className="d-flex gap-2">
            <div className="input-group" style={{ width: 300 }}>
              <span className="input-group-text bg-light border-end-0"><i className="bi bi-search text-muted" /></span>
              <input
                type="text"
                className="form-control border-start-0 ps-0"
                placeholder="ID, description..."
                value={search}
                onChange={e => setSearch(e.target.value)}
              />
            </div>
            <button className="btn btn-primary btn-sm px-3" type="submit">Search</button>
            {query && <button className="btn btn-outline-secondary btn-sm" type="button" onClick={() => { setSearch(''); setQuery(''); setPage(1) }}>Clear</button>}
          </form>
        </div>

        {error && <div className="alert alert-danger m-3">{error}</div>}

        {loading && (
          <div className="text-center py-5">
            <div className="spinner-border text-primary" role="status" />
            <p className="text-muted mt-2 small">Loading items...</p>
          </div>
        )}

        {!loading && data && (
          <>
            <div className="table-responsive">
              <table className="table table-hover mb-0">
                <thead>
                  <tr>
                    <th>Item ID</th>
                    <th>Description</th>
                    <th className="d-none d-md-table-cell">Department</th>
                    <th className="text-end">Retail</th>
                    <th className="text-end d-none d-lg-table-cell">Cost</th>
                    <th className="d-none d-sm-table-cell">Status</th>
                  </tr>
                </thead>
                <tbody>
                  {data.items.map((item, i) => (
                    <tr key={item.itemId || i} onClick={() => navigate(`/items/${encodeURIComponent(item.itemId)}`)}>
                      <td><code className="text-primary fw-semibold">{item.itemId}</code></td>
                      <td>
                        <div className="fw-medium">{item.itemDescription}</div>
                        {item.extraDescription && <div className="text-muted small">{item.extraDescription}</div>}
                      </td>
                      <td className="d-none d-md-table-cell">
                        <span className="badge bg-light text-dark border">{item.departmentId || '—'}</span>
                      </td>
                      <td className="text-end fw-semibold">
                        {item.retail != null ? `£${item.retail.toFixed(2)}` : <span className="text-muted">—</span>}
                      </td>
                      <td className="text-end d-none d-lg-table-cell text-muted">
                        {item.unitCost != null ? `£${item.unitCost.toFixed(3)}` : '—'}
                      </td>
                      <td className="d-none d-sm-table-cell">{statusBadge(item.itemStatus)}</td>
                    </tr>
                  ))}
                </tbody>
              </table>
            </div>

            {/* Pagination */}
            <div className="d-flex align-items-center justify-content-between px-3 py-3 border-top">
              <small className="text-muted">
                Showing {((page - 1) * 50) + 1}–{Math.min(page * 50, data.total)} of {data.total.toLocaleString()}
              </small>
              <nav>
                <ul className="pagination pagination-sm mb-0">
                  <li className={`page-item${page === 1 ? ' disabled' : ''}`}>
                    <button className="page-link" onClick={() => setPage(p => p - 1)}>‹</button>
                  </li>
                  <li className="page-item active">
                    <span className="page-link">{page}</span>
                  </li>
                  <li className={`page-item${page * 50 >= data.total ? ' disabled' : ''}`}>
                    <button className="page-link" onClick={() => setPage(p => p + 1)}>›</button>
                  </li>
                </ul>
              </nav>
            </div>
          </>
        )}
      </div>
    </div>
  )
}
