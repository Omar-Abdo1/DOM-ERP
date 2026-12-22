using DomCoreERP.Core.Entities;
using DomCoreERP.Core.Entities.Core;
using DomCoreERP.Core.Entities.Modules.HR;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DomCoreERP.Repository.Configurations.Modules.HR;

public class AttendanceRecordConfiguration : IEntityTypeConfiguration<AttendanceRecord>
{
    public void Configure(EntityTypeBuilder<AttendanceRecord> b)
    {
        b.ToTable("AttendanceRecords", t =>
        {
            t.HasCheckConstraint("CK_AttendanceRecords_CheckOut_After_CheckIn",
                "\"CheckOut\" IS NULL OR \"CheckIn\" IS NULL OR \"CheckOut\" >= \"CheckIn\"");
        });
        b.HasKey(x => x.Id);

        b.Property(x => x.Status).IsRequired().HasConversion<string>().HasMaxLength(20);

        b.HasOne(x => x.Employee).WithMany(e => e.AttendanceRecords)
            .HasForeignKey(x => new { x.CompanyId, x.EmployeeId })
            .HasPrincipalKey(e => new { e.CompanyId, e.Id })
            .OnDelete(DeleteBehavior.Restrict);

        b.HasOne<Company>().WithMany()
            .HasForeignKey(x => x.CompanyId).OnDelete(DeleteBehavior.Restrict);

        b.HasAlternateKey(x => new { x.CompanyId, x.Id });
        b.HasIndex(x => new { x.CompanyId, x.EmployeeId, x.Date }).IsUnique();
        b.HasIndex(x => new { x.CompanyId, x.Date });
    }
}