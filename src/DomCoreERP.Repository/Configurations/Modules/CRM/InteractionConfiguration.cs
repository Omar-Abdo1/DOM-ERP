using DomCoreERP.Core.Entities;
using DomCoreERP.Core.Entities.Core;
using DomCoreERP.Core.Entities.Modules.CRM;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DomCoreERP.Repository.Configurations.Modules.CRM;

public class InteractionConfiguration : IEntityTypeConfiguration<Interaction>
{
    public void Configure(EntityTypeBuilder<Interaction> b)
    {
        b.ToTable("Interactions", t =>
        {
            t.HasCheckConstraint("CK_Interactions_HasTarget",
                "\"LeadId\" IS NOT NULL OR \"OpportunityId\" IS NOT NULL OR \"CustomerId\" IS NOT NULL");
        });
        b.HasKey(x => x.Id);

        b.Property(x => x.Type).IsRequired().HasConversion<string>().HasMaxLength(20);
        b.Property(x => x.OccurredAt).IsRequired();
        b.Property(x => x.Summary).HasMaxLength(2000);

        b.HasOne(x => x.Lead).WithMany(l => l.Interactions)
            .HasForeignKey(x => new { x.CompanyId, x.LeadId })
            .HasPrincipalKey(l => new { l.CompanyId, l.Id })
            .OnDelete(DeleteBehavior.Restrict).IsRequired(false);

        b.HasOne(x => x.Opportunity).WithMany(o => o.Interactions)
            .HasForeignKey(x => new { x.CompanyId, x.OpportunityId })
            .HasPrincipalKey(o => new { o.CompanyId, o.Id })
            .OnDelete(DeleteBehavior.Restrict).IsRequired(false);

        b.HasOne(x => x.Customer).WithMany()
            .HasForeignKey(x => new { x.CompanyId, x.CustomerId })
            .HasPrincipalKey(c => new { c.CompanyId, c.Id })
            .OnDelete(DeleteBehavior.Restrict).IsRequired(false);

        b.HasOne(x => x.CreatedByUser).WithMany()
            .HasForeignKey(x => x.CreatedBy).OnDelete(DeleteBehavior.Restrict);

        b.HasOne<Company>().WithMany()
            .HasForeignKey(x => x.CompanyId).OnDelete(DeleteBehavior.Restrict);

        b.HasAlternateKey(x => new { x.CompanyId, x.Id });
        b.HasIndex(x => new { x.CompanyId, x.LeadId });
        b.HasIndex(x => new { x.CompanyId, x.OpportunityId });
        b.HasIndex(x => new { x.CompanyId, x.CustomerId });
        b.HasIndex(x => new { x.CompanyId, x.OccurredAt });
    }
}