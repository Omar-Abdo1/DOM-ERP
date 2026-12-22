using DomCoreERP.Core.Entities.Core;

namespace DomCoreERP.Core.Entities.Modules.Core;

public class UserCompanyRoleBranch : ITenantEntity
{
    public Guid CompanyId { get; set; }
    public Guid UserCompanyRoleId { get; set; }
    public Guid BranchId { get; set; }
    
    public UserCompanyRole UserCompanyRole { get; set; } = null!;
    public Branch Branch { get; set; } = null!;
}