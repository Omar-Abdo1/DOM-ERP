using DomCoreERP.Core.Entities.Core;
using DomCoreERP.Core.Entities.Modules.Purchasing;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DomCoreERP.Repository.Configurations.Modules.Purchasing;

public class PurchaseReceiptItemConfiguration : IEntityTypeConfiguration<PurchaseReceiptItem>
{
    public void Configure(EntityTypeBuilder<PurchaseReceiptItem> b)
    {
        b.ToTable("PurchaseReceiptItems", t =>
        {
            t.HasCheckConstraint("CK_PurchaseReceiptItems_Quantity_Positive", "\"Quantity\" > 0");
        });

        b.HasKey(x => x.Id);

        b.Property(x => x.Quantity).HasPrecision(18, 4).IsRequired();
        b.Property(x => x.RowVersion).IsRowVersion();

        b.HasOne<Company>()
            .WithMany()
            .HasForeignKey(x => x.CompanyId)
            .OnDelete(DeleteBehavior.Restrict);

        b.HasOne(x => x.PurchaseReceipt)
            .WithMany(r => r.Items)
            .HasForeignKey(x => new { x.CompanyId, x.PurchaseReceiptId, x.PurchaseOrderId })
            .HasPrincipalKey(r => new { r.CompanyId, r.Id, r.PurchaseOrderId })
            .OnDelete(DeleteBehavior.Restrict);

        b.HasOne(x => x.PurchaseOrderItem)
            .WithMany(i => i.ReceiptItems)
            .HasForeignKey(x => new { x.CompanyId, x.PurchaseOrderId, x.PurchaseOrderItemId })
            .HasPrincipalKey(i => new { i.CompanyId, i.PurchaseOrderId, i.Id })
            .OnDelete(DeleteBehavior.Restrict);

        b.HasAlternateKey(x => new { x.CompanyId, x.Id });
        b.HasAlternateKey(x => new { x.CompanyId, x.PurchaseReceiptId, x.Id });
        b.HasIndex(x => new { x.CompanyId, x.PurchaseReceiptId });
        b.HasIndex(x => new { x.CompanyId, x.PurchaseOrderItemId });
    }
}