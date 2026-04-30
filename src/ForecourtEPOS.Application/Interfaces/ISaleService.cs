using ForecourtEPOS.Application.DTOs;

namespace ForecourtEPOS.Application.Interfaces;

public interface ISaleService
{
    Task<IList<SaleDto>> GetSalesAsync(DateTime? from = null, DateTime? to = null);
    Task<SaleDto?> GetSaleAsync(int id);
    Task<SaleDto> CreateSaleAsync(CreateSaleRequest request);
    Task<SaleDto?> VoidSaleAsync(int id, VoidSaleRequest request);
    Task<string> GenerateReceiptAsync(int saleId);
}
