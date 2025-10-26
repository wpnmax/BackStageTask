namespace BackStageAbfStore.Api.Extensions;

public static class CorsExtension
{
    public static IServiceCollection SetupCorsExtension(
        this IServiceCollection services
    )
    {
        services.AddCors(options =>
        {
            options.AddPolicy(name: "BackStagePolicy",
                policy =>
                {
                    policy.WithOrigins(
                            "http://localhost",
                            "http://host.docker.internal")
                        .AllowAnyHeader()
                        .AllowAnyMethod()
                        .AllowCredentials();
                });
        });

        return services;
    }
}