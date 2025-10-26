using BackStageAbfStore.Api.Context.Configurations;
using BackStageAbfStore.Api.Context.Models;
using Microsoft.EntityFrameworkCore;

namespace BackStageAbfStore.Api.Context;

public sealed class BackStageDbContext(DbContextOptions<BackStageDbContext> options) : DbContext(options)
{
    public DbSet<Brand> Brands { get; set; }
    public DbSet<Product> Products { get; set; }
    
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(BrandConfiguration).Assembly);
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(ProductConfiguration).Assembly);
    }
}