using ForecourtEPOS.Domain.Enums;

namespace ForecourtEPOS.Domain.Entities;

public class FuelTransaction
{
    public int Id { get; set; }
    public int PumpId { get; set; }
    public int FuelGradeId { get; set; }
    public decimal UnitPricePerLitre { get; set; }
    public decimal VolumeLitres { get; set; }
    public decimal TotalAmount { get; set; }
    public FuelTransactionStatus Status { get; set; } = FuelTransactionStatus.Authorised;
    public DateTime AuthorisedAt { get; set; } = DateTime.UtcNow;
    public DateTime? CompletedAt { get; set; }
    public int? SaleId { get; set; }

    public Pump Pump { get; set; } = null!;
    public FuelGrade FuelGrade { get; set; } = null!;
    public Sale? Sale { get; set; }
}
