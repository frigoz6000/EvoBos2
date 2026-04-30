using ForecourtEPOS.Application.DTOs;

namespace ForecourtEPOS.Application.Interfaces;

public interface IFuelService
{
    Task<IList<FuelGradeDto>> GetFuelGradesAsync();
    Task<FuelGradeDto?> GetFuelGradeAsync(int id);
    Task<FuelGradeDto> CreateFuelGradeAsync(CreateFuelGradeRequest request);
    Task<FuelGradeDto?> UpdateFuelGradeAsync(int id, UpdateFuelGradeRequest request);

    Task<IList<PumpDto>> GetPumpsAsync();
    Task<PumpDto?> GetPumpAsync(int id);
    Task<PumpDto?> UpdatePumpStatusAsync(int id, UpdatePumpStatusRequest request);
    Task<FuelTransactionSummaryDto> AuthorisePumpAsync(int pumpId);
    Task<FuelTransactionSummaryDto> CompleteFuelDeliveryAsync(int pumpId, decimal volumeLitres);
}
