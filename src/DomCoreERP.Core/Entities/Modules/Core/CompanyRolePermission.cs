using DomCoreERP.Core.Entities.Core;

namespace DomCoreERP.Core.Entities.Modules.Core;

public class CompanyRolePermission : ITenantEntity
{
    public Guid CompanyId { get; set; }
    public Guid CompanyRoleId { get; set; }
    public string PermissionCode { get; set; } = string.Empty;
    
    public CompanyRole CompanyRole { get; set; } = null!;
}