import { useState, useEffect, useCallback } from 'react'
import { get } from '../api'

export default function SalesByItemPage() {
  const [itemId, setItemId] = useState('')
  const [query, setQuery] = useState('')
  const [data, setData] = useState(null)
  const [page, setPage] = useState(1)
  const [loading, setLoading] = useState(false)
  const [error, setError] = useState(null)

  const load = useCallback(async () => {
    setLoading(true); setError(null)
    try {
      const qs = new URLSearchParams({ page, pageSize: 50 })
      if (query) qs.set('itemId', query)
      setData(await get(`/salesbyitem?${qs}`))
    } catch (e) { setError(e.message) }
    finally { setLoading(false) }
  }, [query, page])

  useEffect(() => { load() }, [load])

  return (
    <div>
      <div className="d-flex align-items-center justify-content-between mb-4">
        <div>
          <h4 className="fw-bold mb-0" style={{ color: '#0f1629' }}>Sales by Item</h4>
          <p className="text-muted small mb-0">Aggregated sales data from EvoBos2</p>
        </div>
        {data && <span className="badge bg-primary bg-opacity-10 text-primary px-3 py-2">{data.total.toLocaleString()} records</span>}
      </div>

      <div className="data-card">
        <div className="card-header-bar">
          <h6 className="card-title">Sales Aggregates</h6>
          <form className="d-flex gap-2" onSubmit={e => { e.preventDefault(); setPage(1); setQuery(itemId) }}>
            <input
              type="text"
              className="form-control form-control-sm"
              placeholder="Filter by Item ID..."
              style={{ width: 200 }}
              value={itemId}
              onChange={e => setItemId(e.target.value)}
            />
            <button className="btn btn-primary btn-sm">Filter</button>
            {query && <button className="btn btn-outline-secondary btn-sm" type="button" onClick={() => { setItemId(''); setQuery(''); setPage(1) }}>Clear</button>}
          </form>
        </div>

        {error && <div className="alert alert-danger m-3">{error}</div>}

        {loading ? (
          <div className="text-center py-5"><div className="spinner-border text-primary" /></div>
        ) : data && (
          <>
            <div className="table-responsive">
              <table className="table mb-0">
                <thead>
                  <tr>
                    <th>Item ID</th>
                    <th className="d-none d-sm-table-cell">Date ID</th>
                    <th className="d-none d-md-table-cell">Period</th>
                    <th className="text-end">Qty Sold</th>
                    <th className="text-end">Ex Tax</th>
                    <th className="text-end">Inc Tax</th>
                    <th className="text-end d-none d-lg-table-cell">Cost</th>
                  </tr>
                </thead>
                <tbody>
                  {data.items.map((row, i) => (
                    <tr key={i}>
                      <td><code className="text-primary fw-semibold">{row.itemId}</code></td>
                      <td className="d-none d-sm-table-cell text-muted">{row.dateId}</td>
                      <td className="d-none d-md-table-cell"><span className="badge bg-light text-dark border">{row.periodId}</span></td>
                      <td className="text-end">{row.saleQuantity?.toFixed(2) ?? '—'}</td>
                      <td className="text-end">£{row.saleExTaxAmount?.toFixed(2) ?? '—'}</td>
                      <td className="text-end fw-semibold">£{row.saleIncTaxAmount?.toFixed(2) ?? '—'}</td>
                      <td className="text-end text-muted d-none d-lg-table-cell">£{row.saleCost?.toFixed(3) ?? '—'}</td>
                    </tr>
                  ))}
                </tbody>
              </table>
            </div>
            <div className="d-flex align-items-center justify-content-between px-3 py-3 border-top">
              <small className="text-muted">Page {page} of {Math.ceil(data.total / 50)}</small>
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
