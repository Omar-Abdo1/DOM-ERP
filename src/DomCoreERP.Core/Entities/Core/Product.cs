using System.ComponentModel.DataAnnotations;
using System.Text.Json;

using DomCoreERP.Core.Entities.Core;
using DomCoreERP.Core.Entities.Core;
using DomCoreERP.Core.Entities.Modules.Inventory;
using DomCoreERP.Core.Entities.Modules.Purchasing;
using DomCoreERP.Core.Entities.Modules.Sales;
using DomCoreERP.Core.Enums;

namespace DomCoreERP.Core.Entities.Core;

public class Product : BaseEntity , ITenantEntity
{
    public Guid CompanyId { get; set; }
    public Company Company { get; set; } = null!;

    public string Name { get; set; } = null!;
    public string SKU { get; set; } = null!;
    public string? Description { get; set; }

    public decimal? PurchasePrice { get; set; }
    public decimal SellingPrice { get; set; }

    public decimal CurrentStock { get; set; }
    public decimal MinimumStock { get; set; }

    public bool IsActive { get; set; } = true;

    public uint RowVersion { get; set; }
    
    public JsonDocument? CustomFields { get; set; }
    
    public ProductItemType ItemType { get; set; } = ProductItemType.Stock;
    public Guid? CategoryId { get; set; }
    public Guid? UnitId { get; set; }

    // Navigation
    public ICollection<InventoryMovement> InventoryMovements { get; set; } = new List<InventoryMovement>();
    public ICollection<InvoiceItem> InvoiceItems { get; set; } = new List<InvoiceItem>();
    
    public Category? Category { get; set; }
    public Unit? Unit { get; set; }
    public ICollection<StockLevel> StockLevels { get; set; } = new List<StockLevel>();
    public ProductInventorySettings? InventorySettings { get; set; }
    public ICollection<PurchaseOrderItem> PurchaseOrderItems { get; set; } = new List<PurchaseOrderItem>();
    public ICollection<StockTransferItem> StockTransferItems { get; set; } = new List<StockTransferItem>();
}