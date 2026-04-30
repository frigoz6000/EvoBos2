using ForecourtEPOS.Application.DTOs;
using ForecourtEPOS.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace ForecourtEPOS.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class FuelGradesController : ControllerBase
{
    private readonly IFuelService _fuelService;

    public FuelGradesController(IFuelService fuelService) => _fuelService = fuelService;

    [HttpGet]
    public async Task<ActionResult<IList<FuelGradeDto>>> GetAll() =>
        Ok(await _fuelService.GetFuelGradesAsync());

    [HttpGet("{id}")]
    public async Task<ActionResult<FuelGradeDto>> Get(int id)
    {
        var result = await _fuelService.GetFuelGradeAsync(id);
        return result == null ? NotFound() : Ok(result);
    }

    [HttpPost]
    public async Task<ActionResult<FuelGradeDto>> Create(CreateFuelGradeRequest request)
    {
        var result = await _fuelService.CreateFuelGradeAsync(request);
        return CreatedAtAction(nameof(Get), new { id = result.Id }, result);
    }

    [HttpPatch("{id}")]
    public async Task<ActionResult<FuelGradeDto>> Update(int id, UpdateFuelGradeRequest request)
    {
        var result = await _fuelService.UpdateFuelGradeAsync(id, request);
        return result == null ? NotFound() : Ok(result);
    }
}
