namespace ForecourtEPOS.Domain.Entities;

public class Receipt
{
    public int Id { get; set; }
    public int SaleId { get; set; }
    public string Content { get; set; } = string.Empty;
    public DateTime PrintedAt { get; set; } = DateTime.UtcNow;

    public Sale Sale { get; set; } = null!;
}
