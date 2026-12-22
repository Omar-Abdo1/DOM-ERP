namespace DomCoreERP.Core.Entities.Modules.Core;

public class CompanyModule
{
    public Guid CompanyId { get; set; }
    public Guid ModuleId { get; set; }
    public bool IsEnabled { get; set; }
    public DateTime? EnabledAt { get; set; }
    public Guid? EnabledBy { get; set; }
    public DateTime? DisabledAt { get; set; }
    public Guid? DisabledBy { get; set; }
    public string? AdminNote { get; set; }

    public Company Company { get; set; } = null!;
    public Module Module { get; set; } = null!;
    
    public User? EnabledByUser { get; set; }
    public User? DisabledByUser { get; set; }
}