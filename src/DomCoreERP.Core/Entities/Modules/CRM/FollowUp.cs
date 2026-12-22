using DomCoreERP.Core.Entities.Core;
using DomCoreERP.Core.Enums;

namespace DomCoreERP.Core.Entities.Modules.CRM;

public class FollowUp : BaseEntity, ITenantEntity
{
    public Guid CompanyId { get; set; }
    public Guid? LeadId { get; set; }
    public Guid? OpportunityId { get; set; }
    public DateOnly DueDate { get; set; }
    public FollowUpStatus Status { get; set; } = FollowUpStatus.Open;
    public Guid? AssigneeUserId { get; set; }
    public string? Notes { get; set; }

    public Lead? Lead { get; set; }
    public Opportunity? Opportunity { get; set; }
    public User? AssigneeUser { get; set; }
}