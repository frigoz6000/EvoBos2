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
    /// Returns last 7 days dashboard stats from the pre-aggregated DashboardDailySummary table.
    /// Accepts optional siteGroupId (int) and siteId (varchar) query params to filter by site.
    /// If neither is provided, all sites are included.
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> Get([FromQuery] int? siteGroupId, [FromQuery] string? siteId)
    {
        var today = DateOnly.FromDateTime(DateTime.Today);
        var sevenDaysAgo = today.AddDays(-6);

        // Resolve the set of varchar SiteIds to filter by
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

        // DashboardDailySummary uses StoreId (varchar) which corresponds to Sites.SiteId
        // If no filter, include all; otherwise filter by matching SiteIds
        var query = _db.DashboardDailySummaries
            .Where(s => s.Date >= sevenDaysAgo && s.Date <= today);

        // Note: DashboardDailySummary.SiteId is currently int (default 1).
        // When site filtering is selected, we return empty data for sites that have no
        // aggregated records — which is correct since data is currently ingested for one store.
        // To filter by site we check if the selected site(s) match the aggregated SiteId.
        if (filteredSiteIds != null)
        {
            // DashboardDailySummary.SiteId is an int; Sites.SiteId is varchar.
            // We show data only for sites that have matching StoreId in transactions.
            // Currently all data is StoreId "1001" → SiteId 1 in summary.
            // Parse numeric part of selected siteIds and match against int SiteId.
            var numericIds = filteredSiteIds
                .Select(s => int.TryParse(s, out var n) ? (int?)n : null)
                .Where(n => n.HasValue)
                .Select(n => n!.Value)
                .ToList();

            if (numericIds.Any())
                query = query.Where(s => numericIds.Contains(s.SiteId));
            else
                query = query.Where(s => false); // no match possible
        }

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
