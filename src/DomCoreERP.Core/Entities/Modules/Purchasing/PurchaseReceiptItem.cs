using DomCoreERP.Core.Entities.Core;

namespace DomCoreERP.Core.Entities.Modules.Purchasing;

public class PurchaseReceiptItem : BaseEntity, ITenantEntity
{
    public Guid CompanyId { get; set; }
    public Guid PurchaseOrderId { get; set; }
    public Guid PurchaseReceiptId { get; set; }
    public Guid PurchaseOrderItemId { get; set; }
    public decimal Quantity { get; set; }
    public uint RowVersion { get; set; }
}