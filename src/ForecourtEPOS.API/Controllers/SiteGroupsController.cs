using ForecourtEPOS.Infrastructure.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ForecourtEPOS.API.Controllers;

[ApiController]
[Route("api/evobos2/site-groups")]
public class SiteGroupsController : ControllerBase
{
    private readonly EvoBos2DbContext _db;

    public SiteGroupsController(EvoBos2DbContext db) => _db = db;

    /// <summary>
    /// Returns all site groups.
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> GetGroups()
    {
        var groups = await _db.SiteGroups
            .OrderBy(g => g.Name)
            .Select(g => new { g.Id, g.Name })
            .ToListAsync();

        return Ok(groups);
    }

    /// <summary>
    /// Returns all sites, optionally filtered by siteGroupId.
    /// </summary>
    [HttpGet("sites")]
    public async Task<IActionResult> GetSites([FromQuery] int? siteGroupId)
    {
        var query = _db.Sites.AsQueryable();

        if (siteGroupId.HasValue)
            query = query.Where(s => s.SiteGroupId == siteGroupId.Value);

        var sites = await query
            .OrderBy(s => s.SiteName)
            .Select(s => new { id = s.SiteId, name = s.SiteName, s.SiteGroupId })
            .ToListAsync();

        return Ok(sites);
    }
}
