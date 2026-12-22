using DomCoreERP.Core.Entities.Core;
using DomCoreERP.Core.Entities.Modules.Finance;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DomCoreERP.Repository.Configurations.Modules.Finance;

public class AccountConfiguration : IEntityTypeConfiguration<Account>
{
    public void Configure(EntityTypeBuilder<Account> b)
    {
        b.ToTable("Accounts");
        b.HasKey(x => x.Id);

        b.Property(x => x.Name).IsRequired().HasMaxLength(200);
        b.Property(x => x.Type).IsRequired().HasConversion<string>().HasMaxLength(20);
        b.Property(x => x.OpeningBalance).HasPrecision(18, 2).IsRequired();
        b.Property(x => x.IsActive).IsRequired().HasDefaultValue(true);
        b.Property(x => x.RowVersion).IsRowVersion();

        b.HasOne<Company>()
            .WithMany()
            .HasForeignKey(x => x.CompanyId)
            .OnDelete(DeleteBehavior.Restrict);

        b.HasAlternateKey(x => new { x.CompanyId, x.Id });
        b.HasIndex(x => new { x.CompanyId, x.Name }).IsUnique();
        b.HasIndex(x => new { x.CompanyId, x.Type, x.IsActive });
    }
}