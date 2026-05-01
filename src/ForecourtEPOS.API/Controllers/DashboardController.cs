using ForecourtEPOS.Infrastructure.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ForecourtEPOS.API.Controllers;

[ApiController]
[Route("api/evobos2/[controller]")]
public class DashboardController : ControllerBase
{
    private readonly EvoBos2DbContext _db;
    private readonly ForecourtDbContext _forecourtDb;

    public DashboardController(EvoBos2DbContext db, ForecourtDbContext forecourtDb)
    {
        _db = db;
        _forecourtDb = forecourtDb;
    }

    /// <summary>
    /// Returns last 7 days dashboard stats from the pre-aggregated DashboardDailySummary table.
    /// Accepts optional siteGroupId and siteId query params to filter by site.
    /// If neither is provided, all sites are included.
    /// Expected response time &lt; 50ms.
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> Get([FromQuery] int? siteGroupId, [FromQuery] int? siteId)
    {
        var today = DateOnly.FromDateTime(DateTime.Today);
        var sevenDaysAgo = today.AddDays(-6);

        // Resolve the set of siteIds to include
        List<int>? siteIds = null;

        if (siteId.HasValue)
        {
            siteIds = new List<int> { siteId.Value };
        }
        else if (siteGroupId.HasValue)
        {
            siteIds = await _forecourtDb.Sites
                .Where(s => s.SiteGroupId == siteGroupId.Value)
                .Select(s => s.Id)
                .ToListAsync();
        }

        var query = _db.DashboardDailySummaries
            .Where(s => s.Date >= sevenDaysAgo && s.Date <= today);

        if (siteIds != null)
            query = query.Where(s => siteIds.Contains(s.SiteId));

        var summary = await query.ToListAsync();

        var dates = Enumerable.Range(0, 7)
            .Select(i => sevenDaysAgo.AddDays(i))
            .ToList();

        var shopByDay = dates.Select(d => new
        {
            date = d.ToString("yyyy-MM-dd"),
            total = Math.Round(summary.Where(s => s.Date == d && !s.IsFuel).Sum(s => s.SaleIncTaxTotal), 2)
        }).ToList();

        var fuelByDay = dates.Select(d => new
        {
            date = d.ToString("yyyy-MM-dd"),
            total = Math.Round(summary.Where(s => s.Date == d && s.IsFuel).Sum(s => s.SaleIncTaxTotal), 2)
        }).ToList();

        // Top 10 departments by 7-day total, split by fuel vs shop
        var shopDeptSplit = summary
            .Where(s => !s.IsFuel)
            .GroupBy(s => new { s.DepartmentId, s.DepartmentDescription })
            .Select(g => new
            {
                departmentId = g.Key.DepartmentId,
                departmentDescription = g.Key.DepartmentDescription,
                total = Math.Round(g.Sum(s => s.SaleIncTaxTotal), 2)
            })
            .OrderByDescending(x => x.total)
            .Take(10)
            .ToList();

        var fuelDeptSplit = summary
            .Where(s => s.IsFuel)
            .GroupBy(s => new { s.DepartmentId, s.DepartmentDescription })
            .Select(g => new
            {
                departmentId = g.Key.DepartmentId,
                departmentDescription = g.Key.DepartmentDescription,
                total = Math.Round(g.Sum(s => s.SaleIncTaxTotal), 2)
            })
            .OrderByDescending(x => x.total)
            .Take(10)
            .ToList();

        return Ok(new
        {
            shopSalesByDay = shopByDay,
            fuelSalesByDay = fuelByDay,
            shopDepartmentSplit = shopDeptSplit,
            fuelDepartmentSplit = fuelDeptSplit
        });
    }

    /// <summary>
    /// Re-aggregates the DashboardDailySummary table from source transaction lines.
    /// Call after ingesting new sales data.
    /// </summary>
    [HttpPost("refresh")]
    public async Task<IActionResult> Refresh()
    {
        await EvoBos2DataSeeder.RefreshDashboardSummaryAsync(_db);
        return Ok(new { message = "Dashboard summary refreshed." });
    }
}
