using ForecourtEPOS.Infrastructure.Data;
using ForecourtEPOS.Infrastructure.Data.EvoBos2;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ForecourtEPOS.API.Controllers;

[ApiController]
[Route("api/evobos2/[controller]")]
public class StockItemsController : ControllerBase
{
    private readonly EvoBos2DbContext _db;

    public StockItemsController(EvoBos2DbContext db) => _db = db;

    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] string? search, [FromQuery] int page = 1, [FromQuery] int pageSize = 50)
    {
        var query = _db.StockItems.AsQueryable();

        if (!string.IsNullOrWhiteSpace(search))
            query = query.Where(x =>
                x.ItemDescription.Contains(search) ||
                x.ItemId.Contains(search) ||
                (x.ExtraDescription != null && x.ExtraDescription.Contains(search)));

        var total = await query.CountAsync();
        var items = await query
            .OrderBy(x => x.ItemDescription)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        return Ok(new { total, page, pageSize, items });
    }

    [HttpGet("{itemId}")]
    public async Task<IActionResult> GetById(string itemId)
    {
        var item = await _db.StockItems.FirstOrDefaultAsync(x => x.ItemId == itemId);
        if (item == null) return NotFound();
        return Ok(item);
    }
}
