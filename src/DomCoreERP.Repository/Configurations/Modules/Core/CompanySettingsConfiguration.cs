using DomCoreERP.Core.Entities;
using DomCoreERP.Core.Entities.Modules.Core;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DomCoreERP.Repository.Configurations.Modules.Core;

public class CompanySettingsConfiguration : IEntityTypeConfiguration<CompanySettings>
{
    public void Configure(EntityTypeBuilder<CompanySettings> b)
    {
        b.ToTable("CompanySettings");
        b.HasKey(x => x.CompanyId);

        b.Property(x => x.Currency).IsRequired().HasMaxLength(10);
        b.Property(x => x.TimeZone).IsRequired().HasMaxLength(100);
        b.Property(x => x.InvoicePrefix).IsRequired().HasMaxLength(20);
        b.Property(x => x.POPrefix).IsRequired().HasMaxLength(20);
        b.Property(x => x.GRNPrefix).IsRequired().HasMaxLength(20);
        b.Property(x => x.RefundThreshold).HasPrecision(18, 2).IsRequired();
        b.Property(x => x.SupportSessionMaxHours).IsRequired();

        b.HasOne(x => x.Company)
            .WithOne()
            .HasForeignKey<CompanySettings>(x => x.CompanyId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}