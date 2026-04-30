using ForecourtEPOS.Application.DTOs;
using ForecourtEPOS.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace ForecourtEPOS.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PumpsController : ControllerBase
{
    private readonly IFuelService _fuelService;

    public PumpsController(IFuelService fuelService) => _fuelService = fuelService;

    [HttpGet]
    public async Task<ActionResult<IList<PumpDto>>> GetAll() =>
        Ok(await _fuelService.GetPumpsAsync());

    [HttpGet("{id}")]
    public async Task<ActionResult<PumpDto>> Get(int id)
    {
        var result = await _fuelService.GetPumpAsync(id);
        return result == null ? NotFound() : Ok(result);
    }

    [HttpPatch("{id}/status")]
    public async Task<ActionResult<PumpDto>> UpdateStatus(int id, UpdatePumpStatusRequest request)
    {
        var result = await _fuelService.UpdatePumpStatusAsync(id, request);
        return result == null ? NotFound() : Ok(result);
    }

    [HttpPost("{id}/authorise")]
    public async Task<ActionResult<FuelTransactionSummaryDto>> Authorise(int id)
    {
        try
        {
            var result = await _fuelService.AuthorisePumpAsync(id);
            return Ok(result);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { error = ex.Message });
        }
    }

    [HttpPost("{id}/complete")]
    public async Task<ActionResult<FuelTransactionSummaryDto>> Complete(int id, [FromBody] CompleteFuelDeliveryRequest request)
    {
        try
        {
            var result = await _fuelService.CompleteFuelDeliveryAsync(id, request.VolumeLitres);
            return Ok(result);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { error = ex.Message });
        }
    }
}
