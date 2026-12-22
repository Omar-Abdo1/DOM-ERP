using DomCoreERP.Core.Entities.Core;
using DomCoreERP.Core.Enums;

namespace DomCoreERP.Core.Entities.Modules.Finance;

public class FinanceCategory : BaseEntity, ITenantEntity
{
    public Guid CompanyId { get; set; }
    public string Name { get; set; } = string.Empty;
    public FinanceCategoryDirection Direction { get; set; }
    public bool IsActive { get; set; } = true;
    
    public ICollection<AccountTransaction> Transactions { get; set; } = new List<AccountTransaction>();
}