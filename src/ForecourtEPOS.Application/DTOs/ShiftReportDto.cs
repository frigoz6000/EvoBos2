namespace ForecourtEPOS.Application.DTOs;

public record ShiftReportDto(
    int Id,
    DateTime ShiftDate,
    DateTime OpenedAt,
    DateTime? ClosedAt,
    string? OpenedBy,
    string? ClosedBy,
    decimal OpeningFloat,
    decimal ClosingFloat,
    decimal TotalCashSales,
    decimal TotalCardSales,
    decimal TotalFuelSales,
    decimal TotalProductSales,
    decimal TotalVoids,
    int TransactionCount,
    int VoidCount,
    bool IsClosed);

public record OpenShiftRequest(decimal OpeningFloat, string? OpenedBy);

public record CloseShiftRequest(decimal ClosingFloat, string? ClosedBy);

public record InventoryAdjustRequest(int ProductId, int NewQuantity, string Reason, string? OperatorName);
