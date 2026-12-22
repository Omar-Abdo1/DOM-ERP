using System.Data;
using DomCoreERP.Core.Entities;
using DomCoreERP.Core.Entities.Modules.Core;
using DomCoreERP.Core.Entities.Modules.Inventory;
using DomCoreERP.Core.Entities.Modules.Purchasing;
using DomCoreERP.Core.Enums;
using DomCoreERP.Repository;
using DomCoreERP.Tests.Fixture;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Npgsql;

namespace DomCoreERP.Tests.Modules.Purchasing;

[Collection("TestApi")]
public class PurchasingIntegrityTests
{
    private readonly TestWebApplicationFactory _factory;
    public PurchasingIntegrityTests(TestWebApplicationFactory factory) => _factory = factory;

    // ── shared seed data ────────────────────────────────────────────────
    private sealed class Seed
    {
        public Guid CompanyId, UserId, BranchId, WarehouseId, ProductId,
            SupplierAId, SupplierBId, Po1Id, Po1ItemId, Po2Id, Po2ItemId,
            Receipt1Id, Receipt1ItemId, Receipt2Id, Receipt2ItemId,
            Return1Id, Invoice1Id;
    }

    private static async Task<Seed> SeedPurchasingAsync(DomCoreContext db)
    {
        var s = new Seed { CompanyId = Guid.NewGuid(), SupplierAId = Guid.NewGuid(), SupplierBId = Guid.NewGuid() };

        var company = new Company { Id = s.CompanyId, Name = $"PCo-{Guid.NewGuid():N}", Status = CompanyStatus.Active };
        db.Companies.Add(company);

        var user = new User
        {
            Id = Guid.NewGuid(), CompanyId = s.CompanyId, FullName = "Purchasing Tester",
            UserName = $"pu-{Guid.NewGuid():N}@t.local", Email = $"pu-{Guid.NewGuid():N}@t.local",
            IsActive = true
        };
        db.Users.Add(user);
        s.UserId = user.Id;

        var branch = new Branch { CompanyId = s.CompanyId, Name = $"B-{Guid.NewGuid():N}", Code = $"B-{Guid.NewGuid():N}", IsActive = true };
        db.Branches.Add(branch);
        s.BranchId = branch.Id;

        var product = new Product
        {
            CompanyId = s.CompanyId, Name = $"Prod-{Guid.NewGuid():N}", SKU = $"SKU-{Guid.NewGuid():N}",
            SellingPrice = 10m, ItemType = ProductItemType.Stock, IsActive = true
        };
        db.Products.Add(product);
        s.ProductId = product.Id;

        var supplierA = new Supplier { Id = s.SupplierAId, CompanyId = s.CompanyId, Name = "Supplier A", IsActive = true };
        var supplierB = new Supplier { Id = s.SupplierBId, CompanyId = s.CompanyId, Name = "Supplier B", IsActive = true };
        db.Suppliers.AddRange(supplierA, supplierB);
        await db.SaveChangesAsync();

        var warehouse = new Warehouse
        {
            CompanyId = s.CompanyId, BranchId = s.BranchId, Name = "Main", Code = $"W-{Guid.NewGuid():N}", IsActive = true
        };
        db.Warehouses.Add(warehouse);
        s.WarehouseId = warehouse.Id;
        await db.SaveChangesAsync();

        // PO1 / PO2 (both Supplier A) with one item each
        var po1 = new PurchaseOrder
        {
            CompanyId = s.CompanyId, BranchId = s.BranchId, SupplierId = s.SupplierAId,
            Number = $"PO-{Guid.NewGuid():N}", Status = PurchaseOrderStatus.Ordered,
            OrderDate = DateTime.UtcNow, Total = 100m, CreatedBy = s.UserId
        };
        var po2 = new PurchaseOrder
        {
            CompanyId = s.CompanyId, BranchId = s.BranchId, SupplierId = s.SupplierAId,
            Number = $"PO-{Guid.NewGuid():N}", Status = PurchaseOrderStatus.Ordered,
            OrderDate = DateTime.UtcNow, Total = 50m, CreatedBy = s.UserId
        };
        db.PurchaseOrders.AddRange(po1, po2);
        await db.SaveChangesAsync();
        s.Po1Id = po1.Id; s.Po2Id = po2.Id;

        var po1Item = new PurchaseOrderItem
        {
            CompanyId = s.CompanyId, PurchaseOrderId = s.Po1Id, ProductId = s.ProductId,
            OrderedQuantity = 10m, ReceivedQuantity = 4m, UnitPrice = 10m, LineTotal = 100m
        };
        var po2Item = new PurchaseOrderItem
        {
            CompanyId = s.CompanyId, PurchaseOrderId = s.Po2Id, ProductId = s.ProductId,
            OrderedQuantity = 5m, ReceivedQuantity = 0m, UnitPrice = 10m, LineTotal = 50m
        };
        db.PurchaseOrderItems.AddRange(po1Item, po2Item);
        await db.SaveChangesAsync();
        s.Po1ItemId = po1Item.Id; s.Po2ItemId = po2Item.Id;

        // Receipt 1 on PO1, Receipt 2 on PO2
        var receipt1 = new PurchaseReceipt
        {
            CompanyId = s.CompanyId, PurchaseOrderId = s.Po1Id, WarehouseId = s.WarehouseId,
            Number = $"GRN-{Guid.NewGuid():N}", ReceivedDate = DateTime.UtcNow, ReceivedBy = s.UserId
        };
        var receipt2 = new PurchaseReceipt
        {
            CompanyId = s.CompanyId, PurchaseOrderId = s.Po2Id, WarehouseId = s.WarehouseId,
            Number = $"GRN-{Guid.NewGuid():N}", ReceivedDate = DateTime.UtcNow, ReceivedBy = s.UserId
        };
        db.PurchaseReceipts.AddRange(receipt1, receipt2);
        await db.SaveChangesAsync();
        s.Receipt1Id = receipt1.Id; s.Receipt2Id = receipt2.Id;

        var receipt1Item = new PurchaseReceiptItem
        {
            CompanyId = s.CompanyId, PurchaseOrderId = s.Po1Id, PurchaseReceiptId = s.Receipt1Id,
            PurchaseOrderItemId = s.Po1ItemId, Quantity = 4m
        };
        var receipt2Item = new PurchaseReceiptItem
        {
            CompanyId = s.CompanyId, PurchaseOrderId = s.Po2Id, PurchaseReceiptId = s.Receipt2Id,
            PurchaseOrderItemId = s.Po2ItemId, Quantity = 1m
        };
        db.PurchaseReceiptItems.AddRange(receipt1Item, receipt2Item);
        await db.SaveChangesAsync();
        s.Receipt1ItemId = receipt1Item.Id; s.Receipt2ItemId = receipt2Item.Id;

        // Purchase return on Receipt 1
        var purchaseReturn = new PurchaseReturn
        {
            CompanyId = s.CompanyId, PurchaseReceiptId = s.Receipt1Id,
            Number = $"PR-{Guid.NewGuid():N}", Status = PurchaseReturnStatus.Draft, CreatedBy = s.UserId
        };
        db.PurchaseReturns.Add(purchaseReturn);
        await db.SaveChangesAsync();
        s.Return1Id = purchaseReturn.Id;

        // Supplier invoice for Supplier A linked to PO1
        var invoice = new SupplierInvoice
        {
            CompanyId = s.CompanyId, SupplierId = s.SupplierAId, PurchaseOrderId = s.Po1Id,
            Number = $"SI-{Guid.NewGuid():N}", InvoiceDate = DateTime.UtcNow, Total = 100m,
            PaidAmount = 0m, Status = SupplierInvoiceStatus.Issued, CreatedBy = s.UserId
        };
        db.SupplierInvoices.Add(invoice);
        await db.SaveChangesAsync();
        s.Invoice1Id = invoice.Id;

        db.ChangeTracker.Clear();
        return s;
    }

    private static void AssertPg(Exception ex, string sqlState)
    {
        ex.Should().BeOfType<DbUpdateException>();
        ex.InnerException.Should().BeOfType<PostgresException>().Which.SqlState.Should().Be(sqlState);
    }

    // ── tests ──────────────────────────────────────────────────────────
    [Fact]
    public async Task PurchaseReceiptItem_CannotReferencePOItemFromAnotherPO()
    {
        using var scope = _factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<DomCoreContext>();
        var s = await SeedPurchasingAsync(db);

        db.PurchaseReceiptItems.Add(new PurchaseReceiptItem
        {
            CompanyId = s.CompanyId, PurchaseOrderId = s.Po1Id, PurchaseReceiptId = s.Receipt1Id,
            PurchaseOrderItemId = s.Po2ItemId, Quantity = 1m
        });

        var ex = await Assert.ThrowsAsync<DbUpdateException>(() => db.SaveChangesAsync());
        AssertPg(ex, "23503");
    }

    [Fact]
    public async Task PurchaseReturnItem_CannotReferenceReceiptItemFromAnotherReceipt()
    {
        using var scope = _factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<DomCoreContext>();
        var s = await SeedPurchasingAsync(db);

        db.PurchaseReturnItems.Add(new PurchaseReturnItem
        {
            CompanyId = s.CompanyId, PurchaseReceiptId = s.Receipt1Id, PurchaseReturnId = s.Return1Id,
            PurchaseReceiptItemId = s.Receipt2ItemId, Quantity = 1m
        });

        var ex = await Assert.ThrowsAsync<DbUpdateException>(() => db.SaveChangesAsync());
        AssertPg(ex, "23503");
    }

    [Fact]
    public async Task SupplierInvoice_CannotReferencePOFromAnotherSupplier()
    {
        using var scope = _factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<DomCoreContext>();
        var s = await SeedPurchasingAsync(db);

        db.SupplierInvoices.Add(new SupplierInvoice
        {
            CompanyId = s.CompanyId, SupplierId = s.SupplierBId, PurchaseOrderId = s.Po1Id,
            Number = $"SI-{Guid.NewGuid():N}", InvoiceDate = DateTime.UtcNow, Total = 100m,
            PaidAmount = 0m, Status = SupplierInvoiceStatus.Draft, CreatedBy = s.UserId
        });

        var ex = await Assert.ThrowsAsync<DbUpdateException>(() => db.SaveChangesAsync());
        AssertPg(ex, "23503");
    }

    [Fact]
    public async Task SupplierPayments_DuplicateIdempotencyKey_Rejected()
    {
        using var scope = _factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<DomCoreContext>();
        var s = await SeedPurchasingAsync(db);
        var key = $"idem-{Guid.NewGuid():N}";

        db.SupplierPayments.Add(new SupplierPayment
        {
            CompanyId = s.CompanyId, SupplierInvoiceId = s.Invoice1Id, Amount = 10m,
            PaymentDate = DateTime.UtcNow, IdempotencyKey = key, RequestHash = new string('a', 64),
            CreatedBy = s.UserId
        });
        await db.SaveChangesAsync();
        db.ChangeTracker.Clear();

        db.SupplierPayments.Add(new SupplierPayment
        {
            CompanyId = s.CompanyId, SupplierInvoiceId = s.Invoice1Id, Amount = 10m,
            PaymentDate = DateTime.UtcNow, IdempotencyKey = key, RequestHash = new string('b', 64),
            CreatedBy = s.UserId
        });

        var ex = await Assert.ThrowsAsync<DbUpdateException>(() => db.SaveChangesAsync());
        AssertPg(ex, "23505");
    }

    [Fact]
    public async Task PurchaseOrderItem_ReceivedQuantityExceedsOrdered_Rejected()
    {
        using var scope = _factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<DomCoreContext>();
        var s = await SeedPurchasingAsync(db);

        var item = await db.PurchaseOrderItems.IgnoreQueryFilters()
            .SingleAsync(x => x.Id == s.Po1ItemId);
        item.ReceivedQuantity = item.OrderedQuantity + 1m;
        db.ChangeTracker.Clear();
        db.PurchaseOrderItems.Update(item);

        var ex = await Assert.ThrowsAsync<DbUpdateException>(() => db.SaveChangesAsync());
        AssertPg(ex, "23514");
    }

    [Fact]
    public async Task SupplierInvoice_PaidAmountExceedsTotal_Rejected()
    {
        using var scope = _factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<DomCoreContext>();
        var s = await SeedPurchasingAsync(db);

        db.SupplierInvoices.Add(new SupplierInvoice
        {
            CompanyId = s.CompanyId, SupplierId = s.SupplierAId,
            Number = $"SI-{Guid.NewGuid():N}", InvoiceDate = DateTime.UtcNow, Total = 10m,
            PaidAmount = 20m, Status = SupplierInvoiceStatus.Draft, CreatedBy = s.UserId
        });

        var ex = await Assert.ThrowsAsync<DbUpdateException>(() => db.SaveChangesAsync());
        AssertPg(ex, "23514");
    }
}