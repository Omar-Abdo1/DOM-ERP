using DomCoreERP.Core.Entities.Core;
using DomCoreERP.Core.Entities.Modules.Purchasing;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DomCoreERP.Repository.Configurations.Modules.Purchasing;

public class PurchaseOrderItemConfiguration : IEntityTypeConfiguration<PurchaseOrderItem>
{
    public void Configure(EntityTypeBuilder<PurchaseOrderItem> b)
    {
        b.ToTable("PurchaseOrderItems", t =>
        {
            t.HasCheckConstraint("CK_PurchaseOrderItems_OrderedQuantity_Positive", "\"OrderedQuantity\" > 0");
            t.HasCheckConstraint("CK_PurchaseOrderItems_ReceivedQuantity_NonNegative", "\"ReceivedQuantity\" >= 0");
            t.HasCheckConstraint("CK_PurchaseOrderItems_ReceivedQuantity_NotAboveOrdered", "\"ReceivedQuantity\" <= \"OrderedQuantity\"");
            t.HasCheckConstraint("CK_PurchaseOrderItems_UnitPrice_NonNegative", "\"UnitPrice\" >= 0");
            t.HasCheckConstraint("CK_PurchaseOrderItems_LineTotal_NonNegative", "\"LineTotal\" >= 0");
        });

        b.HasKey(x => x.Id);

        b.Property(x => x.OrderedQuantity).HasPrecision(18, 4).IsRequired();
        b.Property(x => x.ReceivedQuantity).HasPrecision(18, 4).IsRequired();
        b.Property(x => x.UnitPrice).HasPrecision(18, 2).IsRequired();
        b.Property(x => x.LineTotal).HasPrecision(18, 2).IsRequired();

        b.HasOne<Company>()
            .WithMany()
            .HasForeignKey(x => x.CompanyId)
            .OnDelete(DeleteBehavior.Restrict);

        b.HasOne(x => x.PurchaseOrder)
            .WithMany(p => p.Items)
            .HasForeignKey(x => new { x.CompanyId, x.PurchaseOrderId })
            .HasPrincipalKey(p => new { p.CompanyId, p.Id })
            .OnDelete(DeleteBehavior.Restrict);

        b.HasOne(x => x.Product)
            .WithMany(p => p.PurchaseOrderItems)
            .HasForeignKey(x => new { x.CompanyId, x.ProductId })
            .HasPrincipalKey(p => new { p.CompanyId, p.Id })
            .OnDelete(DeleteBehavior.Restrict);

        b.HasAlternateKey(x => new { x.CompanyId, x.Id });
        b.HasAlternateKey(x => new { x.CompanyId, x.PurchaseOrderId, x.Id });
        b.HasIndex(x => new { x.CompanyId, x.PurchaseOrderId });
        b.HasIndex(x => new { x.CompanyId, x.ProductId });
    }
}