using ForecourtEPOS.Domain.Enums;

namespace ForecourtEPOS.Application.DTOs;

public record PumpDto(int Id, int PumpNumber, int FuelGradeId, string FuelGradeName, PumpStatus Status, string? Description);

public record UpdatePumpStatusRequest(PumpStatus Status);

public record AuthorisePumpRequest(int PumpId);

public record CompleteFuelDeliveryRequest(int PumpId, decimal VolumeLitres);
