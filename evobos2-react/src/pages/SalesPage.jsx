import { useState, useEffect, useCallback } from 'react'
import { get } from '../api'

export default function SalesPage() {
  const [from, setFrom] = useState('')
  const [to, setTo] = useState('')
  const [data, setData] = useState(null)
  const [page, setPage] = useState(1)
  const [loading, setLoading] = useState(false)
  const [error, setError] = useState(null)
  const [expandedId, setExpandedId] = useState(null)
  const [txDetail, setTxDetail] = useState({})
  const [detailLoading, setDetailLoading] = useState(null)

  const load = useCallback(async () => {
    setLoading(true); setError(null)
    try {
      const qs = new URLSearchParams({ page, pageSize: 50 })
      if (from) qs.set('from', from)
      if (to) qs.set('to', to)
      setData(await get(`/salestransactions?${qs}`))
    } catch (e) { setError(e.message) }
    finally { setLoading(false) }
  }, [from, to, page])

  useEffect(() => { load() }, [load])

  const toggleExpand = async id => {
    if (expandedId === id) { setExpandedId(null); return }
    setExpandedId(id)
    if (!txDetail[id]) {
      setDetailLoading(id)
      try {
        const detail = await get(`/salestransactions/${id}`)
        setTxDetail(prev => ({ ...prev, [id]: detail }))
      } finally { setDetailLoading(null) }
    }
  }

  return (
    <div>
      <div className="d-flex align-items-center justify-content-between mb-4">
        <div>
          <h4 className="fw-bold mb-0" style={{ color: '#0f1629' }}>Sales Transactions</h4>
          <p className="text-muted small mb-0">Click any row to expand lines and payment details</p>
        </div>
        {data && <span className="badge bg-primary bg-opacity-10 text-primary px-3 py-2">{data.total.toLocaleString()} transactions</span>}
      </div>

      <div className="data-card mb-4">
        <div className="card-header-bar">
          <h6 className="card-title">Filter by Date</h6>
          <div className="d-flex gap-2 align-items-center flex-wrap">
            <div className="d-flex align-items-center gap-2">
              <label className="text-muted small mb-0">From</label>
              <input type="date" className="form-control form-control-sm" style={{ width: 160 }}
                value={from} onChange={e => { setFrom(e.target.value); setPage(1) }} />
            </div>
            <div className="d-flex align-items-center gap-2">
              <label className="text-muted small mb-0">To</label>
              <input type="date" className="form-control form-control-sm" style={{ width: 160 }}
                value={to} onChange={e => { setTo(e.target.value); setPage(1) }} />
            </div>
            {(from || to) && (
              <button className="btn btn-outline-secondary btn-sm" onClick={() => { setFrom(''); setTo(''); setPage(1) }}>
                <i className="bi bi-x" /> Clear
              </button>
            )}
          </div>
        </div>
      </div>

      {error && <div className="alert alert-danger">{error}</div>}

      <div className="data-card">
        {loading ? (
          <div className="text-center py-5">
            <div className="spinner-border text-primary" role="status" />
          </div>
        ) : data && (
          <>
            <div className="table-responsive">
              <table className="table table-hover mb-0">
                <thead>
                  <tr>
                    <th>Transaction ID</th>
                    <th>Business Day</th>
                    <th className="d-none d-md-table-cell">Store</th>
                    <th className="d-none d-lg-table-cell">Workstation</th>
                    <th className="d-none d-sm-table-cell text-end">Sequence</th>
                    <th style={{ width: 40 }}></th>
                  </tr>
                </thead>
                <tbody>
                  {data.items.map(tx => (
                    <>
                      <tr key={tx.transactionId}
                        onClick={() => toggleExpand(tx.transactionId)}
                        className={expandedId === tx.transactionId ? 'table-active' : ''}>
                        <td><code className="text-primary fw-semibold">#{tx.transactionId}</code></td>
                        <td className="fw-medium">{tx.businessDay}</td>
                        <td className="d-none d-md-table-cell text-muted">{tx.storeId}</td>
                        <td className="d-none d-lg-table-cell text-muted">{tx.workStationId}</td>
                        <td className="d-none d-sm-table-cell text-end text-muted">{tx.sequenceNumber}</td>
                        <td className="text-center">
                          {detailLoading === tx.transactionId
                            ? <div className="spinner-border spinner-border-sm text-primary" />
                            : <i className={`bi bi-chevron-${expandedId === tx.transactionId ? 'up' : 'down'} text-muted`} />}
                        </td>
                      </tr>
                      {expandedId === tx.transactionId && txDetail[tx.transactionId] && (
                        <tr key={`detail-${tx.transactionId}`}>
                          <td colSpan={6} className="p-0">
                            <div className="bg-light border-top border-bottom p-3">
                              <div className="row g-3">
                                <div className="col-md-8">
                                  <p className="fw-semibold small mb-2 text-muted text-uppercase" style={{ fontSize: '0.7rem', letterSpacing: '0.06em' }}>Line Items</p>
                                  {txDetail[tx.transactionId].salesTransactionLines?.length > 0 ? (
                                    <table className="table table-sm bg-white rounded mb-0">
                                      <thead>
                                        <tr>
                                          <th>Item</th>
                                          <th className="d-none d-sm-table-cell">Description</th>
                                          <th className="text-end">Qty</th>
                                          <th className="text-end">Inc Tax</th>
                                        </tr>
                                      </thead>
                                      <tbody>
                                        {txDetail[tx.transactionId].salesTransactionLines.map((l, i) => (
                                          <tr key={i}>
                                            <td><code className="text-primary">{l.itemId}</code></td>
                                            <td className="d-none d-sm-table-cell text-muted small">{l.itemDescription}</td>
                                            <td className="text-end">{l.quantitySold}</td>
                                            <td className="text-end fw-semibold">£{l.saleIncTaxAmount?.toFixed(2)}</td>
                                          </tr>
                                        ))}
                                      </tbody>
                                    </table>
                                  ) : <p className="text-muted small mb-0">No line items</p>}
                                </div>
                                <div className="col-md-4">
                                  <p className="fw-semibold small mb-2 text-muted text-uppercase" style={{ fontSize: '0.7rem', letterSpacing: '0.06em' }}>Payments</p>
                                  {txDetail[tx.transactionId].salesTransactionPayments?.length > 0 ? (
                                    <table className="table table-sm bg-white rounded mb-0">
                                      <thead><tr><th>Tender</th><th className="text-end">Amount</th></tr></thead>
                                      <tbody>
                                        {txDetail[tx.transactionId].salesTransactionPayments.map((p, i) => (
                                          <tr key={i}>
                                            <td><span className="badge bg-info bg-opacity-10 text-info">{p.tenderDescription || p.tenderId}</span></td>
                                            <td className="text-end fw-semibold">£{p.paymentAmount?.toFixed(2)}</td>
                                          </tr>
                                        ))}
                                      </tbody>
                                    </table>
                                  ) : <p className="text-muted small mb-0">No payments</p>}
                                </div>
                              </div>
                            </div>
                          </td>
                        </tr>
                      )}
                    </>
                  ))}
                </tbody>
              </table>
            </div>

            <div className="d-flex align-items-center justify-content-between px-3 py-3 border-top">
              <small className="text-muted">Page {page} of {Math.ceil(data.total / 50)}</small>
              <nav>
                <ul className="pagination pagination-sm mb-0">
                  <li className={`page-item${page === 1 ? ' disabled' : ''}`}>
                    <button className="page-link" onClick={() => setPage(p => p - 1)}>‹</button>
                  </li>
                  <li className="page-item active"><span className="page-link">{page}</span></li>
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
