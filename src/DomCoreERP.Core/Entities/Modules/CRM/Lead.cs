using DomCoreERP.Core.Entities.Core;
using DomCoreERP.Core.Enums;

namespace DomCoreERP.Core.Entities.Modules.CRM;

public class Lead : BaseEntity, ITenantEntity
{
    public Guid CompanyId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Company { get; set; }          // lead's company name (not the tenant)
    public string? Phone { get; set; }
    public string? Email { get; set; }
    public string? Source { get; set; }
    public LeadStatus Status { get; set; } = LeadStatus.New;
    public Guid? OwnerUserId { get; set; }
    public Guid? ConvertedCustomerId { get; set; }

    public User? OwnerUser { get; set; }
    public Customer? ConvertedCustomer { get; set; }
    public ICollection<Opportunity> Opportunities { get; set; } = new List<Opportunity>();
    public ICollection<Interaction> Interactions { get; set; } = new List<Interaction>();
    public ICollection<FollowUp> FollowUps { get; set; } = new List<FollowUp>();
}