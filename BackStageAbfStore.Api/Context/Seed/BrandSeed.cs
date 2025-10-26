using BackStageAbfStore.Api.Context.Models;

namespace BackStageAbfStore.Api.Context.Seed;

public static class BrandSeed
{
    private static List<Brand> brandsToAdd = new List<Brand>()
    {
        new Brand(){ Name = "AC-Motoren GmbH"},
        new Brand(){ Name = "AEG"},
        new Brand(){ Name = "Almo"},
        new Brand(){ Name = "Alren"},
        new Brand(){ Name = "Amtecs"},
        new Brand(){ Name = "ATB"},
        new Brand(){ Name = "Atec France"},
        new Brand(){ Name = "BEVI"},
        new Brand(){ Name = "BGR"},
        new Brand(){ Name = "Bonora"},
        new Brand(){ Name = "Faulhaber"},
        new Brand(){ Name = "Siemens"},
    };
    
    public static async Task SeedAsync(IServiceProvider services)
    {
        using var scope = services.CreateScope();
        var dbContext = scope.ServiceProvider.GetRequiredService<BackStageDbContext>();

        foreach (var r in brandsToAdd)
        {
            if (!dbContext.Brands.Any(x => x.Name == r.Name))
            {
                dbContext.Brands.Add(r);
            }
        }
        
        await dbContext.SaveChangesAsync();
    }
}

