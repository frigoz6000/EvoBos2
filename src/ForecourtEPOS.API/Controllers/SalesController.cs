using ForecourtEPOS.Application.DTOs;
using ForecourtEPOS.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace ForecourtEPOS.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class SalesController : ControllerBase
{
    private readonly ISaleService _saleService;

    public SalesController(ISaleService saleService) => _saleService = saleService;

    [HttpGet]
    public async Task<ActionResult<IList<SaleDto>>> GetAll([FromQuery] DateTime? from, [FromQuery] DateTime? to) =>
        Ok(await _saleService.GetSalesAsync(from, to));

    [HttpGet("{id}")]
    public async Task<ActionResult<SaleDto>> Get(int id)
    {
        var result = await _saleService.GetSaleAsync(id);
        return result == null ? NotFound() : Ok(result);
    }

    [HttpPost]
    public async Task<ActionResult<SaleDto>> Create(CreateSaleRequest request)
    {
        try
        {
            var result = await _saleService.CreateSaleAsync(request);
            return CreatedAtAction(nameof(Get), new { id = result.Id }, result);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { error = ex.Message });
        }
    }

    [HttpPost("{id}/void")]
    public async Task<ActionResult<SaleDto>> Void(int id, VoidSaleRequest request)
    {
        try
        {
            var result = await _saleService.VoidSaleAsync(id, request);
            return result == null ? NotFound() : Ok(result);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { error = ex.Message });
        }
    }

    [HttpGet("{id}/receipt")]
    public async Task<ActionResult<string>> GetReceipt(int id)
    {
        try
        {
            var receipt = await _saleService.GenerateReceiptAsync(id);
            return Ok(new { content = receipt });
        }
        catch (InvalidOperationException ex)
        {
            return NotFound(new { error = ex.Message });
        }
    }
}
