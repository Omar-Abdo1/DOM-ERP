using DomCoreERP.Core.Entities.Core;

namespace DomCoreERP.Core.Entities.Modules.HR;

public class Position : BaseEntity, ITenantEntity
{
    public Guid CompanyId { get; set; }
    public Guid DepartmentId { get; set; }
    public string Name { get; set; } = string.Empty;
    public bool IsActive { get; set; } = true;

    public Department Department { get; set; } = null!;
    public ICollection<Employee> Employees { get; set; } = new List<Employee>();
}