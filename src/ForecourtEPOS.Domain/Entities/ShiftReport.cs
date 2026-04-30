namespace ForecourtEPOS.Domain.Entities;

public class ShiftReport
{
    public int Id { get; set; }
    public DateTime ShiftDate { get; set; }
    public DateTime OpenedAt { get; set; } = DateTime.UtcNow;
    public DateTime? ClosedAt { get; set; }
    public string? OpenedBy { get; set; }
    public string? ClosedBy { get; set; }
    public decimal OpeningFloat { get; set; }
    public decimal ClosingFloat { get; set; }
    public decimal TotalCashSales { get; set; }
    public decimal TotalCardSales { get; set; }
    public decimal TotalFuelSales { get; set; }
    public decimal TotalProductSales { get; set; }
    public decimal TotalVoids { get; set; }
    public int TransactionCount { get; set; }
    public int VoidCount { get; set; }
    public bool IsClosed { get; set; } = false;

    public ICollection<Sale> Sales { get; set; } = new List<Sale>();
}
