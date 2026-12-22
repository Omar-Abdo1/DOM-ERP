using DomCoreERP.Core.Entities;
using DomCoreERP.Core.Entities.Core;
using DomCoreERP.Core.Entities.Modules.HR;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DomCoreERP.Repository.Configurations.Modules.HR;

public class LeaveBalanceConfiguration : IEntityTypeConfiguration<LeaveBalance>
{
    public void Configure(EntityTypeBuilder<LeaveBalance> b)
    {
        b.ToTable("LeaveBalances", t =>
        {
            t.HasCheckConstraint("CK_LeaveBalances_Entitled_NonNegative", "\"Entitled\" >= 0");
            t.HasCheckConstraint("CK_LeaveBalances_Used_NonNegative", "\"Used\" >= 0");
        });
        b.HasKey(x => x.Id);

        b.Property(x => x.Entitled).HasPrecision(5, 1).IsRequired();
        b.Property(x => x.Used).HasPrecision(5, 1).IsRequired();
        b.Property(x => x.RowVersion).IsRowVersion();

        b.HasOne(x => x.Employee).WithMany(e => e.LeaveBalances)
            .HasForeignKey(x => new { x.CompanyId, x.EmployeeId })
            .HasPrincipalKey(e => new { e.CompanyId, e.Id })
            .OnDelete(DeleteBehavior.Restrict);

        b.HasOne(x => x.LeaveType).WithMany(t => t.LeaveBalances)
            .HasForeignKey(x => new { x.CompanyId, x.LeaveTypeId })
            .HasPrincipalKey(t => new { t.CompanyId, t.Id })
            .OnDelete(DeleteBehavior.Restrict);

        b.HasOne<Company>().WithMany()
            .HasForeignKey(x => x.CompanyId).OnDelete(DeleteBehavior.Restrict);

        b.HasAlternateKey(x => new { x.CompanyId, x.Id });
        b.HasIndex(x => new { x.CompanyId, x.EmployeeId, x.LeaveTypeId, x.Year }).IsUnique();
    }
}