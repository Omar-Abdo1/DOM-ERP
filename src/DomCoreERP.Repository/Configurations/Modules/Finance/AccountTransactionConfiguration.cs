using DomCoreERP.Core.Entities;
using DomCoreERP.Core.Entities.Modules.Core;
using DomCoreERP.Core.Entities.Modules.Finance;
using DomCoreERP.Core.Entities.Modules.Purchasing;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DomCoreERP.Repository.Configurations.Modules.Finance;

public class AccountTransactionConfiguration : IEntityTypeConfiguration<AccountTransaction>
{
    public void Configure(EntityTypeBuilder<AccountTransaction> b)
    {
        b.ToTable("AccountTransactions", t =>
        {
            t.HasCheckConstraint("CK_AccountTransactions_Amount_NonZero", "\"Amount\" <> 0");

            t.HasCheckConstraint("CK_AccountTransactions_SignByType", @"
    (""Type"" = 'SalesReceipt'    AND ""Amount"" > 0) OR
    (""Type"" = 'SalesRefund'     AND ""Amount"" < 0) OR
    (""Type"" = 'PurchasePayment' AND ""Amount"" < 0) OR
    (""Type"" = 'ManualIncome'    AND ""Amount"" > 0) OR
    (""Type"" = 'ManualExpense'   AND ""Amount"" < 0) OR
    (""Type"" = 'Adjustment'      AND ""Amount"" <> 0)");

            t.HasCheckConstraint("CK_AccountTransactions_SourceByType", @"
    (""Type"" IN ('SalesReceipt','SalesRefund')
        AND ""SalesPaymentId"" IS NOT NULL AND ""SupplierPaymentId"" IS NULL) OR
    (""Type"" = 'PurchasePayment'
        AND ""SupplierPaymentId"" IS NOT NULL AND ""SalesPaymentId"" IS NULL) OR
    (""Type"" IN ('ManualIncome','ManualExpense','Adjustment')
        AND ""SalesPaymentId"" IS NULL AND ""SupplierPaymentId"" IS NULL)");
        });

        b.HasKey(x => x.Id);

        b.Property(x => x.Type).IsRequired().HasConversion<string>().HasMaxLength(30);
        b.Property(x => x.Amount).HasPrecision(18, 2).IsRequired();
        b.Property(x => x.Description).HasMaxLength(1000);

        b.HasOne<Company>()
            .WithMany()
            .HasForeignKey(x => x.CompanyId)
            .OnDelete(DeleteBehavior.Restrict);

        b.HasOne<Branch>()
            .WithMany()
            .HasForeignKey(x => new { x.CompanyId, x.BranchId })
            .HasPrincipalKey(x => new { x.CompanyId, x.Id })
            .OnDelete(DeleteBehavior.Restrict)
            .IsRequired(false);

        b.HasOne<Account>()
            .WithMany()
            .HasForeignKey(x => new { x.CompanyId, x.AccountId })
            .HasPrincipalKey(x => new { x.CompanyId, x.Id })
            .OnDelete(DeleteBehavior.Restrict);

        b.HasOne<FinanceCategory>()
            .WithMany()
            .HasForeignKey(x => new { x.CompanyId, x.FinanceCategoryId })
            .HasPrincipalKey(x => new { x.CompanyId, x.Id })
            .OnDelete(DeleteBehavior.Restrict)
            .IsRequired(false);

        b.HasOne<Payment>()
            .WithMany()
            .HasForeignKey(x => new { x.CompanyId, x.SalesPaymentId })
            .HasPrincipalKey(x => new { x.CompanyId, x.Id })
            .OnDelete(DeleteBehavior.Restrict)
            .IsRequired(false);

        b.HasOne<SupplierPayment>()
            .WithMany()
            .HasForeignKey(x => new { x.CompanyId, x.SupplierPaymentId })
            .HasPrincipalKey(x => new { x.CompanyId, x.Id })
            .OnDelete(DeleteBehavior.Restrict)
            .IsRequired(false);

        b.HasOne<User>()
            .WithMany()
            .HasForeignKey(x => x.CreatedBy)
            .OnDelete(DeleteBehavior.Restrict);

        b.HasIndex(x => new { x.CompanyId, x.AccountId, x.TransactionDate });
        b.HasIndex(x => new { x.CompanyId, x.BranchId });
        b.HasIndex(x => new { x.CompanyId, x.Type, x.TransactionDate });
        b.HasIndex(x => new { x.CompanyId, x.FinanceCategoryId });
        b.HasIndex(x => new { x.CompanyId, x.SalesPaymentId })
            .IsUnique()
            .HasFilter("\"SalesPaymentId\" IS NOT NULL");
        b.HasIndex(x => new { x.CompanyId, x.SupplierPaymentId })
            .IsUnique()
            .HasFilter("\"SupplierPaymentId\" IS NOT NULL");
    }
}