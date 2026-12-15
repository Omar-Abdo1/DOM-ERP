using DomCoreERP.Core.Entities;
using DomCoreERP.Core.Entities.Modules.Inventory;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;


public class ProductInventorySettingsConfiguration : IEntityTypeConfiguration<ProductInventorySettings>
{
    public void Configure(EntityTypeBuilder<ProductInventorySettings> b)
    {
        b.ToTable("ProductInventorySettings");
        b.HasKey(x => new { x.CompanyId, x.ProductId });

        b.Property(x => x.MinimumStock).HasPrecision(18, 4).IsRequired();
        b.Property(x => x.ReorderQuantity).HasPrecision(18, 4).IsRequired();

        b.HasOne<Product>()
            .WithOne()
            .HasForeignKey<ProductInventorySettings>(x => new { x.CompanyId, x.ProductId })
            .HasPrincipalKey<Product>(x => new { x.CompanyId, x.Id })
            .OnDelete(DeleteBehavior.Restrict);
    }
}