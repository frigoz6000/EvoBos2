using ForecourtEPOS.Application.DTOs;
using ForecourtEPOS.Application.Interfaces;
using ForecourtEPOS.Domain.Entities;
using ForecourtEPOS.Domain.Enums;
using ForecourtEPOS.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace ForecourtEPOS.Infrastructure.Services;

public class ReportService : IReportService
{
    private readonly ForecourtDbContext _db;

    public ReportService(ForecourtDbContext db) => _db = db;

    private static ShiftReportDto ToDto(ShiftReport r) => new(
        r.Id, r.ShiftDate, r.OpenedAt, r.ClosedAt, r.OpenedBy, r.ClosedBy,
        r.OpeningFloat, r.ClosingFloat, r.TotalCashSales, r.TotalCardSales,
        r.TotalFuelSales, r.TotalProductSales, r.TotalVoids,
        r.TransactionCount, r.VoidCount, r.IsClosed);

    public async Task<ShiftReportDto?> GetCurrentShiftAsync()
    {
        var shift = await _db.ShiftReports.FirstOrDefaultAsync(r => !r.IsClosed);
        return shift == null ? null : ToDto(shift);
    }

    public async Task<ShiftReportDto> OpenShiftAsync(OpenShiftRequest request)
    {
        var existing = await _db.ShiftReports.FirstOrDefaultAsync(r => !r.IsClosed);
        if (existing != null)
            throw new InvalidOperationException("A shift is already open");

        var shift = new ShiftReport
        {
            ShiftDate = DateTime.UtcNow.Date,
            OpenedBy = request.OpenedBy,
            OpeningFloat = request.OpeningFloat
        };
        _db.ShiftReports.Add(shift);
        await _db.SaveChangesAsync();
        return ToDto(shift);
    }

    public async Task<ShiftReportDto?> CloseShiftAsync(CloseShiftRequest request)
    {
        var shift = await _db.ShiftReports
            .Include(r => r.Sales).ThenInclude(s => s.Items)
            .Include(r => r.Sales).ThenInclude(s => s.FuelTransactions)
            .FirstOrDefaultAsync(r => !r.IsClosed);

        if (shift == null) return null;

        var completedSales = shift.Sales.Where(s => s.Status == SaleStatus.Completed).ToList();
        var voidedSales = shift.Sales.Where(s => s.Status == SaleStatus.Voided).ToList();

        shift.ClosedAt = DateTime.UtcNow;
        shift.ClosedBy = request.ClosedBy;
        shift.ClosingFloat = request.ClosingFloat;
        shift.IsClosed = true;
        shift.TransactionCount = completedSales.Count;
        shift.VoidCount = voidedSales.Count;

        foreach (var sale in completedSales)
        {
            var fuelTotal = sale.FuelTransactions.Sum(ft => ft.TotalAmount);
            var productTotal = sale.Items.Sum(i => i.TotalPrice);

            shift.TotalFuelSales += fuelTotal;
            shift.TotalProductSales += productTotal;

            if (sale.PaymentMethod == PaymentMethod.Cash)
                shift.TotalCashSales += sale.TotalAmount;
            else
                shift.TotalCardSales += sale.TotalAmount;
        }

        shift.TotalVoids = voidedSales.Sum(s => s.TotalAmount);

        await _db.SaveChangesAsync();
        return ToDto(shift);
    }

    public async Task<ShiftReportDto?> GetShiftReportAsync(int id)
    {
        var shift = await _db.ShiftReports.FindAsync(id);
        return shift == null ? null : ToDto(shift);
    }

    public async Task<IList<ShiftReportDto>> GetShiftReportsAsync(DateTime? from = null, DateTime? to = null)
    {
        var query = _db.ShiftReports.AsQueryable();
        if (from.HasValue) query = query.Where(r => r.ShiftDate >= from.Value.Date);
        if (to.HasValue) query = query.Where(r => r.ShiftDate <= to.Value.Date);
        return (await query.OrderByDescending(r => r.ShiftDate).ToListAsync()).Select(ToDto).ToList();
    }

    public async Task<ShiftReportDto?> GetEndOfDayReportAsync(DateTime date)
    {
        var shift = await _db.ShiftReports.FirstOrDefaultAsync(r => r.ShiftDate == date.Date);
        return shift == null ? null : ToDto(shift);
    }

    public async Task AdjustInventoryAsync(InventoryAdjustRequest request)
    {
        var product = await _db.Products.FindAsync(request.ProductId)
            ?? throw new InvalidOperationException($"Product {request.ProductId} not found");

        var log = new InventoryLog
        {
            ProductId = product.Id,
            QuantityBefore = product.StockQuantity,
            QuantityAfter = request.NewQuantity,
            Reason = request.Reason,
            OperatorName = request.OperatorName
        };

        product.StockQuantity = request.NewQuantity;
        _db.InventoryLogs.Add(log);
        await _db.SaveChangesAsync();
    }
}
