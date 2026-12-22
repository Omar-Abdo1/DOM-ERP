using DomCoreERP.Core.Entities.Core;
using DomCoreERP.Core.Entities.Core;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DomCoreERP.Repository.Configurations.Core;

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

        b.HasOne(x => x.UserCompanyRole)
            .WithMany(r => r.Branches)
            .HasForeignKey(x => new { x.CompanyId, x.UserCompanyRoleId })
            .HasPrincipalKey(r => new { r.CompanyId, r.Id })
            .OnDelete(DeleteBehavior.Restrict);

        b.HasOne(x => x.Branch)
            .WithMany()
            .HasForeignKey(x => new { x.CompanyId, x.BranchId })
            .HasPrincipalKey(x => new { x.CompanyId, x.Id })
            .OnDelete(DeleteBehavior.Restrict);

        b.HasIndex(x => new { x.CompanyId, x.BranchId });
    }
}