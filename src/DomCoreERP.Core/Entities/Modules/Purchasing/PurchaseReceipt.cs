using DomCoreERP.Core.Entities.Core;
using DomCoreERP.Core.Entities.Modules.Inventory;

namespace DomCoreERP.Core.Entities.Modules.Purchasing;

public class PurchaseReceipt : BaseEntity, ITenantEntity
{
    public Guid CompanyId { get; set; }
    public Guid PurchaseOrderId { get; set; }
    public Guid WarehouseId { get; set; }
    public string Number { get; set; } = string.Empty;
    public DateTime ReceivedDate { get; set; }
    public Guid ReceivedBy { get; set; }
    
    public PurchaseOrder PurchaseOrder { get; set; } = null!;
    public Warehouse Warehouse { get; set; } = null!;
    public User ReceivedByUser { get; set; } = null!;
    public ICollection<PurchaseReceiptItem> Items { get; set; } = new List<PurchaseReceiptItem>();
    public ICollection<PurchaseReturn> Returns { get; set; } = new List<PurchaseReturn>();
}