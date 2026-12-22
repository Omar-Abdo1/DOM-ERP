using DomCoreERP.Core.Entities.Core;

namespace DomCoreERP.Core.Entities.Modules.Purchasing;

public class SupplierPayment : BaseEntity, ITenantEntity
{
    public Guid CompanyId { get; set; }
    public Guid SupplierInvoiceId { get; set; }
    public Guid? AccountId { get; set; }
    public decimal Amount { get; set; }
    public DateTime PaymentDate { get; set; }
    public string? IdempotencyKey { get; set; }
    public string? RequestHash { get; set; }
    public Guid CreatedBy { get; set; }
    public uint RowVersion { get; set; }
}