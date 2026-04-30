using ForecourtEPOS.Infrastructure.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ForecourtEPOS.API.Controllers;

[ApiController]
[Route("api/evobos2/[controller]")]
public class SalesByItemController : ControllerBase
{
    private readonly EvoBos2DbContext _db;

    public SalesByItemController(EvoBos2DbContext db) => _db = db;

    [HttpGet]
    public async Task<IActionResult> GetAll(
        [FromQuery] string? itemId,
        [FromQuery] int? periodId,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 50)
    {
        var query = _db.SalesByItems.AsQueryable();

        if (!string.IsNullOrWhiteSpace(itemId))
            query = query.Where(x => x.ItemId == itemId);
        if (periodId.HasValue)
            query = query.Where(x => x.PeriodId == periodId);

        var total = await query.CountAsync();
        var items = await query
            .OrderByDescending(x => x.DateId)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        return Ok(new { total, page, pageSize, items });
    }
}
