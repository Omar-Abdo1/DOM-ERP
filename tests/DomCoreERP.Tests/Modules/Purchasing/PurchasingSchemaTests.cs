using System.Data;
using DomCoreERP.Repository;
using DomCoreERP.Tests.Fixture;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace DomCoreERP.Tests.Modules.Purchasing;

[Collection("TestApi")]
public class PurchasingSchemaTests
{
    private readonly TestWebApplicationFactory _factory;
    public PurchasingSchemaTests(TestWebApplicationFactory factory) => _factory = factory;

    private static async Task<long> ScalarAsync(DomCoreContext db, string sql)
    {
        var conn = db.Database.GetDbConnection();
        if (conn.State != ConnectionState.Open) await conn.OpenAsync();
        await using var cmd = conn.CreateCommand();
        cmd.CommandText = sql;
        return Convert.ToInt64(await cmd.ExecuteScalarAsync());
    }

    [Fact]
    public async Task Migration_Applied_AndPurchasingTablesExist()
    {
        using var scope = _factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<DomCoreContext>();
        var count = await ScalarAsync(db, @"
            SELECT COUNT(*) FROM information_schema.tables
            WHERE table_schema='public' AND table_name IN (
                'Suppliers','PurchaseOrders','PurchaseOrderItems','PurchaseReceipts',
                'PurchaseReceiptItems','SupplierInvoices','SupplierPayments',
                'PurchaseReturns','PurchaseReturnItems');");
        count.Should().Be(9);
    }

    [Fact]
    public async Task PurchaseReceiptItems_HasThreeColumnFkToPurchaseReceipts()
    {
        using var scope = _factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<DomCoreContext>();

        var count = await ScalarAsync(db, @"
        SELECT COUNT(*) FROM pg_constraint
        WHERE contype = 'f'
          AND conrelid = 'public.""PurchaseReceiptItems""'::regclass
          AND replace(pg_get_constraintdef(oid), '""', '')
              ILIKE '%(CompanyId, PurchaseReceiptId, PurchaseOrderId)%'
          AND replace(pg_get_constraintdef(oid), '""', '')
              ILIKE '%REFERENCES PurchaseReceipts%';");

        count.Should().Be(1);
    }

    [Fact]
    public async Task SupplierInvoices_HasThreeColumnFkToPurchaseOrders()
    {
        using var scope = _factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<DomCoreContext>();

        var count = await ScalarAsync(db, @"
        SELECT COUNT(*) FROM pg_constraint
        WHERE contype = 'f'
          AND conrelid = 'public.""SupplierInvoices""'::regclass
          AND replace(pg_get_constraintdef(oid), '""', '')
              ILIKE '%(CompanyId, PurchaseOrderId, SupplierId)%'
          AND replace(pg_get_constraintdef(oid), '""', '')
              ILIKE '%REFERENCES PurchaseOrders%';");

        count.Should().Be(1);
    }

    [Fact]
    public async Task PurchaseOrderItems_HasQuantityChecks()
    {
        using var scope = _factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<DomCoreContext>();
        var count = await ScalarAsync(db, @"
            SELECT COUNT(*) FROM pg_constraint
            WHERE contype='c'
              AND conrelid='public.""PurchaseOrderItems""'::regclass
              AND conname LIKE 'CK_PurchaseOrderItems_%';");
        count.Should().BeGreaterOrEqualTo(4);
    }

    [Fact]
    public async Task PurchaseReceiptItems_HasNoPhysicalXminColumn()
    {
        using var scope = _factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<DomCoreContext>();
        var count = await ScalarAsync(db, @"
            SELECT COUNT(*) FROM information_schema.columns
            WHERE table_schema='public' AND table_name='PurchaseReceiptItems'
              AND column_name IN ('xmin','RowVersion','Version');");
        count.Should().Be(0);
    }
}