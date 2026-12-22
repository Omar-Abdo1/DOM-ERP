using DomCoreERP.Core.Entities.Core;
using DomCoreERP.Core.Entities.Modules.Purchasing;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DomCoreERP.Repository.Configurations.Modules.Purchasing;

public class SupplierInvoiceConfiguration : IEntityTypeConfiguration<SupplierInvoice>
{
    public void Configure(EntityTypeBuilder<SupplierInvoice> b)
    {
        b.ToTable("SupplierInvoices", t =>
        {
            t.HasCheckConstraint("CK_SupplierInvoices_Total_NonNegative", "\"Total\" >= 0");
            t.HasCheckConstraint("CK_SupplierInvoices_PaidAmount_NonNegative", "\"PaidAmount\" >= 0");
            t.HasCheckConstraint("CK_SupplierInvoices_PaidAmount_NotAboveTotal", "\"PaidAmount\" <= \"Total\"");
        });

        b.HasKey(x => x.Id);

        b.Property(x => x.Number).IsRequired().HasMaxLength(50);
        b.Property(x => x.Status).IsRequired().HasConversion<string>().HasMaxLength(30);
        b.Property(x => x.Total).HasPrecision(18, 2).IsRequired();
        b.Property(x => x.PaidAmount).HasPrecision(18, 2).IsRequired();
        b.Property(x => x.RowVersion).IsRowVersion();

        b.HasOne<Company>()
            .WithMany()
            .HasForeignKey(x => x.CompanyId)
            .OnDelete(DeleteBehavior.Restrict);

        b.HasOne(x => x.Supplier)
            .WithMany(s => s.SupplierInvoices)
            .HasForeignKey(x => new { x.CompanyId, x.SupplierId })
            .HasPrincipalKey(s => new { s.CompanyId, s.Id })
            .OnDelete(DeleteBehavior.Restrict);

        b.HasOne(x => x.PurchaseOrder)
            .WithMany(p => p.SupplierInvoices)
            .HasForeignKey(x => new { x.CompanyId, x.PurchaseOrderId, x.SupplierId })
            .HasPrincipalKey(p => new { p.CompanyId, p.Id, p.SupplierId })
            .OnDelete(DeleteBehavior.Restrict)
            .IsRequired(false);

        b.HasOne(x => x.CreatedByUser)
            .WithMany()
            .HasForeignKey(x => x.CreatedBy)
            .OnDelete(DeleteBehavior.Restrict);

        b.HasAlternateKey(x => new { x.CompanyId, x.Id });
        b.HasIndex(x => new { x.CompanyId, x.Number }).IsUnique();
        b.HasIndex(x => new { x.CompanyId, x.SupplierId, x.Status });
        b.HasIndex(x => new { x.CompanyId, x.PurchaseOrderId });
    }
}