using DomCoreERP.Core.Entities.Core;

namespace DomCoreERP.Core.Entities.Modules.Inventory;

public class ProductInventorySettings : ITenantEntity
{
    public Guid CompanyId { get; set; }
    public Guid ProductId { get; set; }
    public decimal MinimumStock { get; set; }
    public decimal ReorderQuantity { get; set; }
    
    public Product Product { get; set; } = null!;
}