using BackStageAbfStore.Api.Context.Models;
using BackStageAbfStore.Api.Models;

namespace BackStageAbfStore.Api.Services.Interfaces;

public interface IProductRepository
{
    Task<Product> CreateAsync(Product product, CancellationToken cancellationToken);
    Task<Product> EditAsync(Guid productId, Product newProduct, CancellationToken cancellationToken);
    Task DeleteAsync(Guid productId, CancellationToken cancellationToken);

    Task<Product> GetByIdAsync(Guid id, CancellationToken cancellationToken);

    Task<PaginatedResult<Product>> GetAllPaginatedAsync(int page, int pageSize, string? search, string? subsection, string[]? filters,
        CancellationToken cancellationToken);
}