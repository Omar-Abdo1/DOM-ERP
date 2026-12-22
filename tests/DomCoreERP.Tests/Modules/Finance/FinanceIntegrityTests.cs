using DomCoreERP.Core.Entities.Core;
using DomCoreERP.Core.Entities.Core;
using DomCoreERP.Core.Entities.Modules.Finance;
using DomCoreERP.Core.Entities.Modules.Purchasing;
using DomCoreERP.Core.Entities.Modules.Sales;
using DomCoreERP.Core.Enums;
using DomCoreERP.Repository;
using DomCoreERP.Tests.Fixture;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Npgsql;

namespace DomCoreERP.Tests.Modules.Finance;

[Collection("TestApi")]
public class FinanceIntegrityTests
{
    private readonly TestWebApplicationFactory _factory;
    public FinanceIntegrityTests(TestWebApplicationFactory factory) => _factory = factory;

    private sealed class Seed
    {
        public Guid CompanyAId, CompanyBId, UserAId, AccountAId, AccountBId,
            PaymentAId, PaymentBId, SupplierInvoiceAId, SupplierPaymentAId;
    }

    private static async Task<Seed> SeedFinanceAsync(DomCoreContext db)
    {
        var s = new Seed { CompanyAId = Guid.NewGuid(), CompanyBId = Guid.NewGuid() };

        var coA = new Company { Id = s.CompanyAId, Name = $"FA-{Guid.NewGuid():N}", Status = CompanyStatus.Active };
        var coB = new Company { Id = s.CompanyBId, Name = $"FB-{Guid.NewGuid():N}", Status = CompanyStatus.Active };
        db.Companies.AddRange(coA, coB);

        var userA = new User
        {
            Id = Guid.NewGuid(), CompanyId = s.CompanyAId, FullName = "Finance Tester",
            UserName = $"fu-{Guid.NewGuid():N}@t.local", Email = $"fu-{Guid.NewGuid():N}@t.local",
            IsActive = true
        };
        db.Users.Add(userA);
        s.UserAId = userA.Id;

        var accA = new Account { Id = Guid.NewGuid(), CompanyId = s.CompanyAId, Name = "Cash A", Type = AccountType.Cash, OpeningBalance = 0m, IsActive = true };
        var accB = new Account { Id = Guid.NewGuid(), CompanyId = s.CompanyBId, Name = "Cash B", Type = AccountType.Cash, OpeningBalance = 0m, IsActive = true };
        db.Accounts.AddRange(accA, accB);
        s.AccountAId = accA.Id; s.AccountBId = accB.Id;

        // company A customer / invoice / payment
        var custA = new Customer { CompanyId = s.CompanyAId, Name = "Cust A", Phone = "0100000001" };
        var custB = new Customer { CompanyId = s.CompanyBId, Name = "Cust B", Phone = "0100000002" };
        db.Customers.AddRange(custA, custB);
        await db.SaveChangesAsync();

        var invA = new Invoice
        {
            CompanyId = s.CompanyAId, CustomerId = custA.Id, InvoiceNumber = $"INV-{Guid.NewGuid():N}"[..30],
            InvoiceDate = DateTime.UtcNow, Subtotal = 100m, Discount = 0m, Tax = 0m, Total = 100m,
            PaidAmount = 0m, RemainingAmount = 100m, Status = InvoiceStatus.Draft,
            CreatedBy = s.UserAId, CalculationModel = InvoiceCalculationModel.Legacy
        };
        var invB = new Invoice
        {
            CompanyId = s.CompanyBId, CustomerId = custB.Id, InvoiceNumber = $"INV-{Guid.NewGuid():N}"[..30],
            InvoiceDate = DateTime.UtcNow, Subtotal = 100m, Discount = 0m, Tax = 0m, Total = 100m,
            PaidAmount = 0m, RemainingAmount = 100m, Status = InvoiceStatus.Draft,
            CreatedBy = s.UserAId, CalculationModel = InvoiceCalculationModel.Legacy
        };
        db.Invoices.AddRange(invA, invB);
        await db.SaveChangesAsync();

        var payA = new Payment
        {
            CompanyId = s.CompanyAId, InvoiceId = invA.Id, Amount = 50m, PaymentDate = DateTime.UtcNow,
            PaymentMethod = PaymentMethod.Cash, ReceivedBy = s.UserAId, Kind = PaymentKind.Receipt, AccountId = s.AccountAId
        };
        var payB = new Payment
        {
            CompanyId = s.CompanyBId, InvoiceId = invB.Id, Amount = 50m, PaymentDate = DateTime.UtcNow,
            PaymentMethod = PaymentMethod.Cash, ReceivedBy = s.UserAId, Kind = PaymentKind.Receipt
        };
        db.Payments.AddRange(payA, payB);
        await db.SaveChangesAsync();
        s.PaymentAId = payA.Id; s.PaymentBId = payB.Id;

        var supplierA = new Supplier { CompanyId = s.CompanyAId, Name = "Sup A", IsActive = true };
        db.Suppliers.Add(supplierA);
        await db.SaveChangesAsync();

        var supInvA = new SupplierInvoice
        {
            CompanyId = s.CompanyAId, SupplierId = supplierA.Id, Number = $"SI-{Guid.NewGuid():N}",
            InvoiceDate = DateTime.UtcNow, Total = 200m, PaidAmount = 0m,
            Status = SupplierInvoiceStatus.Issued, CreatedBy = s.UserAId
        };
        db.SupplierInvoices.Add(supInvA);
        await db.SaveChangesAsync();
        s.SupplierInvoiceAId = supInvA.Id;

        var supPayA = new SupplierPayment
        {
            CompanyId = s.CompanyAId, SupplierInvoiceId = supInvA.Id, Amount = 30m,
            PaymentDate = DateTime.UtcNow, CreatedBy = s.UserAId
        };
        db.SupplierPayments.Add(supPayA);
        await db.SaveChangesAsync();
        s.SupplierPaymentAId = supPayA.Id;

        db.ChangeTracker.Clear();
        return s;
    }

    private static void AssertPg(Exception ex, string sqlState)
    {
        ex.Should().BeOfType<DbUpdateException>();
        ex.InnerException.Should().BeOfType<PostgresException>().Which.SqlState.Should().Be(sqlState);
    }
    
    
    [Fact]
    public async Task AccountTransaction_InvalidSign_Rejected()
    {
        using var scope = _factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<DomCoreContext>();
        var s = await SeedFinanceAsync(db);

        db.AccountTransactions.Add(new AccountTransaction
        {
            CompanyId = s.CompanyAId, AccountId = s.AccountAId,
            Type = AccountTransactionType.ManualIncome, Amount = -10m,
            TransactionDate = DateTime.UtcNow, CreatedBy = s.UserAId
        });

        var ex = await Assert.ThrowsAsync<DbUpdateException>(() => db.SaveChangesAsync());
        AssertPg(ex, "23514");
    }

    [Fact]
    public async Task AccountTransaction_PurchasePaymentMustBeNegative_Rejected()
    {
        using var scope = _factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<DomCoreContext>();
        var s = await SeedFinanceAsync(db);

        db.AccountTransactions.Add(new AccountTransaction
        {
            CompanyId = s.CompanyAId, AccountId = s.AccountAId,
            SupplierPaymentId = s.SupplierPaymentAId,
            Type = AccountTransactionType.PurchasePayment, Amount = 30m,
            TransactionDate = DateTime.UtcNow, CreatedBy = s.UserAId
        });

        var ex = await Assert.ThrowsAsync<DbUpdateException>(() => db.SaveChangesAsync());
        AssertPg(ex, "23514");
    }

    [Fact]
    public async Task AccountTransaction_ValidPurchasePayment_Accepted()
    {
        using var scope = _factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<DomCoreContext>();
        var s = await SeedFinanceAsync(db);

        db.AccountTransactions.Add(new AccountTransaction
        {
            CompanyId = s.CompanyAId, AccountId = s.AccountAId,
            SupplierPaymentId = s.SupplierPaymentAId,
            Type = AccountTransactionType.PurchasePayment, Amount = -30m,
            TransactionDate = DateTime.UtcNow, CreatedBy = s.UserAId
        });

        await db.SaveChangesAsync();
        (await db.AccountTransactions.IgnoreQueryFilters()
            .CountAsync(t => t.SupplierPaymentId == s.SupplierPaymentAId)).Should().Be(1);
    }

    [Fact]
    public async Task Payments_CrossCompanyAccountId_Rejected()
    {
        using var scope = _factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<DomCoreContext>();
        var s = await SeedFinanceAsync(db);

        var invoice = await db.Invoices.IgnoreQueryFilters()
            .FirstAsync(i => i.CompanyId == s.CompanyAId);

        db.Payments.Add(new Payment
        {
            CompanyId = s.CompanyAId, InvoiceId = invoice.Id, AccountId = s.AccountBId,
            Amount = 10m, PaymentDate = DateTime.UtcNow, PaymentMethod = PaymentMethod.Cash,
            ReceivedBy = s.UserAId, Kind = PaymentKind.Receipt
        });

        var ex = await Assert.ThrowsAsync<DbUpdateException>(() => db.SaveChangesAsync());
        AssertPg(ex, "23503");
    }
}