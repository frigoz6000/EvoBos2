import { useState } from 'react'

async function callApi(path, method = 'POST') {
  const res = await fetch(`/api/evobos2${path}`, { method })
  if (!res.ok) throw new Error(`API error ${res.status}`)
  return res.json()
}

function ToolCard({ icon, title, description, buttonLabel, buttonVariant = 'primary', onRun }) {
  const [loading, setLoading] = useState(false)
  const [result, setResult] = useState(null)
  const [error, setError] = useState(null)

  const handleClick = async () => {
    setLoading(true)
    setResult(null)
    setError(null)
    try {
      const data = await onRun()
      setResult(data)
    } catch (e) {
      setError(e.message)
    } finally {
      setLoading(false)
    }
  }

  return (
    <div className="data-card mb-3">
      <div className="card-header-bar">
        <div className="d-flex align-items-center gap-2">
          <i className={`bi ${icon}`} style={{ fontSize: '1.1rem', color: '#4361ee' }} />
          <h6 className="card-title mb-0">{title}</h6>
        </div>
      </div>
      <div className="p-3">
        <p className="text-muted small mb-3">{description}</p>
        <button
          className={`btn btn-${buttonVariant} btn-sm`}
          onClick={handleClick}
          disabled={loading}
        >
          {loading
            ? <><span className="spinner-border spinner-border-sm me-2" />Running...</>
            : <><i className="bi bi-play-fill me-1" />{buttonLabel}</>}
        </button>

        {result && (
          <div className="alert alert-success mt-3 mb-0 py-2 small">
            <i className="bi bi-check-circle me-1" />
            {result.message}
            {result.previousMaxDate && (
              <span className="ms-2 text-muted">
                {result.previousMaxDate} → {result.newMaxDate}
              </span>
            )}
            {result.totalRows != null && (
              <span className="ms-2 text-muted">{result.totalRows.toLocaleString()} rows in summary.</span>
            )}
          </div>
        )}
        {error && (
          <div className="alert alert-danger mt-3 mb-0 py-2 small">
            <i className="bi bi-exclamation-circle me-1" />{error}
          </div>
        )}
      </div>
    </div>
  )
}

export default function AdminPage() {
  return (
    <div>
      <div className="mb-4">
        <h4 className="fw-bold mb-0" style={{ color: '#0f1629' }}>Admin Tools</h4>
        <p className="text-muted small mb-0">Maintenance and data utilities</p>
      </div>

      <div className="row g-3">
        <div className="col-lg-6">
          <ToolCard
            icon="bi-calendar-arrow-down"
            title="Move Date Forward"
            description="Copies the most recent 7 days of summary data and shifts the dates to today's window. Use this in demo or development environments where source data pre-dates today, so the dashboard always has something to display."
            buttonLabel="Move Date Forward"
            buttonVariant="primary"
            onRun={() => callApi('/admin/move-date-forward')}
          />
        </div>

        <div className="col-lg-6">
          <ToolCard
            icon="bi-arrow-repeat"
            title="Refresh Summary Data"
            description="Re-aggregates the dashboard summary table from raw sales transaction lines, then ensures recent data is available. Run this after importing new transactions."
            buttonLabel="Refresh Summary"
            buttonVariant="secondary"
            onRun={() => callApi('/admin/refresh-summary')}
          />
        </div>
      </div>
    </div>
  )
}
