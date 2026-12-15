using DomCoreERP.Core.Entities;
using DomCoreERP.Core.Entities.Modules.Core;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DomCoreERP.Repository.Configurations.Modules.Core;

public class DocumentSequenceConfiguration : IEntityTypeConfiguration<DocumentSequence>
{
    public void Configure(EntityTypeBuilder<DocumentSequence> b)
    {
        b.ToTable("DocumentSequences");
        b.HasKey(x => new { x.CompanyId, x.Key });

        b.Property(x => x.Key).IsRequired().HasMaxLength(100);
        b.Property(x => x.LastNumber).IsRequired();

        b.HasOne<Company>()
            .WithMany()
            .HasForeignKey(x => x.CompanyId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}