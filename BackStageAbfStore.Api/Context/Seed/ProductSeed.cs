using BackStageAbfStore.Api.Context.Models;

namespace BackStageAbfStore.Api.Context.Seed;

public static class ProductSeed
{
    private static List<Product> productsToAdd = new List<Product>()
    {
        // -------- 1-Phase Motors --------
        new Product(){ImageUrl = "https://content.abf.store/productmedia-abf/e9c664075964babc42203e3bc00be34eb79f2db6_1322924_0001.jpg", Name = "AMEB71FT4B3", Pcs = 5, Section = "Electric Motors", SubSection = "1-phase-motors", UnitPrice = 129.9m, Weight = 4.6m, Brand = new Brand(){Name = "AEG"}},
        new Product(){ImageUrl = "https://content.abf.store/productmedia-abf/52668c6b6a441b90e6331d8c771dde983e73b99f_977802_1.jpg", Name = "ABS80A-2/HTB3", Pcs = 3, Section = "Electric Motors", SubSection = "1-phase-motors", UnitPrice = 175.0m, Weight = 6.8m, Brand = new Brand(){Name = "AC-Motoren GmbH"}},
        new Product(){ImageUrl = "https://content.abf.store/productmedia-abf/9003efb3052e48e252f4c115c1c57260000eaec1_1148786_1.jpg", Name = "MMP71K4-B5", Pcs = 3, Section = "Electric Motors", SubSection = "1-phase-motors", UnitPrice = 175.0m, Weight = 6.8m, Brand = new Brand(){Name = "Almo"}},
        new Product(){ImageUrl = "https://content.abf.store/productmedia-abf/3ea8bf030a897dd2fb018840730e2d662c58d4cb_1385846_0001.jpg", Name = "ALHL-90S-2-B14", Pcs = 3, Section = "Electric Motors", SubSection = "1-phase-motors", UnitPrice = 175.0m, Weight = 6.8m, Brand = new Brand(){Name = "Alren"}},
        new Product(){ImageUrl = "", Name = "HB90LD/4B5", Pcs = 2, Section = "Electric Motors", SubSection = "1-phase-motors", UnitPrice = 198.3m, Weight = 8.5m, Brand = new Brand(){Name = "Bonora"}},
        new Product(){ImageUrl = "https://content.abf.store/productmedia-abf/8b8175667891c1300ff446f63bd4c660a41d8684_1362351_0001.jpg", Name = "IEC80M20.75-B14", Pcs = 4, Section = "Electric Motors", SubSection = "1-phase-motors", UnitPrice = 118.0m, Weight = 3.9m, Brand = new Brand(){Name = "BGR"}},

        // -------- 3-Phase Motors --------
        new Product(){ImageUrl = "https://content.abf.store/productmedia-abf/83b8c078e5b12beaf3f45e7499d0a21d61c57417_1322930_0001.jpg", Name = "AMC71ZAA2B3", Pcs = 8, Section = "Electric Motors", SubSection = "3-phase-motors", UnitPrice = 155.4m, Weight = 5.6m, Brand = new Brand(){Name = "AEG"}},
        new Product(){ImageUrl = "https://content.abf.store/productmedia-abf/d64330c2c5f57a097ac14799e1ade3d1454c81cd_1324564_0001.jpg", Name = "FCMP280S-4/PHEB35", Pcs = 10, Section = "Electric Motors", SubSection = "3-phase-motors", UnitPrice = 210.8m, Weight = 9.2m, Brand = new Brand(){Name = "AC-Motoren GmbH"}},
        new Product(){ImageUrl = "https://content.abf.store/productmedia-abf/484817a62f728aef69f60dd291335480b6723e6e_1321149_0001.jpg", Name = "SG112M6/8WT-B3", Pcs = 5, Section = "Electric Motors", SubSection = "3-phase-motors", UnitPrice = 275.6m, Weight = 12.4m, Brand = new Brand(){Name = "BEVI"}},
        new Product(){ImageUrl = "", Name = "SFAE3-132-S2-2", Pcs = 2, Section = "Electric Motors", SubSection = "3-phase-motors", UnitPrice = 355.1m, Weight = 22.0m, Brand = new Brand(){Name = "ATB"}},

        // -------- DC Motors --------
        new Product(){ImageUrl = "https://content.abf.store/productmedia-abf/54ecdd895377f59c9fe38503e4fb248b697a0af6_1340621_0001.jpg", Name = "3557K024C-S", Pcs = 6, Section = "Electric Motors", SubSection = "dc-motors", UnitPrice = 240.0m, Weight = 4.9m, Brand = new Brand(){Name = "Faulhaber"}},

        // -------- Servo & Spindle Motors --------
        new Product(){ImageUrl = "https://content.abf.store/productmedia-abf/24c0b56b1093a0548ff9a26f51fff55250e05b88_1519291_1.jpeg", Name = "1FT6105-1AC71-3AH1", Pcs = 4, Section = "Electric Motors", SubSection = "servo-and-spindle-motors", UnitPrice = 425.0m, Weight = 3.3m, Brand = new Brand(){Name = "Siemens"}},

        // -------- Other Motors --------
        new Product(){ImageUrl = "https://content.abf.store/productmedia-abf/653bbc76c5da55625752e031d7fa1b21da9d4049_1522203_1.jpeg", Name = "1LE1023-1BA23-3FA4-Z", Pcs = 5, Section = "Electric Motors", SubSection = "other-motors", UnitPrice = 280.0m, Weight = 7.2m, Brand = new Brand(){Name = "Siemens"}},
    };
    
    public static async Task SeedAsync(IServiceProvider services)
    {
        using var scope = services.CreateScope();
        var dbContext = scope.ServiceProvider.GetRequiredService<BackStageDbContext>();

        foreach (var p in productsToAdd)
        {
            if (!dbContext.Products.Any(x => x.Name == p.Name))
            {
                var existingBrand = dbContext.Brands.FirstOrDefault(x => x.Name == p.Brand.Name) ?? 
                                    throw new Exception($"Brand {p.Brand.Name} does not exist");
                
                dbContext.Products.Add(new Product()
                {
                    ImageUrl = p.ImageUrl,
                    Name = p.Name,
                    Pcs = p.Pcs,
                    Section = p.Section,
                    SubSection = p.SubSection,
                    UnitPrice = p.UnitPrice,
                    Weight = p.Weight,
                    Brand = existingBrand
                });
            }
        }
        
        await dbContext.SaveChangesAsync();
    }
}