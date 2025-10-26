using BackStageAbfStore.Api.Context;
using Microsoft.EntityFrameworkCore;

namespace BackStageAbfStore.Api.Extensions;

public static class DbContextExtension
{
    public static IServiceCollection DbContextSetupExtension(
        this IServiceCollection services,
        WebApplicationBuilder builder
    )
    {
        services.AddDbContextFactory<BackStageDbContext>(o =>
            o.UseNpgsql(builder.Configuration.GetConnectionString("BackStageDbConnectionString")));

        return services;
    }
}