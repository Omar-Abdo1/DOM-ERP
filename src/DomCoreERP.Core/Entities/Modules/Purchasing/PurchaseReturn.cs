using DomCoreERP.Core.Entities.Core;
using DomCoreERP.Core.Enums;

namespace DomCoreERP.Core.Entities.Modules.Purchasing;

public class PurchaseReturn : BaseEntity, ITenantEntity
{
    public Guid CompanyId { get; set; }
    public Guid PurchaseReceiptId { get; set; }
    public string Number { get; set; } = string.Empty;
    public PurchaseReturnStatus Status { get; set; } = PurchaseReturnStatus.Draft;
    public string? Reason { get; set; }
    public Guid CreatedBy { get; set; }
    
    public PurchaseReceipt PurchaseReceipt { get; set; } = null!;
    public User CreatedByUser { get; set; } = null!;
    public ICollection<PurchaseReturnItem> Items { get; set; } = new List<PurchaseReturnItem>();
}