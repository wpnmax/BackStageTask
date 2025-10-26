using BackStageAbfStore.Api.Context.Models;
using BackStageAbfStore.Api.Models;

namespace BackStageAbfStore.Api.Services.Interfaces;

public interface IBrandRepository
{
    Task<Brand> CreateAsync(Brand brand, CancellationToken cancellationToken);
    Task<Brand> EditAsync(Guid brandId, Brand newBrand, CancellationToken cancellationToken);
    Task DeleteAsync(Guid brandId, CancellationToken cancellationToken);

    Task<Brand> GetByIdAsync(Guid id, CancellationToken cancellationToken);

    Task<PaginatedResult<Brand>> GetAllPaginatedAsync(int page, int pageSize, string? search, string? subSection,
        CancellationToken cancellationToken);
}