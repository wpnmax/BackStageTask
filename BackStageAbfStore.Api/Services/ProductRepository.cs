using System.Linq.Expressions;
using BackStageAbfStore.Api.Context;
using BackStageAbfStore.Api.Context.Models;
using BackStageAbfStore.Api.Models;
using BackStageAbfStore.Api.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace BackStageAbfStore.Api.Services;

public class ProductRepository(BackStageDbContext context) : IProductRepository
{
    public async Task<Product> CreateAsync(Product product, CancellationToken cancellationToken)
    {
        await context.Products.AddAsync(product, cancellationToken);
        await context.SaveChangesAsync(cancellationToken);
        
        return product;
    }

    public async Task<Product> EditAsync(Guid productId, Product newProduct, CancellationToken cancellationToken)
    {
        var existingProduct = await context.Products.FirstOrDefaultAsync(x => x.Id == productId, cancellationToken)
            ?? throw new Exception("Product not found");

        existingProduct.Name = newProduct.Name;
        existingProduct.Brand = newProduct.Brand;
        existingProduct.Pcs = newProduct.Pcs;
        existingProduct.Section = newProduct.Section;
        existingProduct.SubSection = newProduct.SubSection;
        existingProduct.UnitPrice = newProduct.UnitPrice;
        existingProduct.Weight = newProduct.Weight;
        existingProduct.ImageUrl = newProduct.ImageUrl;
        
        await context.SaveChangesAsync(cancellationToken);

        return existingProduct;
    }

    public async Task DeleteAsync(Guid productId, CancellationToken cancellationToken)
    {
        var existingProduct = await context.Products.FirstOrDefaultAsync(x => x.Id == productId, cancellationToken)
                              ?? throw new Exception("Product not found");
        
        context.Products.Remove(existingProduct);
        await context.SaveChangesAsync(cancellationToken);
    }

    public async Task<Product> GetByIdAsync(Guid id, CancellationToken cancellationToken)
    {
        var existingProduct = await context.Products
                                  .Include(x => x.Brand)
                                  .FirstOrDefaultAsync(x => x.Id == id, cancellationToken) ??
                            throw new Exception("Product not found");
        
        return existingProduct;
    }

    public async Task<PaginatedResult<Product>> GetAllPaginatedAsync(int page, int pageSize, string? search, string? subsection, string[]? filters, CancellationToken cancellationToken)
    {
        page = Math.Max(1, page);

        var query = context.Products
            .Include(x => x.Brand)
            .AsNoTracking();

        if (!string.IsNullOrWhiteSpace(search))
            query = query.Where(p => EF.Functions.ILike(p.Name, $"%{search}%"));

        if (!string.IsNullOrWhiteSpace(subsection))
            query = query.Where(p => EF.Functions.ILike(p.SubSection, $"%{subsection}%"));
        
        var brandFilters = (filters ?? Array.Empty<string>())
            .SelectMany(s => (s ?? string.Empty).Split(',', StringSplitOptions.RemoveEmptyEntries))
            .Select(s => s.Trim())
            .Where(s => s.Length > 0)
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .ToArray();
        
        if (brandFilters.Length > 0)
        {
            query = query.Where(p => brandFilters.Contains(p.Brand.Name));
        }
        
        var total = await query.CountAsync(cancellationToken);

        var items = await query
            .OrderBy(p => p.Id)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(p => p)
            .ToListAsync(cancellationToken);

        return new PaginatedResult<Product>
        {
            Items = items,
            Page = page,
            PageSize = pageSize,
            TotalCount = total
        };
    }
}