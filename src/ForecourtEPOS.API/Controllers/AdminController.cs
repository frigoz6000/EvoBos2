using ForecourtEPOS.Infrastructure.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ForecourtEPOS.API.Controllers;

[ApiController]
[Route("api/evobos2/[controller]")]
public class AdminController : ControllerBase
{
    private readonly EvoBos2DbContext _db;

    public AdminController(EvoBos2DbContext db) => _db = db;

    /// <summary>
    /// Copies the most recent 7 days of summary data and shifts dates to the current window.
    /// Useful in demo/dev environments where source data pre-dates today.
    /// </summary>
    [HttpPost("move-date-forward")]
    public async Task<IActionResult> MoveDateForward()
    {
        var beforeMax = await _db.DashboardDailySummaries
            .MaxAsync(s => (DateOnly?)s.Date);

        await EvoBos2DataSeeder.MoveDataForwardIfNeededAsync(_db);

        var afterMax = await _db.DashboardDailySummaries
            .MaxAsync(s => (DateOnly?)s.Date);

        var today = DateOnly.FromDateTime(DateTime.Today);
        var hasRecentData = await _db.DashboardDailySummaries
            .AnyAsync(s => s.Date >= today.AddDays(-6));

        return Ok(new
        {
            message = hasRecentData
                ? "Date moved forward. Dashboard now has data for the last 7 days."
                : "No source data found to shift.",
            previousMaxDate = beforeMax?.ToString("yyyy-MM-dd"),
            newMaxDate = afterMax?.ToString("yyyy-MM-dd"),
            today = today.ToString("yyyy-MM-dd")
        });
    }

    /// <summary>
    /// Re-aggregates the DashboardDailySummary from source transaction lines,
    /// then ensures there is recent data to display.
    /// </summary>
    [HttpPost("refresh-summary")]
    public async Task<IActionResult> RefreshSummary()
    {
        await EvoBos2DataSeeder.RefreshDashboardSummaryAsync(_db);
        await EvoBos2DataSeeder.MoveDataForwardIfNeededAsync(_db);

        var count = await _db.DashboardDailySummaries.CountAsync();
        return Ok(new { message = "Summary refreshed.", totalRows = count });
    }
}
