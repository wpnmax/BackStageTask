using BackStageAbfStore.Api.Context.Models;
using BackStageAbfStore.Api.Models;
using BackStageAbfStore.Api.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace BackStageAbfStore.Api.Controllers;

[ApiController]
[Route("[controller]/[action]")]
public class BrandController(
    IBrandRepository brandRepository,
    ILogger<BrandController> logger)
    : ControllerBase
{
    [HttpPost]
    public async Task<Brand> CreateBrand(Brand newBrand, CancellationToken cancellationToken)
    {
        return await brandRepository.CreateAsync(newBrand, cancellationToken);
    }
    
    [HttpPost]
    public async Task<Brand> EditBrand(Guid brandId, Brand newBrand, CancellationToken cancellationToken)
    {
        return await brandRepository.EditAsync(brandId, newBrand, cancellationToken);
    }
    
    [HttpPost]
    public async Task DeleteBrand(Guid brandId, CancellationToken cancellationToken)
    {
        await brandRepository.DeleteAsync(brandId, cancellationToken);
    }
    
    [HttpGet]
    public async Task<Brand> GetBrandById(Guid brandId, CancellationToken cancellationToken)
    {
        return await brandRepository.GetByIdAsync(brandId, cancellationToken);
    }
    
    [HttpGet]
    public async Task<PaginatedResult<Brand>> GetAllBrandsPaginated(
        CancellationToken cancellationToken,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 10,
        [FromQuery] string? search = null,
        [FromQuery] string? subSection = null)
    {
        return await brandRepository.GetAllPaginatedAsync(page, pageSize, search, subSection, cancellationToken);
    }
}