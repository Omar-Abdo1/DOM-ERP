using DomCoreERP.Core.Entities;
using DomCoreERP.Core.Entities.Core;
using DomCoreERP.Core.Entities.Modules.CRM;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DomCoreERP.Repository.Configurations.Modules.CRM;

public class FollowUpConfiguration : IEntityTypeConfiguration<FollowUp>
{
    public void Configure(EntityTypeBuilder<FollowUp> b)
    {
        b.ToTable("FollowUps");
        b.HasKey(x => x.Id);

        b.Property(x => x.Status).IsRequired().HasConversion<string>().HasMaxLength(20);
        b.Property(x => x.Notes).HasMaxLength(2000);

        b.HasOne(x => x.Lead).WithMany(l => l.FollowUps)
            .HasForeignKey(x => new { x.CompanyId, x.LeadId })
            .HasPrincipalKey(l => new { l.CompanyId, l.Id })
            .OnDelete(DeleteBehavior.Restrict).IsRequired(false);

        b.HasOne(x => x.Opportunity).WithMany(o => o.FollowUps)
            .HasForeignKey(x => new { x.CompanyId, x.OpportunityId })
            .HasPrincipalKey(o => new { o.CompanyId, o.Id })
            .OnDelete(DeleteBehavior.Restrict).IsRequired(false);

        b.HasOne(x => x.AssigneeUser).WithMany()
            .HasForeignKey(x => x.AssigneeUserId).OnDelete(DeleteBehavior.Restrict).IsRequired(false);

        b.HasOne<Company>().WithMany()
            .HasForeignKey(x => x.CompanyId).OnDelete(DeleteBehavior.Restrict);

        b.HasAlternateKey(x => new { x.CompanyId, x.Id });
        b.HasIndex(x => new { x.CompanyId, x.Status, x.DueDate });
        b.HasIndex(x => new { x.CompanyId, x.AssigneeUserId });
        b.HasIndex(x => new { x.CompanyId, x.LeadId });
        b.HasIndex(x => new { x.CompanyId, x.OpportunityId });
    }
}