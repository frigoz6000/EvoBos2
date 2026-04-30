import { useState, useEffect } from 'react'
import { useParams, useNavigate } from 'react-router-dom'
import { get } from '../api'

export default function ItemDetailPage() {
  const { itemId } = useParams()
  const navigate = useNavigate()
  const [item, setItem] = useState(null)
  const [barcodes, setBarcodes] = useState([])
  const [movements, setMovements] = useState(null)
  const [supplierItems, setSupplierItems] = useState([])
  const [loading, setLoading] = useState(true)
  const [error, setError] = useState(null)

  useEffect(() => {
    async function load() {
      setLoading(true)
      setError(null)
      try {
        const [itemData, barcodeData, movData, supplierData] = await Promise.all([
          get(`/stockitems/${encodeURIComponent(itemId)}`),
          get(`/stockbarcodes/byitem/${encodeURIComponent(itemId)}`),
          get(`/stockmovements?itemId=${encodeURIComponent(itemId)}&pageSize=6`),
          get(`/stocksupplieritems?itemId=${encodeURIComponent(itemId)}&pageSize=20`)
        ])
        setItem(itemData)
        setBarcodes(barcodeData)
        setMovements(movData)
        setSupplierItems(supplierData.items)
      } catch (e) {
        setError(e.message)
      } finally {
        setLoading(false)
      }
    }
    load()
  }, [itemId])

  if (loading) return (
    <div className="text-center py-5">
      <div className="spinner-border text-primary" role="status" />
      <p className="text-muted mt-2">Loading stock card...</p>
    </div>
  )
  if (error) return <div className="alert alert-danger">{error}</div>
  if (!item) return <div className="alert alert-warning">Item not found.</div>

  const isActive = item.itemStatus === 1
  const margin = item.retail && item.unitCost && item.retail > 0
    ? (((item.retail - item.unitCost) / item.retail) * 100).toFixed(1)
    : null

  return (
    <div>
      {/* ── Stock Card ─────────────────────────────────────── */}
      <div className="stock-card mb-4">
        {/* Compact blue header bar */}
        <div className="isc-blue-bar">
          <div className="isc-blue-bar-left">
            <button className="isc-back-btn" onClick={() => navigate(-1)} type="button">
              <i className="bi bi-arrow-left me-1" />Stock Items
            </button>
            <div className="isc-title-group">
              <span className="isc-plu-badge">{item.itemId}</span>
              <span className="isc-item-name">{item.itemDescription}</span>
              {item.extraDescription && (
                <span className="isc-item-extra">{item.extraDescription}</span>
              )}
            </div>
          </div>
          <div className="isc-blue-bar-right">
            <div className="isc-stat">
              <span className="isc-stat-label">Retail</span>
              <span className="isc-stat-value">{item.retail != null ? `£${item.retail.toFixed(2)}` : '—'}</span>
            </div>
            <div className="isc-stat-divider" />
            <div className="isc-stat">
              <span className="isc-stat-label">Unit Cost</span>
              <span className="isc-stat-value">{item.unitCost != null ? `£${item.unitCost.toFixed(4)}` : '—'}</span>
            </div>
            <div className="isc-stat-divider" />
            <div className="isc-stat">
              <span className="isc-stat-label">Margin</span>
              <span className="isc-stat-value isc-stat-margin">
                {margin != null ? `${margin}%` : (item.margin != null ? `${item.margin}%` : '—')}
              </span>
            </div>
            <div className="isc-stat-divider" />
            <span className={`isc-status-badge ${isActive ? 'isc-status-active' : 'isc-status-inactive'}`}>
              <i className={`bi bi-${isActive ? 'check-circle' : 'x-circle'} me-1`} />
              {isActive ? 'Active' : 'Inactive'}
            </span>
          </div>
        </div>

        {/* Item details */}
        <div className="stock-card-body border-bottom pb-4">
          <p className="section-title">Item Details</p>
          <div className="row g-2">
            {[
              ['Tax Scheme', item.taxSchemeId ?? '—'],
              ['Tax ID', item.taxId ?? '—'],
              ['Min Stock', item.minStock ?? '—'],
              ['Sales Type', item.salesType ?? '—'],
              ['Stock Type', item.stockType ?? '—'],
              ['Min Sell Age', item.minSellAge ? `${item.minSellAge} yrs` : '—'],
              ['Auth Sale', item.authSale ? 'Yes' : 'No'],
              ['Allow Return', item.allowReturn ? 'Yes' : 'No'],
              ['Staff Discount', item.allowStaffDiscount ? 'Yes' : 'No'],
              ['Weight Req', item.weightReq ? 'Yes' : 'No'],
            ].map(([label, value]) => (
              <div className="col-6 col-md-4 col-lg-3" key={label}>
                <div className="d-flex flex-column px-2 py-1">
                  <span className="text-muted" style={{ fontSize: '0.7rem', textTransform: 'uppercase', letterSpacing: '0.05em', fontWeight: 600 }}>{label}</span>
                  <span className="fw-semibold" style={{ fontSize: '0.875rem', color: '#0f1629' }}>{value}</span>
                </div>
              </div>
            ))}
          </div>
        </div>

        {/* Barcodes */}
        <div className="stock-card-body border-bottom pb-4">
          <p className="section-title">Barcodes ({barcodes.length})</p>
          {barcodes.length === 0 ? (
            <p className="text-muted small mb-0"><i className="bi bi-upc me-1" />No barcodes registered</p>
          ) : (
            <div className="table-responsive">
              <table className="table table-sm mb-0">
                <thead>
                  <tr>
                    <th>Barcode</th>
                    <th>Description</th>
                    <th className="text-end">Retail</th>
                    <th className="d-none d-sm-table-cell">Pack Size</th>
                  </tr>
                </thead>
                <tbody>
                  {barcodes.map(b => (
                    <tr key={b.id}>
                      <td><code className="text-primary">{b.barcode}</code></td>
                      <td>{b.barcodeDesc}</td>
                      <td className="text-end">{b.retailPrice != null ? `£${b.retailPrice.toFixed(2)}` : '—'}</td>
                      <td className="d-none d-sm-table-cell text-muted">{b.netSize} {b.netUnit}</td>
                    </tr>
                  ))}
                </tbody>
              </table>
            </div>
          )}
        </div>

        {/* Supplier items */}
        {supplierItems.length > 0 && (
          <div className="stock-card-body border-bottom pb-4">
            <p className="section-title">Supplier Records ({supplierItems.length})</p>
            <div className="table-responsive">
              <table className="table table-sm mb-0">
                <thead>
                  <tr>
                    <th>Supplier</th>
                    <th>Product Code</th>
                    <th className="text-end">Pack Cost</th>
                    <th className="text-end">Unit Cost</th>
                    <th className="d-none d-md-table-cell">Promo</th>
                  </tr>
                </thead>
                <tbody>
                  {supplierItems.map(s => (
                    <tr key={s.id}>
                      <td><span className="badge bg-secondary bg-opacity-10 text-dark">{s.supplierId}</span></td>
                      <td><code>{s.productCode}</code></td>
                      <td className="text-end">{s.packCost != null ? `£${s.packCost.toFixed(2)}` : '—'}</td>
                      <td className="text-end">{s.unitCost != null ? `£${s.unitCost.toFixed(2)}` : '—'}</td>
                      <td className="d-none d-md-table-cell">
                        {s.promotionFlag
                          ? <span className="badge bg-warning text-dark">Promo</span>
                          : <span className="text-muted">—</span>}
                      </td>
                    </tr>
                  ))}
                </tbody>
              </table>
            </div>
          </div>
        )}

        {/* Stock movements */}
        {movements && movements.items.length > 0 && (
          <div className="stock-card-body">
            <p className="section-title">Recent Stock Movements</p>
            <div className="table-responsive">
              <table className="table table-sm mb-0">
                <thead>
                  <tr>
                    <th>Period</th>
                    <th className="text-end">Opening</th>
                    <th className="text-end">Sales</th>
                    <th className="text-end d-none d-sm-table-cell">Deliveries</th>
                    <th className="text-end">Closing</th>
                  </tr>
                </thead>
                <tbody>
                  {movements.items.map(m => (
                    <tr key={m.id}>
                      <td><span className="badge bg-light text-dark border">{m.periodId}</span></td>
                      <td className="text-end">{m.openingQty?.toFixed(2) ?? '—'}</td>
                      <td className="text-end text-danger">{m.posSalesQty != null ? `-${m.posSalesQty.toFixed(2)}` : '—'}</td>
                      <td className="text-end text-success d-none d-sm-table-cell">{m.supplierDeliveryQty != null ? `+${m.supplierDeliveryQty.toFixed(2)}` : '—'}</td>
                      <td className="text-end fw-semibold">{m.closingQty?.toFixed(2) ?? '—'}</td>
                    </tr>
                  ))}
                </tbody>
              </table>
            </div>
          </div>
        )}
      </div>
    </div>
  )
}
