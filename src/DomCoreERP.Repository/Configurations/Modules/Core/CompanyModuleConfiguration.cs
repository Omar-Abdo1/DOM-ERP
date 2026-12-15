using DomCoreERP.Core.Entities;
using DomCoreERP.Core.Entities.Modules.Core;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DomCoreERP.Repository.Configurations.Modules.Core;

public class CompanyModuleConfiguration : IEntityTypeConfiguration<CompanyModule>
{
    public void Configure(EntityTypeBuilder<CompanyModule> builder)
    {
        builder.ToTable("CompanyModules");
        builder.HasKey(cm => new { cm.CompanyId, cm.ModuleId });

        builder.Property(cm => cm.IsEnabled).IsRequired();
        builder.Property(cm => cm.AdminNote).HasMaxLength(1000);

        builder.HasOne(cm => cm.Company)
            .WithMany()
            .HasForeignKey(cm => cm.CompanyId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(cm => cm.Module)
            .WithMany()
            .HasForeignKey(cm => cm.ModuleId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne<User>()
            .WithMany()
            .HasForeignKey(cm => cm.EnabledBy)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne<User>()
            .WithMany()
            .HasForeignKey(cm => cm.DisabledBy)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(cm => new { cm.CompanyId, cm.IsEnabled });
    }
}