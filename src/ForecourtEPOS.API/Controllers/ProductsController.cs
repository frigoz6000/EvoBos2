using ForecourtEPOS.Application.DTOs;
using ForecourtEPOS.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace ForecourtEPOS.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ProductsController : ControllerBase
{
    private readonly IProductService _productService;

    public ProductsController(IProductService productService) => _productService = productService;

    [HttpGet]
    public async Task<ActionResult<IList<ProductDto>>> GetAll([FromQuery] string? category, [FromQuery] string? search) =>
        Ok(await _productService.GetProductsAsync(category, search));

    [HttpGet("{id}")]
    public async Task<ActionResult<ProductDto>> Get(int id)
    {
        var result = await _productService.GetProductAsync(id);
        return result == null ? NotFound() : Ok(result);
    }

    [HttpGet("barcode/{barcode}")]
    public async Task<ActionResult<ProductDto>> GetByBarcode(string barcode)
    {
        var result = await _productService.GetProductByBarcodeAsync(barcode);
        return result == null ? NotFound() : Ok(result);
    }

    [HttpPost]
    public async Task<ActionResult<ProductDto>> Create(CreateProductRequest request)
    {
        var result = await _productService.CreateProductAsync(request);
        return CreatedAtAction(nameof(Get), new { id = result.Id }, result);
    }

    [HttpPatch("{id}")]
    public async Task<ActionResult<ProductDto>> Update(int id, UpdateProductRequest request)
    {
        var result = await _productService.UpdateProductAsync(id, request);
        return result == null ? NotFound() : Ok(result);
    }
}
