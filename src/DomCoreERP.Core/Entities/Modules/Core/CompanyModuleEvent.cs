using DomCoreERP.Core.Entities.Core;

namespace DomCoreERP.Core.Entities.Modules.Core;

public class CompanyModuleEvent : BaseEntity
{
    public Guid CompanyId { get; set; }
    public Guid ModuleId { get; set; }
    public string Action { get; set; } = string.Empty; // "Enabled" | "Disabled"
    public DateTime At { get; set; }
    public Guid By { get; set; }
    public string? Note { get; set; }

    public Company Company { get; set; } = null!;
    public Module Module { get; set; } = null!;
    
    public User ByUser { get; set; } = null!;
}