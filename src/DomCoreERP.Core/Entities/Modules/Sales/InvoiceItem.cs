using DomCoreERP.Core.Entities.Core;
using DomCoreERP.Core.Enums;

namespace DomCoreERP.Core.Entities.Modules.Sales;

public class InvoiceItem : BaseEntity , ITenantEntity
{
    public Guid CompanyId { get; set; }
    
    public Guid InvoiceId { get; set; }
    public Invoice Invoice { get; set; } = null!;

    public Guid ProductId { get; set; }
    public Product Product { get; set; } = null!;

    // Snapshots — immutable after invoice is issued
    public string ProductName { get; set; } = null!;
    public string? ProductCode { get; set; }
    public decimal UnitPrice { get; set; }

    public decimal Quantity { get; set; }
    public decimal LineTotal { get; set; }
    
    public InvoiceItemDiscountType DiscountType { get; set; } = InvoiceItemDiscountType.None;
    public decimal DiscountValue { get; set; }
    public decimal DiscountAmount { get; set; }
    public decimal TaxRate { get; set; }
    public decimal TaxAmount { get; set; }
    public decimal LineSubtotal { get; set; }
    public decimal LineTaxable { get; set; }
    
}