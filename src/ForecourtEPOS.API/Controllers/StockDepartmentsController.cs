using ForecourtEPOS.Infrastructure.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ForecourtEPOS.API.Controllers;

[ApiController]
[Route("api/evobos2/[controller]")]
public class StockDepartmentsController : ControllerBase
{
    private readonly EvoBos2DbContext _db;

    public StockDepartmentsController(EvoBos2DbContext db) => _db = db;

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var items = await _db.StockDepartments
            .OrderBy(x => x.DepartmentDescription)
            .ToListAsync();
        return Ok(items);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(string id)
    {
        var item = await _db.StockDepartments.FindAsync(id);
        if (item == null) return NotFound();
        return Ok(item);
    }
}
