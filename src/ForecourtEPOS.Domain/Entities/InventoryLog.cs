namespace ForecourtEPOS.Domain.Entities;

public class InventoryLog
{
    public int Id { get; set; }
    public int ProductId { get; set; }
    public int QuantityBefore { get; set; }
    public int QuantityAfter { get; set; }
    public int QuantityChange => QuantityAfter - QuantityBefore;
    public string Reason { get; set; } = string.Empty;
    public DateTime Timestamp { get; set; } = DateTime.UtcNow;
    public string? OperatorName { get; set; }

    public Product Product { get; set; } = null!;
}
