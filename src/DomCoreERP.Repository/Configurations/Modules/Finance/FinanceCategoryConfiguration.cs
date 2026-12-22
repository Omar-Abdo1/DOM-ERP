using DomCoreERP.Core.Entities.Core;
using DomCoreERP.Core.Entities.Modules.Finance;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DomCoreERP.Repository.Configurations.Modules.Finance;

public class FinanceCategoryConfiguration : IEntityTypeConfiguration<FinanceCategory>
{
    public void Configure(EntityTypeBuilder<FinanceCategory> b)
    {
        b.ToTable("FinanceCategories");
        b.HasKey(x => x.Id);

        b.Property(x => x.Name).IsRequired().HasMaxLength(200);
        b.Property(x => x.Direction).IsRequired().HasConversion<string>().HasMaxLength(10);
        b.Property(x => x.IsActive).IsRequired().HasDefaultValue(true);

        b.HasOne<Company>()
            .WithMany()
            .HasForeignKey(x => x.CompanyId)
            .OnDelete(DeleteBehavior.Restrict);

        b.HasAlternateKey(x => new { x.CompanyId, x.Id });
        b.HasIndex(x => new { x.CompanyId, x.Name, x.Direction }).IsUnique();
        b.HasIndex(x => new { x.CompanyId, x.Direction, x.IsActive });
    }
}