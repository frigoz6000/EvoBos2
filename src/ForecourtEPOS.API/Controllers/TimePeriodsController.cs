using ForecourtEPOS.Infrastructure.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ForecourtEPOS.API.Controllers;

[ApiController]
[Route("api/evobos2/[controller]")]
public class TimePeriodsController : ControllerBase
{
    private readonly EvoBos2DbContext _db;

    public TimePeriodsController(EvoBos2DbContext db) => _db = db;

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var items = await _db.TimePeriods
            .OrderByDescending(x => x.Date)
            .ToListAsync();
        return Ok(items);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var item = await _db.TimePeriods.FindAsync(id);
        if (item == null) return NotFound();
        return Ok(item);
    }
}
