using DomCoreERP.Core.Entities.Core;

namespace DomCoreERP.Core.Entities.Modules.Purchasing;

public class PurchaseReceipt : BaseEntity, ITenantEntity
{
    public Guid CompanyId { get; set; }
    public Guid PurchaseOrderId { get; set; }
    public Guid WarehouseId { get; set; }
    public string Number { get; set; } = string.Empty;
    public DateTime ReceivedDate { get; set; }
    public Guid ReceivedBy { get; set; }
}