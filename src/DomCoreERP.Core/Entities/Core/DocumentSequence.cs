using DomCoreERP.Core.Entities.Core;

namespace DomCoreERP.Core.Entities.Core;

public class DocumentSequence : ITenantEntity
{
    public Guid CompanyId { get; set; }
    public string Key { get; set; } = string.Empty;
    public int LastNumber { get; set; }
}