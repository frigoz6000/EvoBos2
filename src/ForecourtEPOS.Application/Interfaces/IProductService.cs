using ForecourtEPOS.Application.DTOs;

namespace ForecourtEPOS.Application.Interfaces;

public interface IProductService
{
    Task<IList<ProductDto>> GetProductsAsync(string? category = null, string? search = null);
    Task<ProductDto?> GetProductAsync(int id);
    Task<ProductDto?> GetProductByBarcodeAsync(string barcode);
    Task<ProductDto> CreateProductAsync(CreateProductRequest request);
    Task<ProductDto?> UpdateProductAsync(int id, UpdateProductRequest request);
}
