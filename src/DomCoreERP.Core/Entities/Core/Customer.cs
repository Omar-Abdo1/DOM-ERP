// using System.Text.Json;

// using DomCoreERP.Core.Entities.Core;
// using DomCoreERP.ModulesEntities.Sales;

// namespace DomCoreERP.Core.Entities.Core;

// public class Customer : BaseEntity , ITenantEntity
// {
//     public Guid CompanyId { get; set; }
//     public Company Company { get; set; } = null!;

//     public string Name { get; set; } = null!;
//     public string Phone { get; set; } = null!;
//     public string? Email { get; set; }
//     public string? Address { get; set; }
//     public string? Notes { get; set; }
//     public bool IsActive { get; set; } = true;
    
//     public JsonDocument? CustomFields { get; set; }
    
//     public string? Code { get; set; }

//     // Navigation
//     public ICollection<Invoice> Invoices { get; set; } = new List<Invoice>();
// }