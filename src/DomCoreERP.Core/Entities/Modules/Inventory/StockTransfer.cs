using DomCoreERP.Core.Entities.Core;
using DomCoreERP.Core.Entities.Modules.Core;
using DomCoreERP.Core.Enums;

namespace DomCoreERP.Core.Entities.Modules.Inventory;

public class StockTransfer : BaseEntity, ITenantEntity
{
    public Guid CompanyId { get; set; }
    public Guid BranchId { get; set; }
    public Guid FromWarehouseId { get; set; }
    public Guid ToWarehouseId { get; set; }
    public string Number { get; set; } = string.Empty;
    public StockTransferStatus Status { get; set; }
    public Guid CreatedBy { get; set; }
    
    public Branch Branch { get; set; } = null!;
    public Warehouse FromWarehouse { get; set; } = null!;
    public Warehouse ToWarehouse { get; set; } = null!;
    public User CreatedByUser { get; set; } = null!;
    public ICollection<StockTransferItem> Items { get; set; } = new List<StockTransferItem>();
}