using System.Data;
using DomCoreERP.Core.Entities;
using DomCoreERP.Core.Entities.Modules.Core;
using DomCoreERP.Core.Entities.Modules.Inventory;
using DomCoreERP.Core.Enums;
using DomCoreERP.Repository;
using DomCoreERP.Tests.Fixture;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace DomCoreERP.Tests.Modules.Inventory;

[Collection("TestApi")]
public class InventorySchemaTests
{
    private readonly TestWebApplicationFactory _factory;

    public InventorySchemaTests(TestWebApplicationFactory factory) => _factory = factory;

    private static async Task<long> ScalarAsync(DomCoreContext db, string sql)
    {
        var conn = db.Database.GetDbConnection();
        if (conn.State != ConnectionState.Open) await conn.OpenAsync();
        await using var cmd = conn.CreateCommand();
        cmd.CommandText = sql;
        return Convert.ToInt64(await cmd.ExecuteScalarAsync());
    }

    private static async Task<(Guid companyId, Guid branchId, Guid productId)> SeedAsync(DomCoreContext db)
    {
        var company = new Company { Id = Guid.NewGuid(), Name = $"Co-{Guid.NewGuid():N}", Status = CompanyStatus.Active };
        db.Companies.Add(company);
        await db.SaveChangesAsync();

        var branch = new Branch
        {
            CompanyId = company.Id, Name = $"B-{Guid.NewGuid():N}", Code = $"B-{Guid.NewGuid():N}", IsActive = true,
        };
        db.Branches.Add(branch);
        await db.SaveChangesAsync();

        var product = new Product
        {
            CompanyId = company.Id,
            Name = $"P-{Guid.NewGuid():N}",
            SKU = $"SKU-{Guid.NewGuid():N}",
            SellingPrice = 10m,
            ItemType = ProductItemType.Stock,
            IsActive = true,
        };
        db.Products.Add(product);
        await db.SaveChangesAsync();
        db.ChangeTracker.Clear();

        return (company.Id, branch.Id, product.Id);
    }

    [Fact]
    public async Task Migration_Applied_AndExpectedTablesExist()
    {
        using var scope = _factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<DomCoreContext>();

        var applied = (await db.Database.GetAppliedMigrationsAsync()).ToList();
        applied.Should().Contain(m => m.EndsWith("AddInventoryAndSalesTables"));

        var count = await ScalarAsync(db, @"
            SELECT COUNT(*) FROM information_schema.tables
            WHERE table_schema = 'public'
              AND table_name IN (
                'Warehouses','StockLevels','StockTransfers','StockTransferItems',
                'ProductInventorySettings','SalesReturns','SalesReturnItems');");

        count.Should().Be(7);
    }
    
    [Fact]
    public async Task StockLevel_CompositePK_PreventsDuplicateRow()
    {
        using var scope = _factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<DomCoreContext>();
        var (companyId, branchId, productId) = await SeedAsync(db);

        var warehouse = new Warehouse { CompanyId = companyId, BranchId = branchId, Name = "W", Code = $"W-{Guid.NewGuid():N}", IsActive = true };
        db.Warehouses.Add(warehouse);
        await db.SaveChangesAsync();

        db.StockLevels.Add(new StockLevel { CompanyId = companyId, WarehouseId = warehouse.Id, ProductId = productId, Quantity = 5m });
        await db.SaveChangesAsync();
        db.ChangeTracker.Clear();

        db.StockLevels.Add(new StockLevel { CompanyId = companyId, WarehouseId = warehouse.Id, ProductId = productId, Quantity = 10m });
        await Assert.ThrowsAsync<DbUpdateException>(() => db.SaveChangesAsync());
    }

    [Fact]
    public async Task StockLevel_CrossCompanyProduct_RejectedByCompositeFK()
    {
        using var scope = _factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<DomCoreContext>();
        var (companyA, branchA, _) = await SeedAsync(db);
        var (companyB, _, productB) = await SeedAsync(db);

        var warehouseA = new Warehouse { CompanyId = companyA, BranchId = branchA, Name = "W", Code = $"W-{Guid.NewGuid():N}", IsActive = true };
        db.Warehouses.Add(warehouseA);
        await db.SaveChangesAsync();
        db.ChangeTracker.Clear();

        db.StockLevels.Add(new StockLevel { CompanyId = companyA, WarehouseId = warehouseA.Id, ProductId = productB, Quantity = 1m });
        await Assert.ThrowsAsync<DbUpdateException>(() => db.SaveChangesAsync());
    }

    [Fact]
    public async Task ProductInventorySettings_CrossCompanyProduct_Rejected()
    {
        using var scope = _factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<DomCoreContext>();
        var (companyA, _, _) = await SeedAsync(db);
        var (_, _, productB) = await SeedAsync(db);

        db.ProductInventorySettings.Add(new ProductInventorySettings
        {
            CompanyId = companyA, ProductId = productB, MinimumStock = 1m, ReorderQuantity = 5m,
        });

        await Assert.ThrowsAsync<DbUpdateException>(() => db.SaveChangesAsync());
    }

    [Fact]
    public async Task StockTransfer_DuplicateNumberPerCompany_Throws()
    {
        using var scope = _factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<DomCoreContext>();
        var (companyId, branchId, _) = await SeedAsync(db);

        var w1 = new Warehouse { CompanyId = companyId, BranchId = branchId, Name = "W1", Code = $"W-{Guid.NewGuid():N}", IsActive = true };
        db.Warehouses.Add(w1);
        await db.SaveChangesAsync();

        var user = await db.Users.IgnoreQueryFilters().FirstAsync(u => u.CompanyId != null);
        var num = $"ST-{Guid.NewGuid():N}";

        db.StockTransfers.Add(new StockTransfer
        {
            CompanyId = companyId, BranchId = branchId, FromWarehouseId = w1.Id, ToWarehouseId = w1.Id,
            Number = num, Status = StockTransferStatus.Completed, CreatedBy = user.Id,
        });
        await db.SaveChangesAsync();
        db.ChangeTracker.Clear();

        db.StockTransfers.Add(new StockTransfer
        {
            CompanyId = companyId, BranchId = branchId, FromWarehouseId = w1.Id, ToWarehouseId = w1.Id,
            Number = num, Status = StockTransferStatus.Completed, CreatedBy = user.Id,
        });

        await Assert.ThrowsAsync<DbUpdateException>(() => db.SaveChangesAsync());
    }

    [Fact]
    public async Task Products_CategoryAndUnit_CompositeFK_RejectsCrossCompany()
    {
        using var scope = _factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<DomCoreContext>();
        var (companyA, _, _) = await SeedAsync(db);
        var (companyB, _, _) = await SeedAsync(db);

        var catB = new Category { CompanyId = companyB, Name = $"C-{Guid.NewGuid():N}", IsActive = true };
        db.Categories.Add(catB);
        await db.SaveChangesAsync();
        db.ChangeTracker.Clear();

        var prod = new Product
        {
            CompanyId = companyA, Name = "P", SKU = $"S-{Guid.NewGuid():N}",
            SellingPrice = 10m, ItemType = ProductItemType.Stock,
            CategoryId = catB.Id, IsActive = true,
        };
        db.Products.Add(prod);

        await Assert.ThrowsAsync<DbUpdateException>(() => db.SaveChangesAsync());
    }
    [Fact]
    public async Task StockLevels_HasNoPhysicalXminColumn()
    {
        using var scope = _factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<DomCoreContext>();
        var count = await ScalarAsync(db, @"
        SELECT COUNT(*) FROM information_schema.columns
        WHERE table_schema = 'public'
          AND table_name = 'StockLevels'
          AND column_name IN ('xmin','RowVersion','Version');");
        count.Should().Be(0);
    }
}