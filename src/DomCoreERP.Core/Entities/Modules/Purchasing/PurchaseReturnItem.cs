using DomCoreERP.Core.Entities.Core;

namespace DomCoreERP.Core.Entities.Modules.Purchasing;

public class PurchaseReturnItem : BaseEntity, ITenantEntity
{
    public Guid CompanyId { get; set; }
    public Guid PurchaseReceiptId { get; set; }
    public Guid PurchaseReturnId { get; set; }
    public Guid PurchaseReceiptItemId { get; set; }
    public decimal Quantity { get; set; }
    
    public PurchaseReturn PurchaseReturn { get; set; } = null!;
    public PurchaseReceiptItem PurchaseReceiptItem { get; set; } = null!;
}