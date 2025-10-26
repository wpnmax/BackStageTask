using BackStageAbfStore.Api.Context.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BackStageAbfStore.Api.Context.Configurations;

public class ProductConfiguration: IEntityTypeConfiguration<Product>
{
    public void Configure(EntityTypeBuilder<Product> b)
    {
        b.HasKey(x => new { x.Id });
        
        b.Property(x => x.Section)
            .IsRequired()
            .HasMaxLength(200);
        
        b.Property(x => x.SubSection)
            .IsRequired()
            .HasMaxLength(200);
              
        b.Property(x => x.Name)
            .IsRequired()
            .HasMaxLength(200);
        
        b.Property(x => x.ImageUrl)
            .HasMaxLength(1000);
        
        b.HasOne(x => x.Brand)
            .WithMany(x => x.Products)
            .HasForeignKey(x => x.BrandId);
    }
}