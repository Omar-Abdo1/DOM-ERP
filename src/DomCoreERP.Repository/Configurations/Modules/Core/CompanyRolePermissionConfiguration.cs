using DomCoreERP.Core.Entities;
using DomCoreERP.Core.Entities.Modules.Core;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DomCoreERP.Repository.Configurations.Modules.Core;

public class CompanyRolePermissionConfiguration : IEntityTypeConfiguration<CompanyRolePermission>
{
    public void Configure(EntityTypeBuilder<CompanyRolePermission> b)
    {
        b.ToTable("CompanyRolePermissions");
        b.HasKey(x => new { x.CompanyRoleId, x.PermissionCode });

        b.Property(x => x.PermissionCode).IsRequired().HasMaxLength(100);

        b.HasOne<Company>()
            .WithMany()
            .HasForeignKey(x => x.CompanyId)
            .OnDelete(DeleteBehavior.Restrict);

        b.HasOne(x => x.CompanyRole)
            .WithMany(r => r.Permissions)
            .HasForeignKey(x => new { x.CompanyId, x.CompanyRoleId })
            .HasPrincipalKey(r => new { r.CompanyId, r.Id })
            .OnDelete(DeleteBehavior.Restrict);

        b.HasIndex(x => new { x.CompanyId, x.CompanyRoleId });
    }
}