using DomCoreERP.Core.Entities.Core;
using DomCoreERP.Core.Entities.Modules.Inventory;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DomCoreERP.Repository.Configurations.Modules.Inventory;

public class StockTransferItemConfiguration : IEntityTypeConfiguration<StockTransferItem>
{
    public void Configure(EntityTypeBuilder<StockTransferItem> b)
    {
        b.ToTable("StockTransferItems");
        b.HasKey(x => x.Id);

        b.Property(x => x.Quantity).HasPrecision(18, 4).IsRequired();

        b.HasOne(x => x.StockTransfer)
            .WithMany(t => t.Items)
            .HasForeignKey(x => new { x.CompanyId, x.StockTransferId })
            .HasPrincipalKey(t => new { t.CompanyId, t.Id })
            .OnDelete(DeleteBehavior.Restrict);

        b.HasOne(x => x.Product)
            .WithMany(p => p.StockTransferItems)
            .HasForeignKey(x => new { x.CompanyId, x.ProductId })
            .HasPrincipalKey(p => new { p.CompanyId, p.Id })
            .OnDelete(DeleteBehavior.Restrict);

        b.HasIndex(x => new { x.CompanyId, x.StockTransferId });
        b.HasIndex(x => new { x.CompanyId, x.ProductId });
    }
}   