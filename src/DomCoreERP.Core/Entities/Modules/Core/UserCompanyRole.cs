using DomCoreERP.Core.Entities.Core;
using DomCoreERP.Core.Enums;

namespace DomCoreERP.Core.Entities.Modules.Core;

public class UserCompanyRole : BaseEntity , ITenantEntity
{
    public Guid CompanyId { get; set; }
    public Guid UserId { get; set; }
    public Guid CompanyRoleId { get; set; }
    public CompanyRoleScope ScopeType { get; set; }
    public bool IsActive { get; set; } = true;
}