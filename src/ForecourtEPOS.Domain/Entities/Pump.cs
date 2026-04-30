using ForecourtEPOS.Domain.Enums;

namespace ForecourtEPOS.Domain.Entities;

public class Pump
{
    public int Id { get; set; }
    public int PumpNumber { get; set; }
    public int FuelGradeId { get; set; }
    public PumpStatus Status { get; set; } = PumpStatus.Available;
    public string? Description { get; set; }

    public FuelGrade FuelGrade { get; set; } = null!;
    public ICollection<FuelTransaction> Transactions { get; set; } = new List<FuelTransaction>();
}
