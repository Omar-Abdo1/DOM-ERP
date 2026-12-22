using DomCoreERP.Core.Entities.Core;

namespace DomCoreERP.Core.Entities.Modules.Sales;

public class SalesReturnItem : BaseEntity, ITenantEntity
{
    public Guid CompanyId { get; set; }
    public Guid SalesReturnId { get; set; }
    public Guid InvoiceItemId { get; set; }
    public decimal Quantity { get; set; }
    public bool Restock { get; set; }
    
    public SalesReturn SalesReturn { get; set; } = null!;
    public InvoiceItem InvoiceItem { get; set; } = null!;
}