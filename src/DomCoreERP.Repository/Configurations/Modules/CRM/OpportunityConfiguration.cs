using DomCoreERP.Core.Entities;
using DomCoreERP.Core.Entities.Core;
using DomCoreERP.Core.Entities.Modules.CRM;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DomCoreERP.Repository.Configurations.Modules.CRM;

public class OpportunityConfiguration : IEntityTypeConfiguration<Opportunity>
{
    public void Configure(EntityTypeBuilder<Opportunity> b)
    {
        b.ToTable("Opportunities", t =>
        {
            t.HasCheckConstraint("CK_Opportunities_HasLeadOrCustomer",
                "\"LeadId\" IS NOT NULL OR \"CustomerId\" IS NOT NULL");
        });
        b.HasKey(x => x.Id);

        b.Property(x => x.Title).IsRequired().HasMaxLength(200);
        b.Property(x => x.Stage).IsRequired().HasConversion<string>().HasMaxLength(20);
        b.Property(x => x.ExpectedValue).HasPrecision(18, 2).IsRequired();

        b.HasOne(x => x.Lead).WithMany(l => l.Opportunities)
            .HasForeignKey(x => new { x.CompanyId, x.LeadId })
            .HasPrincipalKey(l => new { l.CompanyId, l.Id })
            .OnDelete(DeleteBehavior.Restrict).IsRequired(false);

        b.HasOne(x => x.Customer).WithMany()
            .HasForeignKey(x => new { x.CompanyId, x.CustomerId })
            .HasPrincipalKey(c => new { c.CompanyId, c.Id })
            .OnDelete(DeleteBehavior.Restrict).IsRequired(false);

        b.HasOne(x => x.OwnerUser).WithMany()
            .HasForeignKey(x => x.OwnerUserId).OnDelete(DeleteBehavior.Restrict).IsRequired(false);

        b.HasOne<Company>().WithMany()
            .HasForeignKey(x => x.CompanyId).OnDelete(DeleteBehavior.Restrict);

        b.HasAlternateKey(x => new { x.CompanyId, x.Id });
        b.HasIndex(x => new { x.CompanyId, x.Stage });
        b.HasIndex(x => new { x.CompanyId, x.OwnerUserId });
        b.HasIndex(x => new { x.CompanyId, x.LeadId });
        b.HasIndex(x => new { x.CompanyId, x.CustomerId });
    }
}