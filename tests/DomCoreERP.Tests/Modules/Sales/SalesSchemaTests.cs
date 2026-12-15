using System.Data;
using DomCoreERP.Core.Entities;
using DomCoreERP.Core.Entities.Modules.Core;
using DomCoreERP.Core.Entities.Modules.Sales;
using DomCoreERP.Core.Enums;
using DomCoreERP.Repository;
using DomCoreERP.Tests.Fixture;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace DomCoreERP.Tests.Modules.Sales;

[Collection("TestApi")]
public class SalesSchemaTests
{
    private readonly TestWebApplicationFactory _factory;

    public SalesSchemaTests(TestWebApplicationFactory factory) => _factory = factory;

    private static async Task<long> ScalarAsync(DomCoreContext db, string sql)
    {
        var conn = db.Database.GetDbConnection();
        if (conn.State != ConnectionState.Open) await conn.OpenAsync();
        await using var cmd = conn.CreateCommand();
        cmd.CommandText = sql;
        return Convert.ToInt64(await cmd.ExecuteScalarAsync());
    }

    [Fact]
    public async Task InvoiceItem_HasCompanyIdNotNull_AfterMigration()
    {
        using var scope = _factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<DomCoreContext>();

        var count = await ScalarAsync(db, @"
            SELECT COUNT(*) FROM information_schema.columns
            WHERE table_schema = 'public'
              AND table_name = 'InvoiceItems'
              AND column_name = 'CompanyId'
              AND is_nullable = 'NO';");

        count.Should().Be(1);
    }

    [Fact]
    public async Task Payments_PartialUniqueOnIdempotencyKey_AllowsMultipleNulls()
    {
        using var scope = _factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<DomCoreContext>();

        var count = await ScalarAsync(db, @"
            SELECT COUNT(*) FROM pg_indexes
            WHERE schemaname = 'public'
              AND tablename = 'Payments'
              AND indexdef ILIKE '%IdempotencyKey%'
              AND indexdef ILIKE '%UNIQUE%'
              AND indexdef ILIKE '%IS NOT NULL%';");

        count.Should().BeGreaterOrEqualTo(1);
    }

    [Fact]
    public async Task Customers_Code_UniqueWithinCompany_WhereNotNull()
    {
        using var scope = _factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<DomCoreContext>();

        var count = await ScalarAsync(db, @"
            SELECT COUNT(*) FROM pg_indexes
            WHERE schemaname = 'public'
              AND tablename = 'Customers'
              AND indexdef ILIKE '%Code%'
              AND indexdef ILIKE '%UNIQUE%';");

        count.Should().BeGreaterOrEqualTo(1);
    }

    [Fact]
    public async Task SalesReturn_CrossCompanyInvoice_RejectedByCompositeFK()
    {
        using var scope = _factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<DomCoreContext>();

        // Create two companies, one invoice in B, one sales return in A referencing B's invoice
        var companyA = new Company { Id = Guid.NewGuid(), Name = $"A-{Guid.NewGuid():N}", Status = CompanyStatus.Active };
        var companyB = new Company { Id = Guid.NewGuid(), Name = $"B-{Guid.NewGuid():N}", Status = CompanyStatus.Active };
        db.Companies.AddRange(companyA, companyB);
        await db.SaveChangesAsync();

        var branchA = new Branch
        {
            CompanyId = companyA.Id, Name = "A-branch", Code = $"A-{Guid.NewGuid():N}", IsActive = true,
        };
        db.Branches.Add(branchA);
        await db.SaveChangesAsync();

        var userA = await db.Users.IgnoreQueryFilters().FirstOrDefaultAsync(u => u.CompanyId == companyA.Id)
            ?? await db.Users.IgnoreQueryFilters().FirstAsync(u => u.CompanyId != null);

        // Invoice in B
        var custB = new Customer { CompanyId = companyB.Id, Name = "CustB", Phone = "0100000000" };
        db.Customers.Add(custB);
        await db.SaveChangesAsync();

        var invoiceB = new Invoice
        {
            CompanyId = companyB.Id,
            CustomerId = custB.Id,
            InvoiceNumber = $"INV-{Guid.NewGuid():N}"[..20],
            InvoiceDate = DateTime.UtcNow,
            Subtotal = 100m, Discount = 0m, Tax = 0m, Total = 100m,
            PaidAmount = 0m, RemainingAmount = 100m,
            Status = InvoiceStatus.Draft, CreatedBy = userA.Id,
            CalculationModel = InvoiceCalculationModel.Legacy,
        };
        db.Invoices.Add(invoiceB);
        await db.SaveChangesAsync();
        db.ChangeTracker.Clear();

        // SalesReturn in A referencing B's invoice
        db.SalesReturns.Add(new SalesReturn
        {
            CompanyId = companyA.Id,
            BranchId = branchA.Id,
            InvoiceId = invoiceB.Id,
            Number = $"SR-{Guid.NewGuid():N}",
            Status = SalesReturnStatus.Draft,
            RequestedBy = userA.Id,
        });

        await Assert.ThrowsAsync<DbUpdateException>(() => db.SaveChangesAsync());
    }
}