using DomCoreERP.Core.Entities;
using DomCoreERP.Core.Entities.Modules.Core;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DomCoreERP.Repository.Configurations.Modules.Core;

public class CustomFieldDefinitionConfiguration : IEntityTypeConfiguration<CustomFieldDefinition>
{
    public void Configure(EntityTypeBuilder<CustomFieldDefinition> b)
    {
        b.ToTable("CustomFieldDefinitions");
        b.HasKey(x => x.Id);
        
        b.Property(x => x.EntityType).IsRequired().HasConversion<string>().HasMaxLength(30);
        b.Property(x => x.DataType).IsRequired().HasConversion<string>().HasMaxLength(30);

        b.Property(x => x.Code).IsRequired().HasMaxLength(100);
        b.Property(x => x.Label).IsRequired().HasMaxLength(200);
        b.Property(x => x.IsRequired).IsRequired();
        b.Property(x => x.DefaultValue).HasMaxLength(1000);
        b.Property(x => x.OptionsJson).HasColumnType("jsonb");
        b.Property(x => x.ValidationJson).HasColumnType("jsonb");
        b.Property(x => x.DisplayOrder).IsRequired();
        b.Property(x => x.IsActive).IsRequired().HasDefaultValue(true);

        b.HasOne<Company>()
            .WithMany()
            .HasForeignKey(x => x.CompanyId)
            .OnDelete(DeleteBehavior.Restrict);

        b.HasIndex(x => new { x.CompanyId, x.EntityType, x.Code }).IsUnique();
        b.HasIndex(x => new { x.CompanyId, x.EntityType, x.IsActive });
    }
}