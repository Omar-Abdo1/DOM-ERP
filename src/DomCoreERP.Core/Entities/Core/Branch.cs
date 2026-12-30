// using DomCoreERP.Core.Entities.Core;
// using DomCoreERP.ModulesEntities.HR;
// using DomCoreERP.ModulesEntities.Inventory;

// namespace DomCoreERP.Core.Entities.Core;

// public class Branch : BaseEntity ,ITenantEntity
// {
//     public Guid CompanyId { get; set; }
//     public string Name { get; set; } = string.Empty;
//     public string Code { get; set; } = string.Empty;
//     public bool IsActive { get; set; } = true;
    
//     public ICollection<Warehouse> Warehouses { get; set; } = new List<Warehouse>();
//     public ICollection<Employee> Employees { get; set; } = new List<Employee>();
// }