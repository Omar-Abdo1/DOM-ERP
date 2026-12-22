using DomCoreERP.Core.Entities.Core;
using DomCoreERP.Core.Enums;

namespace DomCoreERP.Core.Entities.Modules.CRM;

public class Opportunity : BaseEntity, ITenantEntity
{
    public Guid CompanyId { get; set; }
    public Guid? LeadId { get; set; }
    public Guid? CustomerId { get; set; }
    public string Title { get; set; } = string.Empty;
    public OpportunityStage Stage { get; set; } = OpportunityStage.Prospecting;
    public decimal ExpectedValue { get; set; }
    public DateOnly? ExpectedCloseDate { get; set; }
    public Guid? OwnerUserId { get; set; }

    public Lead? Lead { get; set; }
    public Customer? Customer { get; set; }
    public User? OwnerUser { get; set; }
    public ICollection<Interaction> Interactions { get; set; } = new List<Interaction>();
    public ICollection<FollowUp> FollowUps { get; set; } = new List<FollowUp>();
}