using DomCoreERP.Core.Entities.Core;
using DomCoreERP.Core.Enums;

namespace DomCoreERP.Core.Entities.Modules.Finance;

public class Account : BaseEntity, ITenantEntity
{
    public Guid CompanyId { get; set; }
    public string Name { get; set; } = string.Empty;
    public AccountType Type { get; set; }
    public decimal OpeningBalance { get; set; }
    public bool IsActive { get; set; } = true;
    public uint RowVersion { get; set; }
    
    public ICollection<AccountTransaction> Transactions { get; set; } = new List<AccountTransaction>();
}