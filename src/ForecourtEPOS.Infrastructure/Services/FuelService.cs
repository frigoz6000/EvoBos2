using ForecourtEPOS.Application.DTOs;
using ForecourtEPOS.Application.Interfaces;
using ForecourtEPOS.Domain.Entities;
using ForecourtEPOS.Domain.Enums;
using ForecourtEPOS.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace ForecourtEPOS.Infrastructure.Services;

public class FuelService : IFuelService
{
    private readonly ForecourtDbContext _db;

    public FuelService(ForecourtDbContext db) => _db = db;

    public async Task<IList<FuelGradeDto>> GetFuelGradesAsync()
    {
        return await _db.FuelGrades
            .Select(fg => new FuelGradeDto(fg.Id, fg.Name, fg.Code, fg.UnitPricePerLitre, fg.IsActive))
            .ToListAsync();
    }

    public async Task<FuelGradeDto?> GetFuelGradeAsync(int id)
    {
        var fg = await _db.FuelGrades.FindAsync(id);
        return fg == null ? null : new FuelGradeDto(fg.Id, fg.Name, fg.Code, fg.UnitPricePerLitre, fg.IsActive);
    }

    public async Task<FuelGradeDto> CreateFuelGradeAsync(CreateFuelGradeRequest request)
    {
        var fg = new FuelGrade
        {
            Name = request.Name,
            Code = request.Code,
            UnitPricePerLitre = request.UnitPricePerLitre
        };
        _db.FuelGrades.Add(fg);
        await _db.SaveChangesAsync();
        return new FuelGradeDto(fg.Id, fg.Name, fg.Code, fg.UnitPricePerLitre, fg.IsActive);
    }

    public async Task<FuelGradeDto?> UpdateFuelGradeAsync(int id, UpdateFuelGradeRequest request)
    {
        var fg = await _db.FuelGrades.FindAsync(id);
        if (fg == null) return null;

        if (request.Name != null) fg.Name = request.Name;
        if (request.UnitPricePerLitre.HasValue) fg.UnitPricePerLitre = request.UnitPricePerLitre.Value;
        if (request.IsActive.HasValue) fg.IsActive = request.IsActive.Value;

        await _db.SaveChangesAsync();
        return new FuelGradeDto(fg.Id, fg.Name, fg.Code, fg.UnitPricePerLitre, fg.IsActive);
    }

    public async Task<IList<PumpDto>> GetPumpsAsync()
    {
        return await _db.Pumps.Include(p => p.FuelGrade)
            .Select(p => new PumpDto(p.Id, p.PumpNumber, p.FuelGradeId, p.FuelGrade.Name, p.Status, p.Description))
            .ToListAsync();
    }

    public async Task<PumpDto?> GetPumpAsync(int id)
    {
        var pump = await _db.Pumps.Include(p => p.FuelGrade).FirstOrDefaultAsync(p => p.Id == id);
        return pump == null ? null : new PumpDto(pump.Id, pump.PumpNumber, pump.FuelGradeId, pump.FuelGrade.Name, pump.Status, pump.Description);
    }

    public async Task<PumpDto?> UpdatePumpStatusAsync(int id, UpdatePumpStatusRequest request)
    {
        var pump = await _db.Pumps.Include(p => p.FuelGrade).FirstOrDefaultAsync(p => p.Id == id);
        if (pump == null) return null;
        pump.Status = request.Status;
        await _db.SaveChangesAsync();
        return new PumpDto(pump.Id, pump.PumpNumber, pump.FuelGradeId, pump.FuelGrade.Name, pump.Status, pump.Description);
    }

    public async Task<FuelTransactionSummaryDto> AuthorisePumpAsync(int pumpId)
    {
        var pump = await _db.Pumps.Include(p => p.FuelGrade).FirstOrDefaultAsync(p => p.Id == pumpId)
            ?? throw new InvalidOperationException($"Pump {pumpId} not found");

        if (pump.Status != PumpStatus.Available)
            throw new InvalidOperationException($"Pump {pump.PumpNumber} is not available (status: {pump.Status})");

        pump.Status = PumpStatus.Authorised;

        var tx = new FuelTransaction
        {
            PumpId = pumpId,
            FuelGradeId = pump.FuelGradeId,
            UnitPricePerLitre = pump.FuelGrade.UnitPricePerLitre,
            Status = FuelTransactionStatus.Authorised
        };

        _db.FuelTransactions.Add(tx);
        await _db.SaveChangesAsync();

        return new FuelTransactionSummaryDto(tx.Id, pump.PumpNumber, pump.FuelGrade.Name, 0, 0);
    }

    public async Task<FuelTransactionSummaryDto> CompleteFuelDeliveryAsync(int pumpId, decimal volumeLitres)
    {
        var pump = await _db.Pumps.Include(p => p.FuelGrade).FirstOrDefaultAsync(p => p.Id == pumpId)
            ?? throw new InvalidOperationException($"Pump {pumpId} not found");

        var tx = await _db.FuelTransactions
            .Where(t => t.PumpId == pumpId && t.Status == FuelTransactionStatus.Authorised)
            .OrderByDescending(t => t.AuthorisedAt)
            .FirstOrDefaultAsync()
            ?? throw new InvalidOperationException($"No authorised transaction found for pump {pumpId}");

        tx.VolumeLitres = volumeLitres;
        tx.TotalAmount = Math.Round(volumeLitres * tx.UnitPricePerLitre, 2);
        tx.Status = FuelTransactionStatus.Completed;
        tx.CompletedAt = DateTime.UtcNow;

        pump.Status = PumpStatus.Available;

        await _db.SaveChangesAsync();
        return new FuelTransactionSummaryDto(tx.Id, pump.PumpNumber, pump.FuelGrade.Name, tx.VolumeLitres, tx.TotalAmount);
    }
}
