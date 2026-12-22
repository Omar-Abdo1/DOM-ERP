using DomCoreERP.Core.Entities;
using DomCoreERP.Core.Entities.Modules.Inventory;
using DomCoreERP.Core.Entities.Modules.Purchasing;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DomCoreERP.Repository.Configurations.Modules.Purchasing;

public class PurchaseReceiptConfiguration : IEntityTypeConfiguration<PurchaseReceipt>
{
    public void Configure(EntityTypeBuilder<PurchaseReceipt> b)
    {
        b.ToTable("PurchaseReceipts");
        b.HasKey(x => x.Id);

        b.Property(x => x.Number).IsRequired().HasMaxLength(50);

        b.HasOne<Company>()
            .WithMany()
            .HasForeignKey(x => x.CompanyId)
            .OnDelete(DeleteBehavior.Restrict);

        b.HasOne<PurchaseOrder>()
            .WithMany()
            .HasForeignKey(x => new { x.CompanyId, x.PurchaseOrderId })
            .HasPrincipalKey(x => new { x.CompanyId, x.Id })
            .OnDelete(DeleteBehavior.Restrict);

        b.HasOne<Warehouse>()
            .WithMany()
            .HasForeignKey(x => new { x.CompanyId, x.WarehouseId })
            .HasPrincipalKey(x => new { x.CompanyId, x.Id })
            .OnDelete(DeleteBehavior.Restrict);

        b.HasOne<User>()
            .WithMany()
            .HasForeignKey(x => x.ReceivedBy)
            .OnDelete(DeleteBehavior.Restrict);

        b.HasAlternateKey(x => new { x.CompanyId, x.Id });
        b.HasAlternateKey(x => new { x.CompanyId, x.Id, x.PurchaseOrderId });
        b.HasIndex(x => new { x.CompanyId, x.Number }).IsUnique();
        b.HasIndex(x => new { x.CompanyId, x.PurchaseOrderId, x.ReceivedDate });
        b.HasIndex(x => new { x.CompanyId, x.WarehouseId, x.ReceivedDate });
    }
}