using DomCoreERP.Core.Entities.Core;
using DomCoreERP.Core.Enums;

namespace DomCoreERP.Core.Entities.Modules.Purchasing;

public class SupplierInvoice : BaseEntity, ITenantEntity
{
    public Guid CompanyId { get; set; }
    public Guid SupplierId { get; set; }
    public Guid? PurchaseOrderId { get; set; }
    public string Number { get; set; } = string.Empty;
    public DateTime InvoiceDate { get; set; }
    public decimal Total { get; set; }
    public decimal PaidAmount { get; set; }
    public SupplierInvoiceStatus Status { get; set; } = SupplierInvoiceStatus.Draft;
    public Guid CreatedBy { get; set; }
    public uint RowVersion { get; set; }
    
    public Supplier Supplier { get; set; } = null!;
    public PurchaseOrder? PurchaseOrder { get; set; }
    public User CreatedByUser { get; set; } = null!;
    public ICollection<SupplierPayment> Payments { get; set; } = new List<SupplierPayment>();
}