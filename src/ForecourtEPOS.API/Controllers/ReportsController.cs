using ForecourtEPOS.Application.DTOs;
using ForecourtEPOS.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace ForecourtEPOS.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ReportsController : ControllerBase
{
    private readonly IReportService _reportService;

    public ReportsController(IReportService reportService) => _reportService = reportService;

    [HttpGet("shift/current")]
    public async Task<ActionResult<ShiftReportDto>> GetCurrentShift()
    {
        var result = await _reportService.GetCurrentShiftAsync();
        return result == null ? NotFound(new { message = "No open shift" }) : Ok(result);
    }

    [HttpPost("shift/open")]
    public async Task<ActionResult<ShiftReportDto>> OpenShift(OpenShiftRequest request)
    {
        try
        {
            var result = await _reportService.OpenShiftAsync(request);
            return Ok(result);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { error = ex.Message });
        }
    }

    [HttpPost("shift/close")]
    public async Task<ActionResult<ShiftReportDto>> CloseShift(CloseShiftRequest request)
    {
        var result = await _reportService.CloseShiftAsync(request);
        return result == null ? NotFound(new { message = "No open shift to close" }) : Ok(result);
    }

    [HttpGet("shift/{id}")]
    public async Task<ActionResult<ShiftReportDto>> GetShift(int id)
    {
        var result = await _reportService.GetShiftReportAsync(id);
        return result == null ? NotFound() : Ok(result);
    }

    [HttpGet("shifts")]
    public async Task<ActionResult<IList<ShiftReportDto>>> GetShifts([FromQuery] DateTime? from, [FromQuery] DateTime? to) =>
        Ok(await _reportService.GetShiftReportsAsync(from, to));

    [HttpGet("eod/{date}")]
    public async Task<ActionResult<ShiftReportDto>> GetEndOfDay(DateTime date)
    {
        var result = await _reportService.GetEndOfDayReportAsync(date);
        return result == null ? NotFound(new { message = $"No report found for {date:yyyy-MM-dd}" }) : Ok(result);
    }

    [HttpPost("inventory/adjust")]
    public async Task<IActionResult> AdjustInventory(InventoryAdjustRequest request)
    {
        try
        {
            await _reportService.AdjustInventoryAsync(request);
            return Ok(new { message = "Inventory adjusted successfully" });
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { error = ex.Message });
        }
    }
}
