using DomCoreERP.Core.Entities;
using DomCoreERP.Core.Entities.Core;
using DomCoreERP.Core.Entities.Modules.HR;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DomCoreERP.Repository.Configurations.Modules.HR;

public class LeaveRequestConfiguration : IEntityTypeConfiguration<LeaveRequest>
{
    public void Configure(EntityTypeBuilder<LeaveRequest> b)
    {
        b.ToTable("LeaveRequests", t =>
        {
            t.HasCheckConstraint("CK_LeaveRequests_EndDate_After_StartDate", "\"EndDate\" >= \"StartDate\"");
            t.HasCheckConstraint("CK_LeaveRequests_Days_Positive", "\"Days\" > 0");
        });
        b.HasKey(x => x.Id);

        b.Property(x => x.Status).IsRequired().HasConversion<string>().HasMaxLength(20);
        b.Property(x => x.Days).HasPrecision(5, 1).IsRequired();

        b.HasOne(x => x.Employee).WithMany(e => e.LeaveRequests)
            .HasForeignKey(x => new { x.CompanyId, x.EmployeeId })
            .HasPrincipalKey(e => new { e.CompanyId, e.Id })
            .OnDelete(DeleteBehavior.Restrict);

        b.HasOne(x => x.LeaveType).WithMany(t => t.LeaveRequests)
            .HasForeignKey(x => new { x.CompanyId, x.LeaveTypeId })
            .HasPrincipalKey(t => new { t.CompanyId, t.Id })
            .OnDelete(DeleteBehavior.Restrict);

        b.HasOne(x => x.DecidedByUser).WithMany()
            .HasForeignKey(x => x.DecidedBy).OnDelete(DeleteBehavior.Restrict).IsRequired(false);

        b.HasOne<Company>().WithMany()
            .HasForeignKey(x => x.CompanyId).OnDelete(DeleteBehavior.Restrict);

        b.HasAlternateKey(x => new { x.CompanyId, x.Id });
        b.HasIndex(x => new { x.CompanyId, x.EmployeeId, x.Status });
        b.HasIndex(x => new { x.CompanyId, x.Status });
        b.HasIndex(x => new { x.CompanyId, x.LeaveTypeId });
    }
}