using DomCoreERP.Core.Entities;
using DomCoreERP.Core.Entities.Core;
using DomCoreERP.Core.Entities.Modules.HR;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DomCoreERP.Repository.Configurations.Modules.HR;

public class EmployeeConfiguration : IEntityTypeConfiguration<Employee>
{
    public void Configure(EntityTypeBuilder<Employee> b)
    {
        b.ToTable("Employees");
        b.HasKey(x => x.Id);

        b.Property(x => x.Code).IsRequired().HasMaxLength(50);
        b.Property(x => x.FullName).IsRequired().HasMaxLength(200);
        b.Property(x => x.Email).HasMaxLength(200);
        b.Property(x => x.Status).IsRequired().HasConversion<string>().HasMaxLength(20);
        b.Property(x => x.CustomFields).HasColumnType("jsonb");

        b.HasOne(x => x.Branch).WithMany(br => br.Employees)
            .HasForeignKey(x => new { x.CompanyId, x.BranchId })
            .HasPrincipalKey(br => new { br.CompanyId, br.Id })
            .OnDelete(DeleteBehavior.Restrict);

        b.HasOne(x => x.Department).WithMany(d => d.Employees)
            .HasForeignKey(x => new { x.CompanyId, x.DepartmentId })
            .HasPrincipalKey(d => new { d.CompanyId, d.Id })
            .OnDelete(DeleteBehavior.Restrict).IsRequired(false);

        b.HasOne(x => x.Position).WithMany(p => p.Employees)
            .HasForeignKey(x => new { x.CompanyId, x.PositionId })
            .HasPrincipalKey(p => new { p.CompanyId, p.Id })
            .OnDelete(DeleteBehavior.Restrict).IsRequired(false);

        b.HasOne(x => x.User).WithMany()
            .HasForeignKey(x => x.UserId).OnDelete(DeleteBehavior.Restrict).IsRequired(false);

        b.HasOne<Company>().WithMany()
            .HasForeignKey(x => x.CompanyId).OnDelete(DeleteBehavior.Restrict);

        b.HasAlternateKey(x => new { x.CompanyId, x.Id });
        b.HasIndex(x => new { x.CompanyId, x.Code }).IsUnique();
        b.HasIndex(x => new { x.CompanyId, x.BranchId });
        b.HasIndex(x => new { x.CompanyId, x.DepartmentId });
        b.HasIndex(x => new { x.CompanyId, x.PositionId });
        b.HasIndex(x => new { x.CompanyId, x.UserId });
    }
}