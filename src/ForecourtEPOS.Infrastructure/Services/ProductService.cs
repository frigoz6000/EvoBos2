using ForecourtEPOS.Application.DTOs;
using ForecourtEPOS.Application.Interfaces;
using ForecourtEPOS.Domain.Entities;
using ForecourtEPOS.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace ForecourtEPOS.Infrastructure.Services;

public class ProductService : IProductService
{
    private readonly ForecourtDbContext _db;

    public ProductService(ForecourtDbContext db) => _db = db;

    private static ProductDto ToDto(Product p) =>
        new(p.Id, p.Name, p.Barcode, p.Description, p.Category, p.UnitPrice, p.StockQuantity, p.IsActive);

    public async Task<IList<ProductDto>> GetProductsAsync(string? category = null, string? search = null)
    {
        var query = _db.Products.AsQueryable();
        if (!string.IsNullOrWhiteSpace(category))
            query = query.Where(p => p.Category == category);
        if (!string.IsNullOrWhiteSpace(search))
            query = query.Where(p => p.Name.Contains(search) || (p.Barcode != null && p.Barcode.Contains(search)));
        return await query.Select(p => ToDto(p)).ToListAsync();
    }

    public async Task<ProductDto?> GetProductAsync(int id)
    {
        var p = await _db.Products.FindAsync(id);
        return p == null ? null : ToDto(p);
    }

    public async Task<ProductDto?> GetProductByBarcodeAsync(string barcode)
    {
        var p = await _db.Products.FirstOrDefaultAsync(x => x.Barcode == barcode);
        return p == null ? null : ToDto(p);
    }

    public async Task<ProductDto> CreateProductAsync(CreateProductRequest request)
    {
        var p = new Product
        {
            Name = request.Name,
            Barcode = request.Barcode,
            Description = request.Description,
            Category = request.Category,
            UnitPrice = request.UnitPrice,
            StockQuantity = request.StockQuantity
        };
        _db.Products.Add(p);
        await _db.SaveChangesAsync();
        return ToDto(p);
    }

    public async Task<ProductDto?> UpdateProductAsync(int id, UpdateProductRequest request)
    {
        var p = await _db.Products.FindAsync(id);
        if (p == null) return null;

        if (request.Name != null) p.Name = request.Name;
        if (request.UnitPrice.HasValue) p.UnitPrice = request.UnitPrice.Value;
        if (request.StockQuantity.HasValue) p.StockQuantity = request.StockQuantity.Value;
        if (request.IsActive.HasValue) p.IsActive = request.IsActive.Value;

        await _db.SaveChangesAsync();
        return ToDto(p);
    }
}
