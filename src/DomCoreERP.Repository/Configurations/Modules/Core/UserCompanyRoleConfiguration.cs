using DomCoreERP.Core.Entities;
using DomCoreERP.Core.Entities.Modules.Core;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DomCoreERP.Repository.Configurations.Modules.Core;

public class UserCompanyRoleConfiguration : IEntityTypeConfiguration<UserCompanyRole>
{
    public void Configure(EntityTypeBuilder<UserCompanyRole> b)
    {
        b.ToTable("UserCompanyRoles");
        b.HasKey(x => x.Id);

        b.Property(x => x.ScopeType)
            .IsRequired()
            .HasConversion<string>()
            .HasMaxLength(20);
        b.Property(x => x.IsActive).IsRequired().HasDefaultValue(true);

        b.HasOne<Company>()
            .WithMany()
            .HasForeignKey(x => x.CompanyId)
            .OnDelete(DeleteBehavior.Restrict);

        b.HasOne(x => x.User)
            .WithMany()
            .HasForeignKey(x => x.UserId)
            .OnDelete(DeleteBehavior.Restrict);

        b.HasOne(x => x.CompanyRole)
            .WithMany(r => r.UserRoles)
            .HasForeignKey(x => new { x.CompanyId, x.CompanyRoleId })
            .HasPrincipalKey(r => new { r.CompanyId, r.Id })
            .OnDelete(DeleteBehavior.Restrict);

        b.HasIndex(x => new { x.CompanyId, x.Id }).IsUnique();
        b.HasIndex(x => new { x.CompanyId, x.UserId, x.CompanyRoleId }).IsUnique();
        b.HasIndex(x => new { x.CompanyId, x.UserId });
    }
}