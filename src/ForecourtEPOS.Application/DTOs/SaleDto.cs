using ForecourtEPOS.Domain.Enums;

namespace ForecourtEPOS.Application.DTOs;

public record SaleItemDto(int Id, int ProductId, string ProductName, int Quantity, decimal UnitPrice, decimal TotalPrice);

public record SaleDto(
    int Id,
    string ReceiptNumber,
    DateTime Timestamp,
    PaymentMethod PaymentMethod,
    decimal SubTotal,
    decimal TaxAmount,
    decimal TotalAmount,
    SaleStatus Status,
    string? CashierName,
    IList<SaleItemDto> Items,
    IList<FuelTransactionSummaryDto> FuelTransactions);

public record FuelTransactionSummaryDto(int Id, int PumpNumber, string FuelGradeName, decimal VolumeLitres, decimal TotalAmount);

public record CreateSaleRequest(
    PaymentMethod PaymentMethod,
    string? CashierName,
    IList<CreateSaleItemRequest> Items,
    IList<int>? FuelTransactionIds);

public record CreateSaleItemRequest(int ProductId, int Quantity);

public record VoidSaleRequest(string Reason);
