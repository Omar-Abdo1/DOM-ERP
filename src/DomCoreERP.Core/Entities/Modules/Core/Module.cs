using DomCoreERP.Core.Entities.Core;

namespace DomCoreERP.Core.Entities.Modules.Core;

public class Module : BaseEntity
{
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public bool IsActive { get; set; } = true;
    public int DisplayOrder { get; set; }
    
    public ICollection<CompanyModule> CompanyModules { get; set; } = new List<CompanyModule>();
    public ICollection<CompanyModuleEvent> Events { get; set; } = new List<CompanyModuleEvent>();
}