namespace ForecourtEPOS.Client.Models;

public record FuelGradeDto(int Id, string Name, string Code, decimal UnitPricePerLitre, bool IsActive);
public record PumpDto(int Id, int PumpNumber, int FuelGradeId, string FuelGradeName, PumpStatus Status, string? Description);
public record FuelTransactionSummaryDto(int Id, int PumpNumber, string FuelGradeName, decimal VolumeLitres, decimal TotalAmount);
public record ProductDto(int Id, string Name, string? Barcode, string? Description, string? Category, decimal UnitPrice, int StockQuantity, bool IsActive);
public record SaleItemDto(int Id, int ProductId, string ProductName, int Quantity, decimal UnitPrice, decimal TotalPrice);
public record SaleDto(int Id, string ReceiptNumber, DateTime Timestamp, PaymentMethod PaymentMethod, decimal SubTotal, decimal TaxAmount, decimal TotalAmount, SaleStatus Status, string? CashierName, IList<SaleItemDto> Items, IList<FuelTransactionSummaryDto> FuelTransactions);
public record ShiftReportDto(int Id, DateTime ShiftDate, DateTime OpenedAt, DateTime? ClosedAt, string? OpenedBy, string? ClosedBy, decimal OpeningFloat, decimal ClosingFloat, decimal TotalCashSales, decimal TotalCardSales, decimal TotalFuelSales, decimal TotalProductSales, decimal TotalVoids, int TransactionCount, int VoidCount, bool IsClosed);

public enum PumpStatus { Available, Authorised, Delivering, Offline }
public enum SaleStatus { Open, Completed, Voided }
public enum PaymentMethod { Cash, Card, Contactless, Voucher }

public class CreateSaleRequest
{
    public PaymentMethod PaymentMethod { get; set; }
    public string? CashierName { get; set; }
    public List<CreateSaleItemRequest> Items { get; set; } = new();
    public List<int>? FuelTransactionIds { get; set; }
}

public class CreateSaleItemRequest
{
    public int ProductId { get; set; }
    public int Quantity { get; set; }
}
