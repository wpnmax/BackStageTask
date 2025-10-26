using BackStageAbfStore.Api.Services;
using BackStageAbfStore.Api.Services.Interfaces;

namespace BackStageAbfStore.Api.Extensions;

public static class DiExtension
{
    public static IServiceCollection SetupDiExtension(
        this IServiceCollection services
    )
    {
        services.AddTransient<IBrandRepository, BrandRepository>();
        services.AddTransient<IProductRepository, ProductRepository>();

        return services;
    }
}