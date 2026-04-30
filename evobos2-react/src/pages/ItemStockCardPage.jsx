import { useState, useEffect } from 'react'
import { useParams, useNavigate } from 'react-router-dom'
import { get } from '../api'

function LineChart({ data }) {
  if (!data || data.length === 0) {
    return <div className="text-muted text-center py-4 small">No sales data</div>
  }

  const W = 480, H = 130
  const pad = { t: 14, r: 16, b: 28, l: 36 }
  const cw = W - pad.l - pad.r
  const ch = H - pad.t - pad.b

  const maxVal = Math.max(...data.map(d => d.posSalesQty ?? 0), 1)

  const pts = data.map((d, i) => ({
    x: pad.l + (data.length === 1 ? cw / 2 : (i / (data.length - 1)) * cw),
    y: pad.t + ch - ((d.posSalesQty ?? 0) / maxVal) * ch,
    val: d.posSalesQty ?? 0,
    label: String(d.periodId).slice(-3),
  }))

  // Smooth bezier path
  const linePath = pts.map((p, i, arr) => {
    if (i === 0) return `M${p.x.toFixed(1)},${p.y.toFixed(1)}`
    const prev = arr[i - 1]
    const cp1x = (prev.x + (p.x - prev.x) * 0.5).toFixed(1)
    const cp2x = (p.x - (p.x - prev.x) * 0.5).toFixed(1)
    return `C${cp1x},${prev.y.toFixed(1)} ${cp2x},${p.y.toFixed(1)} ${p.x.toFixed(1)},${p.y.toFixed(1)}`
  }).join(' ')

  const areaClose = ` L${pts[pts.length - 1].x.toFixed(1)},${(pad.t + ch).toFixed(1)} L${pts[0].x.toFixed(1)},${(pad.t + ch).toFixed(1)} Z`
  const areaPath = linePath + areaClose

  const gradId = `lg-${Math.random().toString(36).slice(2, 7)}`

  return (
    <div className="sales-line-chart-wrap">
      <svg viewBox={`0 0 ${W} ${H}`} width="100%" height={H} style={{ display: 'block' }}>
        <defs>
          <linearGradient id={gradId} x1="0" y1="0" x2="0" y2="1">
            <stop offset="0%" stopColor="#6f42c1" stopOpacity="0.18" />
            <stop offset="100%" stopColor="#6f42c1" stopOpacity="0" />
          </linearGradient>
        </defs>
        {/* Horizontal grid lines */}
        {[0, 0.25, 0.5, 0.75, 1].map(pct => {
          const y = (pad.t + ch * (1 - pct)).toFixed(1)
          return (
            <g key={pct}>
              <line x1={pad.l} x2={W - pad.r} y1={y} y2={y} stroke="#eff1f6" strokeWidth="1" />
              {pct > 0 && (
                <text x={pad.l - 4} y={y} textAnchor="end" dominantBaseline="middle" fontSize="8" fill="#b0b9cc">
                  {Math.round(maxVal * pct)}
                </text>
              )}
            </g>
          )
        })}
        {/* Area fill */}
        <path d={areaPath} fill={`url(#${gradId})`} />
        {/* Line */}
        <path d={linePath} fill="none" stroke="#6f42c1" strokeWidth="2.5" strokeLinecap="round" strokeLinejoin="round" />
        {/* Dots */}
        {pts.map((p, i) => (
          <g key={i}>
            <circle cx={p.x} cy={p.y} r={5} fill="#fff" stroke="#6f42c1" strokeWidth="2.5" />
            <title>Period {data[i].periodId}: {p.val} sold</title>
          </g>
        ))}
        {/* X-axis labels */}
        {pts.map((p, i) => (
          <text key={i} x={p.x} y={H - 6} textAnchor="middle" fontSize="9" fill="#8892aa" fontFamily="Inter, system-ui, sans-serif">
            {p.label}
          </text>
        ))}
      </svg>
    </div>
  )
}

function Section({ title, count, children, defaultOpen = false }) {
  const [open, setOpen] = useState(defaultOpen)
  return (
    <div className="stock-card-section">
      <button
        className="stock-card-section-header"
        onClick={() => setOpen(o => !o)}
        type="button"
      >
        <span>{title}{count != null ? ` (${count})` : ''}</span>
        <i className={`bi bi-chevron-${open ? 'up' : 'down'}`} />
      </button>
      {open && <div className="stock-card-section-body">{children}</div>}
    </div>
  )
}

function Field({ label, value, wide }) {
  return (
    <div className={wide ? 'col-md-6' : 'col-sm-6 col-md-4 col-lg-3'}>
      <div className="scc-field">
        <label className="scc-label">{label}</label>
        <div className="scc-value">{value ?? '—'}</div>
      </div>
    </div>
  )
}

export default function ItemStockCardPage() {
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
          get(`/stockmovements?itemId=${encodeURIComponent(itemId)}&pageSize=10`),
          get(`/stocksupplieritems?itemId=${encodeURIComponent(itemId)}&pageSize=20`),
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

  const fmt2 = v => v != null ? `£${Number(v).toFixed(2)}` : null
  const fmt3 = v => v != null ? `£${Number(v).toFixed(4)}` : null
  const pct = v => v != null ? `${Number(v).toFixed(2)} %` : null
  const markup = item.retail != null && item.unitCost != null && item.unitCost > 0
    ? (((item.retail - item.unitCost) / item.unitCost) * 100).toFixed(2)
    : null
  const margin = item.retail != null && item.unitCost != null && item.retail > 0
    ? (((item.retail - item.unitCost) / item.retail) * 100).toFixed(2)
    : null
  const profit = item.retail != null && item.unitCost != null
    ? (item.retail - item.unitCost).toFixed(4)
    : null

  const chartData = movements?.items?.slice(0, 10).reverse() ?? []

  return (
    <div className="item-stock-card-page">
      <div className="data-card mb-3">
        {/* Compact blue header bar */}
        <div className="isc-blue-bar">
          <div className="isc-blue-bar-left">
            <button className="isc-back-btn" onClick={() => navigate(-1)} type="button">
              <i className="bi bi-arrow-left me-1" />Stock Items
            </button>
            <div className="isc-title-group">
              <span className="isc-plu-badge">{item.itemId ?? '—'}</span>
              <span className="isc-item-name">{item.itemDescription ?? 'Unnamed Item'}</span>
            </div>
          </div>
          <div className="isc-blue-bar-right">
            <div className="isc-stat">
              <span className="isc-stat-label">Retail</span>
              <span className="isc-stat-value">{item.retail != null ? `£${Number(item.retail).toFixed(2)}` : '—'}</span>
            </div>
            <div className="isc-stat-divider" />
            <div className="isc-stat">
              <span className="isc-stat-label">Unit Cost</span>
              <span className="isc-stat-value">{item.unitCost != null ? `£${Number(item.unitCost).toFixed(4)}` : '—'}</span>
            </div>
            <div className="isc-stat-divider" />
            <div className="isc-stat">
              <span className="isc-stat-label">Margin</span>
              <span className="isc-stat-value isc-stat-margin">{margin != null ? `${margin}%` : '—'}</span>
            </div>
            <div className="isc-bar-actions">
              <button className="btn btn-sm isc-bar-btn" type="button">
                <i className="bi bi-tag me-1" />Label
              </button>
              <button className="btn btn-sm isc-bar-btn" type="button">
                <i className="bi bi-copy me-1" />Clone
              </button>
              <button className="btn btn-sm isc-bar-btn-primary" type="button">
                <i className="bi bi-check2-circle me-1" />Update
              </button>
            </div>
          </div>
        </div>

        {/* Core fields */}
        <div style={{ padding: '16px 20px' }}>
          <div className="row g-3 mb-3">
            <div className="col-sm-6 col-md-2">
              <label className="scc-label">PLU Code</label>
              <input className="form-control form-control-sm" value={item.itemId ?? ''} readOnly />
            </div>
            <div className="col-sm-6 col-md-4">
              <label className="scc-label">Description *</label>
              <input className="form-control form-control-sm" defaultValue={item.itemDescription ?? ''} />
            </div>
            <div className="col-sm-6 col-md-2">
              <label className="scc-label">Item Size</label>
              <input className="form-control form-control-sm" defaultValue={item.extraDescription ?? ''} />
            </div>
            <div className="col-sm-6 col-md-2">
              <label className="scc-label">Sales Type</label>
              <select className="form-select form-select-sm" defaultValue={item.salesType ?? ''}>
                <option value="">Stock Item</option>
                <option>Stock Item</option>
                <option>Service Item</option>
              </select>
            </div>
            <div className="col-sm-6 col-md-2">
              <label className="scc-label">Stock Type</label>
              <select className="form-select form-select-sm" defaultValue={item.stockType ?? ''}>
                <option value="">Unit Stock</option>
                <option>Unit Stock</option>
                <option>Weight Stock</option>
              </select>
            </div>
          </div>

          <div className="row g-3 mb-3">
            <div className="col-sm-6 col-md-3">
              <label className="scc-label">Sales Sub-Department *</label>
              <select className="form-select form-select-sm">
                <option>{item.departmentId ?? 'Select...'}</option>
              </select>
            </div>
            <div className="col-sm-6 col-md-2">
              <label className="scc-label">Latest Unit Cost</label>
              <div className="input-group input-group-sm">
                <span className="input-group-text">£</span>
                <input className="form-control" defaultValue={item.unitCost != null ? Number(item.unitCost).toFixed(4) : ''} readOnly />
              </div>
            </div>
            <div className="col-sm-6 col-md-2">
              <label className="scc-label">Facing</label>
              <input className="form-control form-control-sm" defaultValue={item.minStock ?? 0} />
            </div>
            <div className="col-sm-6 col-md-1">
              <label className="scc-label">Min Stock</label>
              <input className="form-control form-control-sm" defaultValue={item.minStock ?? 0} />
            </div>
          </div>

          <div className="row g-3 mb-3">
            <div className="col-sm-6 col-md-3">
              <label className="scc-label">Product Tags</label>
              <select className="form-select form-select-sm">
                <option value="">None</option>
              </select>
            </div>
            <div className="col-sm-6 col-md-2">
              <label className="scc-label">Profit</label>
              <div className="input-group input-group-sm">
                <span className="input-group-text">£</span>
                <input className="form-control" value={profit ?? ''} readOnly />
              </div>
            </div>
            <div className="col-sm-6 col-md-2">
              <label className="scc-label">Markup</label>
              <div className="input-group input-group-sm">
                <input className="form-control" value={markup ?? ''} readOnly />
                <span className="input-group-text">%</span>
              </div>
            </div>
            <div className="col-sm-6 col-md-2">
              <label className="scc-label">Margin</label>
              <div className="input-group input-group-sm">
                <input className="form-control" value={margin ?? ''} readOnly />
                <span className="input-group-text">%</span>
              </div>
            </div>
            <div className="col-sm-6 col-md-2">
              <label className="scc-label">Required Margin</label>
              <div className="input-group input-group-sm">
                <input className="form-control" defaultValue={item.margin ?? 12} />
                <span className="input-group-text">%</span>
              </div>
            </div>
          </div>

          <div className="row g-3">
            <div className="col-sm-6 col-md-2">
              <label className="scc-label">Pending Price</label>
              <div className="input-group input-group-sm">
                <span className="input-group-text">£</span>
                <input className="form-control" defaultValue={item.retail != null ? Number(item.retail).toFixed(2) : ''} />
              </div>
            </div>
            <div className="col-sm-6 col-md-3">
              <label className="scc-label">Shelf Life</label>
              <div className="input-group input-group-sm">
                <input className="form-control" placeholder="0" />
                <select className="form-select" style={{ maxWidth: 90 }}>
                  <option>Days</option>
                  <option>Weeks</option>
                  <option>Months</option>
                </select>
              </div>
            </div>
          </div>
        </div>

        {/* Barcodes */}
        <Section title="Barcodes" count={barcodes.length} defaultOpen={true}>
          {barcodes.length === 0 ? (
            <p className="text-muted small mb-0">No barcodes registered</p>
          ) : (
            <div className="table-responsive">
              <table className="table table-sm mb-0">
                <thead>
                  <tr>
                    <th style={{ width: 30 }}></th>
                    <th>Barcode</th>
                    <th>Description</th>
                    <th>PM</th>
                    <th>Equiv.</th>
                    <th className="text-end">Current Price</th>
                    <th className="text-end">Pending Price</th>
                    <th></th>
                  </tr>
                </thead>
                <tbody>
                  {barcodes.map((b, i) => (
                    <tr key={b.id}>
                      <td>
                        <input type="radio" name="defBarcode" defaultChecked={i === 0} />
                      </td>
                      <td><code className="text-primary">{b.barcode}</code></td>
                      <td>{b.barcodeDesc}</td>
                      <td><input type="checkbox" className="form-check-input" /></td>
                      <td><button className="btn btn-sm btn-outline-secondary py-0 px-1"><i className="bi bi-link" /></button></td>
                      <td className="text-end">
                        <div className="input-group input-group-sm" style={{ width: 90, marginLeft: 'auto' }}>
                          <span className="input-group-text">£</span>
                          <input className="form-control" value={b.retailPrice != null ? Number(b.retailPrice).toFixed(2) : ''} readOnly />
                        </div>
                      </td>
                      <td className="text-end">
                        <div className="input-group input-group-sm" style={{ width: 90, marginLeft: 'auto' }}>
                          <span className="input-group-text">£</span>
                          <input className="form-control" defaultValue={b.retailPrice != null ? Number(b.retailPrice).toFixed(2) : ''} />
                        </div>
                      </td>
                      <td>
                        <button className="btn btn-sm btn-outline-danger py-0 px-1"><i className="bi bi-x" /></button>
                      </td>
                    </tr>
                  ))}
                </tbody>
              </table>
            </div>
          )}
        </Section>

        {/* Supplier Information */}
        <Section title="Supplier Information" count={supplierItems.length}>
          {supplierItems.length === 0 ? (
            <p className="text-muted small mb-0">No supplier records</p>
          ) : (
            <div className="table-responsive">
              <table className="table table-sm mb-0">
                <thead>
                  <tr>
                    <th>Supplier</th>
                    <th>Product Code</th>
                    <th className="text-end">Pack Cost</th>
                    <th className="text-end">Unit Cost</th>
                    <th>Promo</th>
                  </tr>
                </thead>
                <tbody>
                  {supplierItems.map(s => (
                    <tr key={s.id}>
                      <td><span className="badge bg-secondary bg-opacity-10 text-dark">{s.supplierId}</span></td>
                      <td><code>{s.productCode}</code></td>
                      <td className="text-end">{s.packCost != null ? `£${s.packCost.toFixed(2)}` : '—'}</td>
                      <td className="text-end">{s.unitCost != null ? `£${s.unitCost.toFixed(2)}` : '—'}</td>
                      <td>
                        {s.promotionFlag
                          ? <span className="badge bg-warning text-dark">Promo</span>
                          : <span className="text-muted">—</span>}
                      </td>
                    </tr>
                  ))}
                </tbody>
              </table>
            </div>
          )}
        </Section>

        {/* Stock Levels */}
        <Section title="Stock Levels" count={0}>
          <p className="text-muted small mb-0">No stock level records</p>
        </Section>

        {/* Properties */}
        <Section title="Properties">
          <div className="row g-2">
            {[
              ['Tax Scheme', item.taxSchemeId ?? '—'],
              ['Tax ID', item.taxId ?? '—'],
              ['Min Sell Age', item.minSellAge ? `${item.minSellAge} yrs` : '—'],
              ['Auth Sale', item.authSale ? 'Yes' : 'No'],
              ['Allow Return', item.allowReturn ? 'Yes' : 'No'],
              ['Staff Discount', item.allowStaffDiscount ? 'Yes' : 'No'],
              ['Weight Req', item.weightReq ? 'Yes' : 'No'],
            ].map(([label, value]) => (
              <div className="col-6 col-md-3" key={label}>
                <div className="scc-field">
                  <label className="scc-label">{label}</label>
                  <div className="scc-value">{value}</div>
                </div>
              </div>
            ))}
          </div>
        </Section>

        {/* Sales History */}
        <Section title="Sales History" defaultOpen={true}>
          <div className="row g-3">
            {/* Bar chart */}
            <div className="col-md-8">
              <div className="d-flex gap-2 mb-2">
                <button className="btn btn-sm btn-primary">Last 14 Days Sales</button>
                <button className="btn btn-sm btn-outline-secondary">Weekly Sales History</button>
              </div>
              <LineChart data={chartData} />
            </div>
            {/* Stats sidebar */}
            <div className="col-md-4">
              <table className="table table-sm mb-0">
                <tbody>
                  {[
                    ['Stock On Hand', item.stockOnHand ?? '—'],
                    ['On Order', item.onOrder ?? '—'],
                    ['7 Day Sales', item.sevenDaySales ?? '—'],
                    ['7 Day Wastage', item.sevenDayWastage ?? '—'],
                    ['Last Sold', item.lastSold ?? '—'],
                    ['Last Ordered (Qty)', item.lastOrderedQty ?? '—'],
                    ['Last Delivered (Qty)', item.lastDeliveredQty ?? '—'],
                    ['Last Stock Check', item.lastStockCheck ?? '—'],
                    ['Promotions', item.promotions ?? '—'],
                  ].map(([label, value]) => (
                    <tr key={label}>
                      <td className="text-muted small">{label}</td>
                      <td className="text-end small fw-semibold">{value}</td>
                    </tr>
                  ))}
                </tbody>
              </table>
            </div>
          </div>
        </Section>

        {/* Stock Movements */}
        <Section title="Stock Movements">
          {!movements || movements.items.length === 0 ? (
            <p className="text-muted small mb-0">No stock movements recorded</p>
          ) : (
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
          )}
        </Section>
      </div>

      {/* Bottom action bar */}
      <div className="d-flex justify-content-between align-items-center pb-4">
        <button className="btn btn-danger">
          <i className="bi bi-trash me-1" />Mark for Deletion
        </button>
        <button className="btn btn-success px-4">
          <i className="bi bi-check2-circle me-1" />Update Stock Item
        </button>
      </div>
    </div>
  )
}
