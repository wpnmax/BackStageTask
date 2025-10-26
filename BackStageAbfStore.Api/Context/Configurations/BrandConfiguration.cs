using BackStageAbfStore.Api.Context.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BackStageAbfStore.Api.Context.Configurations;

public class BrandConfiguration : IEntityTypeConfiguration<Brand>
{
    public void Configure(EntityTypeBuilder<Brand> b)
    {
        b.HasKey(x => new { x.Id });

        b.HasIndex(x => x.Name)
            .IsUnique();
        
        b.Property(x => x.Name)
            .IsRequired()
            .HasMaxLength(200);

        b.HasMany(x => x.Products)
            .WithOne(x => x.Brand)
            .HasForeignKey(x => x.BrandId);
    }
}