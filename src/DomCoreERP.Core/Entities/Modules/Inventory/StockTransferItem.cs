using DomCoreERP.Core.Entities.Core;

namespace DomCoreERP.Core.Entities.Modules.Inventory;

public class StockTransferItem : BaseEntity, ITenantEntity
{
    public Guid CompanyId { get; set; }
    public Guid StockTransferId { get; set; }
    public Guid ProductId { get; set; }
    public decimal Quantity { get; set; }
    
    public StockTransfer StockTransfer { get; set; } = null!;
    public Product Product { get; set; } = null!;
}