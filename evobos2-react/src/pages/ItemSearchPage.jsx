import { useState, useEffect, useCallback, useRef } from 'react'
import { useNavigate } from 'react-router-dom'
import { get } from '../api'

const FILTER_OPTIONS = [
  { value: '', label: 'All Items' },
  { value: 'active', label: 'Active Items' },
  { value: 'inactive', label: 'Inactive Items' },
]

const PAGE_SIZE = 10
const CACHE_KEY = 'itemSearchState'

export default function ItemSearchPage() {
  const navigate = useNavigate()

  const [initialState] = useState(() => {
    try { return JSON.parse(sessionStorage.getItem(CACHE_KEY)) ?? null }
    catch { return null }
  })

  const skipInitialLoad = useRef(!!initialState)

  const [searchInput, setSearchInput] = useState(initialState?.searchInput ?? '')
  const [query, setQuery] = useState(initialState?.query ?? '')
  const [filterBy, setFilterBy] = useState(initialState?.filterBy ?? '')
  const [filterResults, setFilterResults] = useState(initialState?.filterResults ?? '')
  const [hideDel, setHideDel] = useState(initialState?.hideDel ?? true)
  const [department, setDepartment] = useState(initialState?.department ?? '')
  const [data, setData] = useState(initialState?.data ?? null)
  const [page, setPage] = useState(initialState?.page ?? 1)
  const [loading, setLoading] = useState(false)
  const [error, setError] = useState(null)

  const load = useCallback(async () => {
    if (skipInitialLoad.current) {
      skipInitialLoad.current = false
      return
    }
    setLoading(true)
    setError(null)
    try {
      const qs = new URLSearchParams({ page, pageSize: PAGE_SIZE })
      if (query) qs.set('search', query)
      if (filterBy === 'active') qs.set('status', '1')
      if (filterBy === 'inactive') qs.set('status', '0')
      const result = await get(`/stockitems?${qs}`)
      if (filterResults.trim()) {
        const term = filterResults.trim().toLowerCase()
        result.items = result.items.filter(i =>
          (i.itemDescription || '').toLowerCase().includes(term)
        )
      }
      setData(result)
    } catch (e) {
      setError(e.message)
    } finally {
      setLoading(false)
    }
  }, [query, page, filterBy, filterResults])

  useEffect(() => { load() }, [load])

  const handleSearch = e => {
    e.preventDefault()
    sessionStorage.removeItem(CACHE_KEY)
    setPage(1)
    setQuery(searchInput)
  }

  const navigateToItem = (itemId) => {
    sessionStorage.setItem(CACHE_KEY, JSON.stringify({
      searchInput, query, filterBy, filterResults, hideDel, department, data, page,
    }))
    navigate(`/stock-card/${encodeURIComponent(itemId)}`)
  }

  const totalPages = data ? Math.ceil(data.total / PAGE_SIZE) : 1

  return (
    <div>
      {/* Page header */}
      <div className="d-flex align-items-start justify-content-between mb-4">
        <div>
          <h4 className="fw-bold mb-0" style={{ color: '#0f1629' }}>
            <i className="bi bi-search me-2" />Search Stock Items
          </h4>
          <p className="text-muted small mb-0">Search for existing stock items</p>
        </div>
      </div>

      <div className="d-flex gap-3 align-items-start">
        {/* ── Left filter sidebar ──────────────────────────── */}
        <div style={{ width: 220, flexShrink: 0 }}>
          <div className="data-card">
            <div className="card-header-bar" style={{ cursor: 'default' }}>
              <h6 className="card-title mb-0">Filter By</h6>
              <i className="bi bi-chevron-up text-muted" style={{ fontSize: '0.8rem' }} />
            </div>
            <div style={{ padding: '16px' }}>
              <div className="mb-3">
                <label className="scc-label">Filter By</label>
                <select
                  className="form-select form-select-sm"
                  value={filterBy}
                  onChange={e => { setFilterBy(e.target.value); setPage(1) }}
                >
                  {FILTER_OPTIONS.map(o => (
                    <option key={o.value} value={o.value}>{o.label}</option>
                  ))}
                </select>
              </div>

              <div className="mb-3">
                <label className="scc-label">Filter Results</label>
                <input
                  type="text"
                  className="form-control form-control-sm"
                  value={filterResults}
                  onChange={e => { setFilterResults(e.target.value); setPage(1) }}
                />
              </div>

              <div className="form-check mb-3">
                <input
                  className="form-check-input"
                  type="checkbox"
                  id="hideDel"
                  checked={hideDel}
                  onChange={e => setHideDel(e.target.checked)}
                />
                <label className="form-check-label" htmlFor="hideDel" style={{ fontSize: '0.8rem', color: '#2d3748' }}>
                  Hide Items marked for deletion
                </label>
              </div>

              {data && (
                <p className="text-muted mb-0" style={{ fontSize: '0.75rem', textAlign: 'right' }}>
                  Showing: {Math.min((page - 1) * PAGE_SIZE + data.items.length, data.total)} / {data.total.toLocaleString()}
                </p>
              )}
            </div>
          </div>
        </div>

        {/* ── Main content ─────────────────────────────────── */}
        <div style={{ flex: 1, minWidth: 0 }}>
          {/* Search bar */}
          <div className="data-card mb-3">
            <div style={{ padding: '16px 20px' }}>
              <div className="row g-3 align-items-end">
                <div className="col-sm-7">
                  <label className="scc-label">Item Search</label>
                  <form onSubmit={handleSearch} className="d-flex gap-2">
                    <div className="input-group">
                      <input
                        type="text"
                        className="form-control"
                        placeholder="Search by PLU, description, barcode..."
                        value={searchInput}
                        onChange={e => setSearchInput(e.target.value)}
                        autoFocus
                      />
                      {searchInput && (
                        <button
                          type="button"
                          className="btn btn-outline-secondary"
                          onClick={() => { setSearchInput(''); setQuery(''); setPage(1) }}
                        >
                          <i className="bi bi-x" />
                        </button>
                      )}
                    </div>
                    <button className="btn btn-primary px-3" type="submit">
                      <i className="bi bi-upc-scan me-1" />Scan
                    </button>
                  </form>
                </div>
                <div className="col-sm-5">
                  <label className="scc-label">Sales Department</label>
                  <select
                    className="form-select"
                    value={department}
                    onChange={e => setDepartment(e.target.value)}
                  >
                    <option value="">Select Sales Department</option>
                  </select>
                </div>
              </div>
            </div>
          </div>

          {/* Results table */}
          <div className="data-card">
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
                        <th>PLU Code</th>
                        <th>Description</th>
                        <th>Item Size</th>
                        <th>Price</th>
                        <th></th>
                      </tr>
                    </thead>
                    <tbody>
                      {data.items.length === 0 && (
                        <tr>
                          <td colSpan={5} className="text-center text-muted py-4">
                            No items found
                          </td>
                        </tr>
                      )}
                      {data.items.map((item, i) => (
                        <tr
                          key={item.itemId || i}
                          onClick={() => navigateToItem(item.itemId)}
                        >
                          <td>
                            <span
                              className="badge text-white fw-semibold px-2 py-1"
                              style={{ background: '#5a7ba5', fontSize: '0.8rem', fontFamily: 'monospace' }}
                            >
                              {item.itemId}
                            </span>
                          </td>
                          <td className="fw-medium">{item.itemDescription}</td>
                          <td className="text-muted">{item.extraDescription || '—'}</td>
                          <td className="fw-semibold">
                            {item.retail != null ? `£${item.retail.toFixed(2)}` : <span className="text-muted">—</span>}
                          </td>
                          <td className="text-end">
                            <button
                              className="btn btn-sm btn-primary"
                              onClick={e => {
                                e.stopPropagation()
                                navigateToItem(item.itemId)
                              }}
                            >
                              <i className="bi bi-tag me-1" />Request Label
                            </button>
                          </td>
                        </tr>
                      ))}
                    </tbody>
                  </table>
                </div>

                {/* Pagination */}
                {totalPages > 1 && (
                  <div className="d-flex justify-content-center py-3 border-top">
                    <nav>
                      <ul className="pagination pagination-sm mb-0">
                        <li className={`page-item${page === 1 ? ' disabled' : ''}`}>
                          <button className="page-link" onClick={() => setPage(p => p - 1)}>‹</button>
                        </li>
                        {Array.from({ length: Math.min(totalPages, 5) }, (_, i) => {
                          const p = i + 1
                          return (
                            <li key={p} className={`page-item${page === p ? ' active' : ''}`}>
                              <button className="page-link" onClick={() => setPage(p)}>{p}</button>
                            </li>
                          )
                        })}
                        {totalPages > 5 && <li className="page-item disabled"><span className="page-link">…</span></li>}
                        <li className={`page-item${page >= totalPages ? ' disabled' : ''}`}>
                          <button className="page-link" onClick={() => setPage(p => p + 1)}>›</button>
                        </li>
                      </ul>
                    </nav>
                  </div>
                )}
              </>
            )}
          </div>
        </div>
      </div>
    </div>
  )
}
