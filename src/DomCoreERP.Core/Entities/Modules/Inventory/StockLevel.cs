using DomCoreERP.Core.Entities.Core;

namespace DomCoreERP.Core.Entities.Modules.Inventory;

public class StockLevel : ITenantEntity
{
    public Guid CompanyId { get; set; }
    public Guid WarehouseId { get; set; }
    public Guid ProductId { get; set; }
    public decimal Quantity { get; set; }
    public uint RowVersion { get; set; }
    
    public Warehouse Warehouse { get; set; } = null!;
    public Product Product { get; set; } = null!;
}