using DomCoreERP.Core.Entities.Core;
using DomCoreERP.Core.Entities.Modules.Finance;
using DomCoreERP.Core.Entities.Modules.Purchasing;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DomCoreERP.Repository.Configurations.Modules.Purchasing;

public class SupplierPaymentConfiguration : IEntityTypeConfiguration<SupplierPayment>
{
    public void Configure(EntityTypeBuilder<SupplierPayment> b)
    {
        b.ToTable("SupplierPayments", t =>
        {
            t.HasCheckConstraint("CK_SupplierPayments_Amount_Positive", "\"Amount\" > 0");
        });

        b.HasKey(x => x.Id);

        b.Property(x => x.Amount).HasPrecision(18, 2).IsRequired();
        b.Property(x => x.IdempotencyKey).HasMaxLength(100);
        b.Property(x => x.RequestHash).HasMaxLength(64);
        b.Property(x => x.RowVersion).IsRowVersion();

        b.HasOne<Company>()
            .WithMany()
            .HasForeignKey(x => x.CompanyId)
            .OnDelete(DeleteBehavior.Restrict);

        b.HasOne(x => x.SupplierInvoice)
            .WithMany(i => i.Payments)
            .HasForeignKey(x => new { x.CompanyId, x.SupplierInvoiceId })
            .HasPrincipalKey(i => new { i.CompanyId, i.Id })
            .OnDelete(DeleteBehavior.Restrict);

        b.HasOne(x => x.Account)
            .WithMany()
            .HasForeignKey(x => new { x.CompanyId, x.AccountId })
            .HasPrincipalKey(a => new { a.CompanyId, a.Id })
            .OnDelete(DeleteBehavior.Restrict)
            .IsRequired(false);

        b.HasOne(x => x.CreatedByUser)
            .WithMany()
            .HasForeignKey(x => x.CreatedBy)
            .OnDelete(DeleteBehavior.Restrict);

        b.HasAlternateKey(x => new { x.CompanyId, x.Id });
        b.HasIndex(x => new { x.CompanyId, x.SupplierInvoiceId, x.PaymentDate });
        b.HasIndex(x => new { x.CompanyId, x.AccountId });
        b.HasIndex(x => new { x.CompanyId, x.IdempotencyKey })
            .IsUnique()
            .HasFilter("\"IdempotencyKey\" IS NOT NULL");
    }
}