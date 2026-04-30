using ForecourtEPOS.Application.DTOs;

namespace ForecourtEPOS.Application.Interfaces;

public interface IReportService
{
    Task<ShiftReportDto?> GetCurrentShiftAsync();
    Task<ShiftReportDto> OpenShiftAsync(OpenShiftRequest request);
    Task<ShiftReportDto?> CloseShiftAsync(CloseShiftRequest request);
    Task<ShiftReportDto?> GetShiftReportAsync(int id);
    Task<IList<ShiftReportDto>> GetShiftReportsAsync(DateTime? from = null, DateTime? to = null);
    Task<ShiftReportDto?> GetEndOfDayReportAsync(DateTime date);
    Task AdjustInventoryAsync(InventoryAdjustRequest request);
}
