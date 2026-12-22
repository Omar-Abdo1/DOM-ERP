using DomCoreERP.Core.Entities.Core;

namespace DomCoreERP.Core.Entities.Modules.Core;

public class CompanyRole : BaseEntity , ITenantEntity
{
    public Guid CompanyId { get; set; }
    public string Name { get; set; } = string.Empty;
    public bool IsSystem { get; set; }
    public bool IsActive { get; set; } = true;
    
    public ICollection<CompanyRolePermission> Permissions { get; set; } = new List<CompanyRolePermission>();
    public ICollection<UserCompanyRole> UserRoles { get; set; } = new List<UserCompanyRole>();
}