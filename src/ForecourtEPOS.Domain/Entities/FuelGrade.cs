namespace ForecourtEPOS.Domain.Entities;

public class FuelGrade
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Code { get; set; } = string.Empty;
    public decimal UnitPricePerLitre { get; set; }
    public bool IsActive { get; set; } = true;

    public ICollection<Pump> Pumps { get; set; } = new List<Pump>();
    public ICollection<FuelTransaction> Transactions { get; set; } = new List<FuelTransaction>();
}
