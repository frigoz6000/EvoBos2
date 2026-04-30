using ForecourtEPOS.Domain.Enums;

namespace ForecourtEPOS.Domain.Entities;

public class Sale
{
    public int Id { get; set; }
    public string ReceiptNumber { get; set; } = string.Empty;
    public DateTime Timestamp { get; set; } = DateTime.UtcNow;
    public PaymentMethod PaymentMethod { get; set; }
    public decimal SubTotal { get; set; }
    public decimal TaxAmount { get; set; }
    public decimal TotalAmount { get; set; }
    public SaleStatus Status { get; set; } = SaleStatus.Open;
    public string? CashierName { get; set; }
    public string? VoidReason { get; set; }
    public DateTime? VoidedAt { get; set; }
    public int? ShiftReportId { get; set; }

    public ICollection<SaleItem> Items { get; set; } = new List<SaleItem>();
    public ICollection<FuelTransaction> FuelTransactions { get; set; } = new List<FuelTransaction>();
    public Receipt? Receipt { get; set; }
    public ShiftReport? ShiftReport { get; set; }
}
