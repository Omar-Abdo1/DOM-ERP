using DomCoreERP.Core.Entities.Core;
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

        b.HasOne(x => x.Product)
            .WithOne(p => p.InventorySettings)
            .HasForeignKey<ProductInventorySettings>(x => new { x.CompanyId, x.ProductId })
            .HasPrincipalKey<Product>(p => new { p.CompanyId, p.Id })
            .OnDelete(DeleteBehavior.Restrict);
    }
}