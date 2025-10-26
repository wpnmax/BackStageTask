using BackStageAbfStore.Api.Context;
using BackStageAbfStore.Api.Context.Models;
using BackStageAbfStore.Api.Models;
using BackStageAbfStore.Api.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace BackStageAbfStore.Api.Services;

public class BrandRepository(BackStageDbContext context) : IBrandRepository
{
    public async Task<Brand> CreateAsync(Brand brand, CancellationToken cancellationToken)
    {
        await context.Brands.AddAsync(brand, cancellationToken);
        await context.SaveChangesAsync(cancellationToken);
        
        return brand;
    }

    public async Task<Brand> EditAsync(Guid brandId, Brand newBrand, CancellationToken cancellationToken)
    {
        var existingBrand = await context.Brands.FirstOrDefaultAsync(x => x.Id == brandId, cancellationToken)
                              ?? throw new Exception("Brand not found");

        existingBrand.Name = newBrand.Name;
        
        await context.SaveChangesAsync(cancellationToken);

        return existingBrand;
    }

    public async Task DeleteAsync(Guid brandId, CancellationToken cancellationToken)
    {
        var existingBrand = await context.Brands.FirstOrDefaultAsync(x => x.Id == brandId, cancellationToken)
                              ?? throw new Exception("Brand not found");
        
        context.Brands.Remove(existingBrand);
        await context.SaveChangesAsync(cancellationToken);
    }

    public async Task<Brand> GetByIdAsync(Guid id, CancellationToken cancellationToken)
    {
        var existingBrand = await context.Brands.FirstOrDefaultAsync(x => x.Id == id, cancellationToken) ??
                              throw new Exception("Brand not found");
        
        return existingBrand;
    }
    
    public async Task<PaginatedResult<Brand>> GetAllPaginatedAsync(int page, int pageSize, string? search, string? subSection, CancellationToken cancellationToken)
    {
        page = Math.Max(1, page);

        var query = context.Brands
            .Include(x => x.Products)
            .AsNoTracking();

        if (!string.IsNullOrWhiteSpace(search))
            query = query.Where(p => EF.Functions.ILike(p.Name, $"%{search}%"));

        if (!string.IsNullOrWhiteSpace(subSection))
            query = query.Where(p => p.Products.Any(x => x.SubSection ==  subSection));
        
        var total = await query.CountAsync(cancellationToken);

        var items = await query
            .OrderBy(p => p.Id)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(p => p)
            .ToListAsync(cancellationToken);

        return new PaginatedResult<Brand>
        {
            Items = items,
            Page = page,
            PageSize = pageSize,
            TotalCount = total
        };
    }
}