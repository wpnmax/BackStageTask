using BackStageAbfStore.Api.Context.Models;
using BackStageAbfStore.Api.Models;
using BackStageAbfStore.Api.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace BackStageAbfStore.Api.Controllers;

[ApiController]
[Route("[controller]/[action]")]
public class ProductController(
    IProductRepository productRepository,
    ILogger<ProductController> logger)
    : ControllerBase
{
    [HttpPost]
    public async Task<Product> CreateProduct(Product newProduct, CancellationToken cancellationToken)
    {
        return await productRepository.CreateAsync(newProduct, cancellationToken);
    }
    
    [HttpPost]
    public async Task<Product> EditProduct(Guid productId, Product newProduct, CancellationToken cancellationToken)
    {
        return await productRepository.EditAsync(productId, newProduct, cancellationToken);
    }
    
    [HttpPost]
    public async Task DeleteProduct(Guid productId, CancellationToken cancellationToken)
    {
        await productRepository.DeleteAsync(productId, cancellationToken);
    }
    
    [HttpGet]
    public async Task<Product> GetProductById(Guid productId, CancellationToken cancellationToken)
    {
        return await productRepository.GetByIdAsync(productId, cancellationToken);
    }
    
    [HttpGet]
    public async Task<PaginatedResult<Product>> GetAllProductsPaginated(
        CancellationToken cancellationToken,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 10,
        [FromQuery] string? search = null,
        [FromQuery] string? subsection = null,
        [FromQuery] string[]? filters = null)
    {
        return await productRepository.GetAllPaginatedAsync(page, pageSize, search, subsection, filters, cancellationToken);
    }
}