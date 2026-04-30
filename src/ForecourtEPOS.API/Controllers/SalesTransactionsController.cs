using ForecourtEPOS.Infrastructure.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ForecourtEPOS.API.Controllers;

[ApiController]
[Route("api/evobos2/[controller]")]
public class SalesTransactionsController : ControllerBase
{
    private readonly EvoBos2DbContext _db;

    public SalesTransactionsController(EvoBos2DbContext db) => _db = db;

    [HttpGet]
    public async Task<IActionResult> GetAll(
        [FromQuery] DateOnly? from,
        [FromQuery] DateOnly? to,
        [FromQuery] string? storeId,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 50)
    {
        var query = _db.SalesTransactions.AsQueryable();

        if (from.HasValue)
            query = query.Where(x => x.BusinessDay >= from);
        if (to.HasValue)
            query = query.Where(x => x.BusinessDay <= to);
        if (!string.IsNullOrWhiteSpace(storeId))
            query = query.Where(x => x.StoreId == storeId);

        var total = await query.CountAsync();
        var items = await query
            .OrderByDescending(x => x.BusinessDay)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        return Ok(new { total, page, pageSize, items });
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var item = await _db.SalesTransactions
            .Include(x => x.SalesTransactionLines)
            .Include(x => x.SalesTransactionPayments)
            .FirstOrDefaultAsync(x => x.TransactionId == id);
        if (item == null) return NotFound();
        return Ok(item);
    }
}
