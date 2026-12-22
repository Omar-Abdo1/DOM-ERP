using DomCoreERP.Core.Entities.Core;
using DomCoreERP.Core.Enums;

namespace DomCoreERP.Core.Entities.Modules.CRM;

public class Interaction : BaseEntity, ITenantEntity
{
    public Guid CompanyId { get; set; }
    public Guid? LeadId { get; set; }
    public Guid? OpportunityId { get; set; }
    public Guid? CustomerId { get; set; }
    public InteractionType Type { get; set; }
    public DateTime OccurredAt { get; set; }
    public string? Summary { get; set; }
    public Guid CreatedBy { get; set; }

    public Lead? Lead { get; set; }
    public Opportunity? Opportunity { get; set; }
    public Customer? Customer { get; set; }
    public User CreatedByUser { get; set; } = null!;
}