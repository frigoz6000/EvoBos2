using ForecourtEPOS.Infrastructure.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ForecourtEPOS.API.Controllers;

[ApiController]
[Route("api/evobos2/[controller]")]
public class StockMovementsController : ControllerBase
{
    private readonly EvoBos2DbContext _db;

    public StockMovementsController(EvoBos2DbContext db) => _db = db;

    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] string? itemId, [FromQuery] int page = 1, [FromQuery] int pageSize = 50)
    {
        var query = _db.StockMovements.AsQueryable();

        if (!string.IsNullOrWhiteSpace(itemId))
            query = query.Where(x => x.ItemId == itemId);

        var total = await query.CountAsync();
        var items = await query
            .OrderBy(x => x.ItemId)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        return Ok(new { total, page, pageSize, items });
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var item = await _db.StockMovements.FindAsync(id);
        if (item == null) return NotFound();
        return Ok(item);
    }
}
