using DomCoreERP.Core.Entities.Core;
using DomCoreERP.Core.Enums;

namespace DomCoreERP.Core.Entities.Modules.Finance;

public class AccountTransaction : BaseEntity, ITenantEntity
{
    public Guid CompanyId { get; set; }
    public Guid? BranchId { get; set; }
    public Guid AccountId { get; set; }
    public Guid? FinanceCategoryId { get; set; }
    public Guid? SalesPaymentId { get; set; }
    public Guid? SupplierPaymentId { get; set; }
    public AccountTransactionType Type { get; set; }
    public decimal Amount { get; set; }
    public DateTime TransactionDate { get; set; }
    public string? Description { get; set; }
    public Guid CreatedBy { get; set; }
}