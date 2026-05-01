using ForecourtEPOS.Infrastructure.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ForecourtEPOS.API.Controllers;

[ApiController]
[Route("api/evobos2/[controller]")]
public class DashboardController : ControllerBase
{
    private readonly EvoBos2DbContext _db;

    public DashboardController(EvoBos2DbContext db) => _db = db;

    /// <summary>
    /// Returns last 7 days dashboard stats from DashboardDailySummary.
    /// siteId matches Sites.SiteId (= SalesTransactionLines.StoreId).
    /// siteGroupId resolves to all Sites in that group, then filters by their SiteIds.
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> Get([FromQuery] int? siteGroupId, [FromQuery] string? siteId)
    {
        var today = DateOnly.FromDateTime(DateTime.Today);
        var sevenDaysAgo = today.AddDays(-6);

        // Resolve the set of SiteIds (varchar) to filter DashboardDailySummary
        List<string>? filteredSiteIds = null;

        if (!string.IsNullOrEmpty(siteId))
        {
            filteredSiteIds = new List<string> { siteId };
        }
        else if (siteGroupId.HasValue)
        {
            filteredSiteIds = await _db.Sites
                .Where(s => s.SiteGroupId == siteGroupId.Value)
                .Select(s => s.SiteId)
                .ToListAsync();
        }

        var query = _db.DashboardDailySummaries
            .Where(s => s.Date >= sevenDaysAgo && s.Date <= today);

        if (filteredSiteIds != null)
            query = query.Where(s => filteredSiteIds.Contains(s.SiteId));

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
    /// </summary>
    [HttpPost("refresh")]
    public async Task<IActionResult> Refresh()
    {
        await EvoBos2DataSeeder.RefreshDashboardSummaryAsync(_db);
        return Ok(new { message = "Dashboard summary refreshed." });
    }
}
