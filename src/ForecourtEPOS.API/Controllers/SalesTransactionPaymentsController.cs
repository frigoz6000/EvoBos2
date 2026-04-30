using ForecourtEPOS.Infrastructure.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ForecourtEPOS.API.Controllers;

[ApiController]
[Route("api/evobos2/[controller]")]
public class SalesTransactionPaymentsController : ControllerBase
{
    private readonly EvoBos2DbContext _db;

    public SalesTransactionPaymentsController(EvoBos2DbContext db) => _db = db;

    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] int? transactionId, [FromQuery] int page = 1, [FromQuery] int pageSize = 100)
    {
        var query = _db.SalesTransactionPayments.AsQueryable();

        if (transactionId.HasValue)
            query = query.Where(x => x.TransactionId == transactionId);

        var total = await query.CountAsync();
        var items = await query
            .OrderBy(x => x.BusinessDay)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        return Ok(new { total, page, pageSize, items });
    }
}
