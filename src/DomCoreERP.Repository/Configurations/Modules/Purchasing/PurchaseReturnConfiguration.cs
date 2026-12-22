using DomCoreERP.Core.Entities;
using DomCoreERP.Core.Entities.Modules.Purchasing;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DomCoreERP.Repository.Configurations.Modules.Purchasing;

public class PurchaseReturnConfiguration : IEntityTypeConfiguration<PurchaseReturn>
{
    public void Configure(EntityTypeBuilder<PurchaseReturn> b)
    {
        b.ToTable("PurchaseReturns");
        b.HasKey(x => x.Id);

        b.Property(x => x.Number).IsRequired().HasMaxLength(50);
        b.Property(x => x.Status).IsRequired().HasConversion<string>().HasMaxLength(30);
        b.Property(x => x.Reason).HasMaxLength(1000);

        b.HasOne<Company>()
            .WithMany()
            .HasForeignKey(x => x.CompanyId)
            .OnDelete(DeleteBehavior.Restrict);

        b.HasOne<PurchaseReceipt>()
            .WithMany()
            .HasForeignKey(x => new { x.CompanyId, x.PurchaseReceiptId })
            .HasPrincipalKey(x => new { x.CompanyId, x.Id })
            .OnDelete(DeleteBehavior.Restrict);

        b.HasOne<User>()
            .WithMany()
            .HasForeignKey(x => x.CreatedBy)
            .OnDelete(DeleteBehavior.Restrict);

        b.HasAlternateKey(x => new { x.CompanyId, x.Id });
        b.HasAlternateKey(x => new { x.CompanyId, x.Id, x.PurchaseReceiptId });
        b.HasIndex(x => new { x.CompanyId, x.Number }).IsUnique();
        b.HasIndex(x => new { x.CompanyId, x.PurchaseReceiptId });
        b.HasIndex(x => new { x.CompanyId, x.Status });
    }
}