using DomCoreERP.Core.Entities.Core;
using DomCoreERP.Core.Entities.Modules.Core;

namespace DomCoreERP.Core.Entities.Modules.Inventory;

public class Warehouse : BaseEntity, ITenantEntity
{
    public Guid CompanyId { get; set; }
    public Guid BranchId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Code { get; set; } = string.Empty;
    public bool IsDefault { get; set; }
    public bool IsActive { get; set; } = true;
    
    public Branch Branch { get; set; } = null!;
    public ICollection<StockLevel> StockLevels { get; set; } = new List<StockLevel>();
}