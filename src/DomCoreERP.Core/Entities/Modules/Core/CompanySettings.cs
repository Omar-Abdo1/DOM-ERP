using DomCoreERP.Core.Entities;
using DomCoreERP.Core.Entities.Core;

namespace DomCoreERP.Core.Entities.Modules.Core;

public class CompanySettings : ITenantEntity
{
    public Guid CompanyId { get; set; }
    public string Currency { get; set; } = string.Empty;
    public string TimeZone { get; set; } = string.Empty;
    public string InvoicePrefix { get; set; } = string.Empty;
    public string POPrefix { get; set; } = string.Empty;
    public string GRNPrefix { get; set; } = string.Empty;
    public decimal RefundThreshold { get; set; }
    public int SupportSessionMaxHours { get; set; }

    public Company Company { get; set; } = null!;
}