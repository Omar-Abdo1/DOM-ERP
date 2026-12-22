using DomCoreERP.Core.Entities.Core;
using DomCoreERP.Core.Entities.Modules.Sales;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DomCoreERP.Repository.Configurations.Modules.Sales;

public class SalesReturnItemConfiguration : IEntityTypeConfiguration<SalesReturnItem>
{
    public void Configure(EntityTypeBuilder<SalesReturnItem> b)
    {
        b.ToTable("SalesReturnItems");
        b.HasKey(x => x.Id);

        b.Property(x => x.Quantity).HasPrecision(18, 4).IsRequired();
        b.Property(x => x.Restock).IsRequired();
       
        b.HasOne(x => x.SalesReturn)
            .WithMany(r => r.Items)
            .HasForeignKey(x => new { x.CompanyId, x.SalesReturnId })
            .HasPrincipalKey(r => new { r.CompanyId, r.Id })
            .OnDelete(DeleteBehavior.Restrict);

        b.HasOne(x => x.InvoiceItem)
            .WithMany()
            .HasForeignKey(x => new { x.CompanyId, x.InvoiceItemId })
            .HasPrincipalKey(i => new { i.CompanyId, i.Id })
            .OnDelete(DeleteBehavior.Restrict);

        b.HasIndex(x => new { x.CompanyId, x.SalesReturnId });
    }
}