using System.Collections.Immutable;

using DomCoreERP.Core.Entities.Modules.Core;
using Microsoft.EntityFrameworkCore;

namespace DomCoreERP.Repository.DataSeeding;

public class ModuleSeeder
{
    private readonly DomCoreContext  _context;
    public ModuleSeeder(DomCoreContext context)
    {
        _context = context;
    }
    private static readonly (string Code, string Name, string Description, int Order)[] Catalog =
    {
        ("inventory",  "Inventory Management",  "Products, stock levels, warehouses, and inventory movements.", 1),
        ("sales",      "Sales Management",      "Customers, invoices, payments, and sales returns.",           2),
        ("purchasing", "Purchasing Management", "Suppliers, purchase orders, receipts, and supplier invoices.", 3),
        ("finance",    "Finance Management",    "Accounts, expenses, income, and financial transactions.",      4),
        ("crm",        "CRM",                   "Leads, opportunities, interactions, and follow-ups.",          5),
        ("hr",         "HR Management",         "Employees, departments, attendance, and leave management.",     6),
    };

    public async Task SeedAsync()
    {
        var existing = await _context.Set<Module>().
            Select(m => m.Code).ToListAsync();

        var toAdd = Catalog
            .Where(c => !existing.Contains(c.Code))
            .Select(c => new Module
            {
                Code = c.Code,
                Name = c.Name,
                Description = c.Description,
                IsActive = true,
                DisplayOrder = c.Order,
            })
            .ToList();

        if (toAdd.Count == 0) return;

        _context.Set<Module>().AddRange(toAdd);
        await _context.SaveChangesAsync();
    }
}