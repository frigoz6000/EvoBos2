using ForecourtEPOS.Infrastructure.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ForecourtEPOS.API.Controllers;

[ApiController]
[Route("api/evobos2/[controller]")]
public class CustomersController : ControllerBase
{
    private readonly EvoBos2DbContext _db;

    public CustomersController(EvoBos2DbContext db) => _db = db;

    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] string? search, [FromQuery] int page = 1, [FromQuery] int pageSize = 50)
    {
        var query = _db.Customers.AsQueryable();

        if (!string.IsNullOrWhiteSpace(search))
            query = query.Where(x =>
                x.CustomerName.Contains(search) ||
                (x.Email != null && x.Email.Contains(search)) ||
                (x.Phone != null && x.Phone.Contains(search)));

        var total = await query.CountAsync();
        var items = await query
            .OrderBy(x => x.CustomerName)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        return Ok(new { total, page, pageSize, items });
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var item = await _db.Customers.FindAsync(id);
        if (item == null) return NotFound();
        return Ok(item);
    }
}
