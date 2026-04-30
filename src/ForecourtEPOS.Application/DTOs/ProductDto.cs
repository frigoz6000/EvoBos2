namespace ForecourtEPOS.Application.DTOs;

public record ProductDto(int Id, string Name, string? Barcode, string? Description, string? Category, decimal UnitPrice, int StockQuantity, bool IsActive);

public record CreateProductRequest(string Name, string? Barcode, string? Description, string? Category, decimal UnitPrice, int StockQuantity);

public record UpdateProductRequest(string? Name, decimal? UnitPrice, int? StockQuantity, bool? IsActive);
