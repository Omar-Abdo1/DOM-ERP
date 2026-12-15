using DomCoreERP.Core.Entities;
using DomCoreERP.Core.Entities.Modules.Core;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DomCoreERP.Repository.Configurations.Modules.Core;

public class UserCompanyRoleBranchConfiguration : IEntityTypeConfiguration<UserCompanyRoleBranch>
{
    public void Configure(EntityTypeBuilder<UserCompanyRoleBranch> b)
    {
        b.ToTable("UserCompanyRoleBranches");
        b.HasKey(x => new { x.UserCompanyRoleId, x.BranchId });

        b.HasOne<Company>()
            .WithMany()
            .HasForeignKey(x => x.CompanyId)
            .OnDelete(DeleteBehavior.Restrict);

        b.HasOne<UserCompanyRole>()
            .WithMany()
            .HasPrincipalKey(x => new { x.CompanyId, x.Id }) // <-- ADD THIS
            .HasForeignKey(x => new { x.CompanyId, x.UserCompanyRoleId })
            .OnDelete(DeleteBehavior.Restrict);

        b.HasOne<Branch>()
            .WithMany()
            .HasPrincipalKey(x => new { x.CompanyId, x.Id }) // <-- ADD THIS
            .HasForeignKey(x => new { x.CompanyId, x.BranchId })
            .OnDelete(DeleteBehavior.Restrict);

        b.HasIndex(x => new { x.CompanyId, x.BranchId });
    }
}