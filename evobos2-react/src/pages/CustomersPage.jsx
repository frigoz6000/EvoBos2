import { useState, useEffect, useCallback } from 'react'
import { get } from '../api'

export default function CustomersPage() {
  const [search, setSearch] = useState('')
  const [query, setQuery] = useState('')
  const [data, setData] = useState(null)
  const [page, setPage] = useState(1)
  const [loading, setLoading] = useState(false)
  const [error, setError] = useState(null)

  const load = useCallback(async () => {
    setLoading(true); setError(null)
    try {
      const qs = new URLSearchParams({ page, pageSize: 50 })
      if (query) qs.set('search', query)
      setData(await get(`/customers?${qs}`))
    } catch (e) { setError(e.message) }
    finally { setLoading(false) }
  }, [query, page])

  useEffect(() => { load() }, [load])

  return (
    <div>
      <div className="d-flex align-items-center justify-content-between mb-4">
        <div>
          <h4 className="fw-bold mb-0" style={{ color: '#0f1629' }}>Customers</h4>
          <p className="text-muted small mb-0">Customer accounts registered in EvoBos2</p>
        </div>
        {data && <span className="badge bg-primary bg-opacity-10 text-primary px-3 py-2">{data.total.toLocaleString()} customers</span>}
      </div>

      <div className="data-card">
        <div className="card-header-bar">
          <h6 className="card-title">All Customers</h6>
          <form className="d-flex gap-2" onSubmit={e => { e.preventDefault(); setPage(1); setQuery(search) }}>
            <div className="input-group" style={{ width: 280 }}>
              <span className="input-group-text bg-light border-end-0"><i className="bi bi-search text-muted" /></span>
              <input
                type="text"
                className="form-control border-start-0 ps-0"
                placeholder="Name, email, phone..."
                value={search}
                onChange={e => setSearch(e.target.value)}
              />
            </div>
            <button className="btn btn-primary btn-sm px-3" type="submit">Search</button>
            {query && <button className="btn btn-outline-secondary btn-sm" type="button" onClick={() => { setSearch(''); setQuery(''); setPage(1) }}>Clear</button>}
          </form>
        </div>

        {error && <div className="alert alert-danger m-3">{error}</div>}

        {loading ? (
          <div className="text-center py-5"><div className="spinner-border text-primary" /></div>
        ) : data && (
          <>
            <div className="table-responsive">
              <table className="table table-hover mb-0">
                <thead>
                  <tr>
                    <th style={{ width: 80 }}>ID</th>
                    <th>Name</th>
                    <th className="d-none d-md-table-cell">Email</th>
                    <th className="d-none d-sm-table-cell">Phone</th>
                  </tr>
                </thead>
                <tbody>
                  {data.items.map(c => (
                    <tr key={c.customerId}>
                      <td><span className="badge bg-secondary bg-opacity-10 text-dark">{c.customerId}</span></td>
                      <td className="fw-medium">{c.customerName}</td>
                      <td className="d-none d-md-table-cell text-muted">{c.email ?? <span className="text-muted">—</span>}</td>
                      <td className="d-none d-sm-table-cell text-muted">{c.phone ?? <span className="text-muted">—</span>}</td>
                    </tr>
                  ))}
                  {data.items.length === 0 && (
                    <tr>
                      <td colSpan={4} className="text-center py-4 text-muted">
                        <i className="bi bi-people fs-3 d-block mb-2" />
                        No customers found
                      </td>
                    </tr>
                  )}
                </tbody>
              </table>
            </div>
            <div className="d-flex align-items-center justify-content-between px-3 py-3 border-top">
              <small className="text-muted">
                {data.total > 0 ? `${((page-1)*50)+1}–${Math.min(page*50, data.total)} of ${data.total.toLocaleString()}` : 'No results'}
              </small>
              <nav>
                <ul className="pagination pagination-sm mb-0">
                  <li className={`page-item${page === 1 ? ' disabled' : ''}`}><button className="page-link" onClick={() => setPage(p => p - 1)}>‹</button></li>
                  <li className="page-item active"><span className="page-link">{page}</span></li>
                  <li className={`page-item${page * 50 >= data.total ? ' disabled' : ''}`}><button className="page-link" onClick={() => setPage(p => p + 1)}>›</button></li>
                </ul>
              </nav>
            </div>
          </>
        )}
      </div>
    </div>
  )
}
