using DomCoreERP.Core.Entities.Core;
using DomCoreERP.Core.Entities.Modules.Core;
using DomCoreERP.Core.Enums;

namespace DomCoreERP.Core.Entities.Modules.Purchasing;

public class PurchaseOrder : BaseEntity, ITenantEntity
{
    public Guid CompanyId { get; set; }
    public Guid? BranchId { get; set; }
    public Guid SupplierId { get; set; }
    public string Number { get; set; } = string.Empty;
    public PurchaseOrderStatus Status { get; set; } = PurchaseOrderStatus.Draft;
    public DateTime OrderDate { get; set; }
    public decimal Total { get; set; }
    public Guid CreatedBy { get; set; }
    public uint RowVersion { get; set; }
    
    public Supplier Supplier { get; set; } = null!;
    public Branch? Branch { get; set; }
    public User CreatedByUser { get; set; } = null!;
    public ICollection<PurchaseOrderItem> Items { get; set; } = new List<PurchaseOrderItem>();
    public ICollection<PurchaseReceipt> Receipts { get; set; } = new List<PurchaseReceipt>();
    public ICollection<SupplierInvoice> SupplierInvoices { get; set; } = new List<SupplierInvoice>();
}