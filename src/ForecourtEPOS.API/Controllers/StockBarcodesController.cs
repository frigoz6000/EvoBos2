using ForecourtEPOS.Infrastructure.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ForecourtEPOS.API.Controllers;

[ApiController]
[Route("api/evobos2/[controller]")]
public class StockBarcodesController : ControllerBase
{
    private readonly EvoBos2DbContext _db;

    public StockBarcodesController(EvoBos2DbContext db) => _db = db;

    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] string? search, [FromQuery] int page = 1, [FromQuery] int pageSize = 50)
    {
        var query = _db.StockBarcodes.AsQueryable();

        if (!string.IsNullOrWhiteSpace(search))
            query = query.Where(x =>
                (x.Barcode != null && x.Barcode.Contains(search)) ||
                (x.ItemId != null && x.ItemId.Contains(search)) ||
                (x.BarcodeDesc != null && x.BarcodeDesc.Contains(search)));

        var total = await query.CountAsync();
        var items = await query
            .OrderBy(x => x.Barcode)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        return Ok(new { total, page, pageSize, items });
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var item = await _db.StockBarcodes.FindAsync(id);
        if (item == null) return NotFound();
        return Ok(item);
    }

    [HttpGet("byitem/{itemId}")]
    public async Task<IActionResult> GetByItemId(string itemId)
    {
        var items = await _db.StockBarcodes
            .Where(x => x.ItemId == itemId)
            .ToListAsync();
        return Ok(items);
    }
}
