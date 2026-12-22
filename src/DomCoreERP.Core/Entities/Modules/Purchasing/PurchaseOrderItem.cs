using DomCoreERP.Core.Entities.Core;

namespace DomCoreERP.Core.Entities.Modules.Purchasing;

public class PurchaseOrderItem : BaseEntity, ITenantEntity
{
    public Guid CompanyId { get; set; }
    public Guid PurchaseOrderId { get; set; }
    public Guid ProductId { get; set; }
    public decimal OrderedQuantity { get; set; }
    public decimal ReceivedQuantity { get; set; }
    public decimal UnitPrice { get; set; }
    public decimal LineTotal { get; set; }
    
    public PurchaseOrder PurchaseOrder { get; set; } = null!;
    public Product Product { get; set; } = null!;
    public ICollection<PurchaseReceiptItem> ReceiptItems { get; set; } = new List<PurchaseReceiptItem>();
}