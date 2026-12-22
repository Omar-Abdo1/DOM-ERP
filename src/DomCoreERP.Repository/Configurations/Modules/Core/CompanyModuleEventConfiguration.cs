using DomCoreERP.Core.Entities;
using DomCoreERP.Core.Entities.Modules.Core;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DomCoreERP.Repository.Configurations.Modules.Core;

public class CompanyModuleEventConfiguration : IEntityTypeConfiguration<CompanyModuleEvent>
{
    public void Configure(EntityTypeBuilder<CompanyModuleEvent> builder)
    {
        builder.ToTable("CompanyModuleEvents");
        builder.HasKey(e => e.Id);

        builder.Property(e => e.Action).IsRequired().HasMaxLength(20);
        builder.Property(e => e.At).IsRequired();
        builder.Property(e => e.Note).HasMaxLength(1000);

        builder.HasOne(e => e.Company)
            .WithMany()
            .HasForeignKey(e => e.CompanyId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(e => e.Module)
            .WithMany(m => m.Events)
            .HasForeignKey(e => e.ModuleId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(e => e.ByUser)
            .WithMany()
            .HasForeignKey(e => e.By)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(e => new { e.CompanyId, e.ModuleId, e.At });
    }
}