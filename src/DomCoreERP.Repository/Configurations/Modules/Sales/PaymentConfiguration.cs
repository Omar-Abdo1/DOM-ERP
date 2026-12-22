using DomCoreERP.Core.Entities.Core;
using DomCoreERP.Core.Entities.Core;
using DomCoreERP.Core.Entities.Modules.Finance;
using DomCoreERP.Core.Entities.Modules.Sales;

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DomCoreERP.Repository.Configurations.Modules.Sales;

public class PaymentConfiguration : IEntityTypeConfiguration<Payment>
{
    public void Configure(EntityTypeBuilder<Payment> b)
    {
        b.Property(b => b.RowVersion).IsRowVersion();
        
        b.Property(x => x.CustomFields).HasColumnType("jsonb");

        b.HasKey(p => p.Id);

        b.Property(p => p.Amount).HasPrecision(18, 2);
        b.Property(p => p.Reference).HasMaxLength(100);
        b.Property(p => p.Notes).HasMaxLength(2000);
        b.Property(p => p.PaymentMethod).HasMaxLength(50).IsRequired();

        b.Property(p => p.RowVersion).IsRowVersion();

        // ── FKs ──
        b.HasOne(p => p.Company)
            .WithMany(c => c.Payments)
            .HasForeignKey(p => p.CompanyId)
            .OnDelete(DeleteBehavior.Restrict);

        b.HasOne(p => p.Invoice)
            .WithMany(i => i.Payments)
            .HasForeignKey(p => new { p.CompanyId, p.InvoiceId })
            .HasPrincipalKey(i => new { i.CompanyId, i.Id })
            .OnDelete(DeleteBehavior.Restrict);

        b.HasOne(p => p.ReceivedByUser)
            .WithMany()
            .HasForeignKey(p => p.ReceivedBy)
            .OnDelete(DeleteBehavior.Restrict);
        
        b.HasOne(p => p.Branch)
            .WithMany()
            .HasForeignKey(p => new { p.CompanyId, p.BranchId })
            .HasPrincipalKey(x => new { x.CompanyId, x.Id })
            .OnDelete(DeleteBehavior.Restrict)
            .IsRequired(false);
    
        //Payments.AccountId -> Accounts(CompanyId, Id), nullable, no Finance dependency
        b.HasOne(p => p.Account)
            .WithMany()
            .HasForeignKey(p => new { p.CompanyId, p.AccountId })
            .HasPrincipalKey(a => new { a.CompanyId, a.Id })
            .OnDelete(DeleteBehavior.Restrict)
            .IsRequired(false);

        // ── Indexes ──
        b.HasIndex(p => new { p.CompanyId, p.PaymentDate });    // recent payments list
        b.HasIndex(p => p.InvoiceId);                            // payments for invoice
        
        b.Property(x => x.Kind).IsRequired().HasConversion<string>().HasMaxLength(20).HasDefaultValueSql("'Receipt'");
        b.Property(x => x.IdempotencyKey).HasMaxLength(100);
        b.Property(x => x.RequestHash).HasMaxLength(64);
        

        b.HasIndex(x => new { x.CompanyId, x.IdempotencyKey })
            .IsUnique()
            .HasFilter("\"IdempotencyKey\" IS NOT NULL");
        
        // Required as principal key for AccountTransactions.(CompanyId, SalesPaymentId)
        b.HasAlternateKey(p => new { p.CompanyId, p.Id });

       

        b.HasIndex(p => new { p.CompanyId, p.AccountId });
        
    }
}