namespace ForecourtEPOS.Application.DTOs;

public record FuelGradeDto(int Id, string Name, string Code, decimal UnitPricePerLitre, bool IsActive);

public record CreateFuelGradeRequest(string Name, string Code, decimal UnitPricePerLitre);

public record UpdateFuelGradeRequest(string? Name, decimal? UnitPricePerLitre, bool? IsActive);
