using System.Data;
using DomCoreERP.Repository;
using DomCoreERP.Tests.Fixture;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace DomCoreERP.Tests.Modules.Finance;

[Collection("TestApi")]
public class FinanceSchemaTests
{
    private readonly TestWebApplicationFactory _factory;
    public FinanceSchemaTests(TestWebApplicationFactory factory) => _factory = factory;

    private static async Task<long> ScalarAsync(DomCoreContext db, string sql)
    {
        var conn = db.Database.GetDbConnection();
        if (conn.State != ConnectionState.Open) await conn.OpenAsync();
        await using var cmd = conn.CreateCommand();
        cmd.CommandText = sql;
        return Convert.ToInt64(await cmd.ExecuteScalarAsync());
    }

    [Fact]
    public async Task Migration_Applied_AndFinanceTablesExist()
    {
        using var scope = _factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<DomCoreContext>();
        var count = await ScalarAsync(db, @"
            SELECT COUNT(*) FROM information_schema.tables
            WHERE table_schema='public' AND table_name IN
                ('Accounts','FinanceCategories','AccountTransactions');");
        count.Should().Be(3);
    }

    [Fact]
    public async Task Payments_HasAccountIdCompositeFk()
    {
        using var scope = _factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<DomCoreContext>();

        var count = await ScalarAsync(db, @"
        SELECT COUNT(*) FROM pg_constraint
        WHERE contype = 'f'
          AND conrelid = 'public.""Payments""'::regclass
          AND replace(pg_get_constraintdef(oid), '""', '')
              ILIKE '%(CompanyId, AccountId)%'
          AND replace(pg_get_constraintdef(oid), '""', '')
              ILIKE '%REFERENCES Accounts%';");

        count.Should().Be(1);
    }

    [Fact]
    public async Task AccountTransactions_HasSignAndSourceChecks()
    {
        using var scope = _factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<DomCoreContext>();
        var count = await ScalarAsync(db, @"
            SELECT COUNT(*) FROM pg_constraint
            WHERE contype='c'
              AND conrelid='public.""AccountTransactions""'::regclass
              AND conname IN ('CK_AccountTransactions_SignByType','CK_AccountTransactions_SourceByType');");
        count.Should().Be(2);
    }

    [Fact]
    public async Task AccountTransactions_HasPartialUniqueSourceIndexes()
    {
        using var scope = _factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<DomCoreContext>();
        var count = await ScalarAsync(db, @"
            SELECT COUNT(*) FROM pg_indexes
            WHERE schemaname='public' AND tablename='AccountTransactions'
              AND indexdef ILIKE '%UNIQUE%'
              AND (indexdef ILIKE '%SalesPaymentId%' OR indexdef ILIKE '%SupplierPaymentId%');");
        count.Should().BeGreaterOrEqualTo(2);
    }

    [Fact]
    public async Task Accounts_HasNoPhysicalXminColumn()
    {
        using var scope = _factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<DomCoreContext>();
        var count = await ScalarAsync(db, @"
            SELECT COUNT(*) FROM information_schema.columns
            WHERE table_schema='public' AND table_name='Accounts'
              AND column_name IN ('xmin','RowVersion','Version');");
        count.Should().Be(0);
    }
}