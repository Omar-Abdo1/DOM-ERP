using DomCoreERP.Core.Entities.Core;
using DomCoreERP.Core.Entities.Modules.Purchasing;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DomCoreERP.Repository.Configurations.Modules.Purchasing;

public class PurchaseReturnItemConfiguration : IEntityTypeConfiguration<PurchaseReturnItem>
{
    public void Configure(EntityTypeBuilder<PurchaseReturnItem> b)
    {
        b.ToTable("PurchaseReturnItems", t =>
        {
            t.HasCheckConstraint("CK_PurchaseReturnItems_Quantity_Positive", "\"Quantity\" > 0");
        });

        b.HasKey(x => x.Id);

        b.Property(x => x.Quantity).HasPrecision(18, 4).IsRequired();

        b.HasOne<Company>()
            .WithMany()
            .HasForeignKey(x => x.CompanyId)
            .OnDelete(DeleteBehavior.Restrict);

        b.HasOne(x => x.PurchaseReturn)
            .WithMany(r => r.Items)
            .HasForeignKey(x => new { x.CompanyId, x.PurchaseReturnId, x.PurchaseReceiptId })
            .HasPrincipalKey(r => new { r.CompanyId, r.Id, r.PurchaseReceiptId })
            .OnDelete(DeleteBehavior.Restrict);

        b.HasOne(x => x.PurchaseReceiptItem)
            .WithMany(i => i.ReturnItems)
            .HasForeignKey(x => new { x.CompanyId, x.PurchaseReceiptId, x.PurchaseReceiptItemId })
            .HasPrincipalKey(i => new { i.CompanyId, i.PurchaseReceiptId, i.Id })
            .OnDelete(DeleteBehavior.Restrict);

        b.HasIndex(x => new { x.CompanyId, x.PurchaseReturnId });
        b.HasIndex(x => new { x.CompanyId, x.PurchaseReceiptItemId });
    }
}