using DomCoreERP.Core.Entities.Core;
using DomCoreERP.Core.Entities.Modules.HR;
using DomCoreERP.Core.Entities.Modules.Inventory;

namespace DomCoreERP.Core.Entities.Modules.Core;

public class Branch : BaseEntity ,ITenantEntity
{
    public Guid CompanyId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Code { get; set; } = string.Empty;
    public bool IsActive { get; set; } = true;
    
    public ICollection<Warehouse> Warehouses { get; set; } = new List<Warehouse>();
    public ICollection<Employee> Employees { get; set; } = new List<Employee>();
}