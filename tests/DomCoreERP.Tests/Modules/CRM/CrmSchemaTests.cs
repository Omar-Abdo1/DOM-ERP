using System.Data;

using DomCoreERP.Core.Entities;
using DomCoreERP.Core.Entities.Core;
using DomCoreERP.Core.Entities.Modules.CRM;
using DomCoreERP.Core.Enums;
using DomCoreERP.Core.Services;
using DomCoreERP.Repository;
using DomCoreERP.Tests.Fixture;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Npgsql;

namespace DomCoreERP.Tests.Modules.CRM;

[Collection("TestApi")]
public class CrmSchemaTests
{
    private readonly TestWebApplicationFactory _factory;
    public CrmSchemaTests(TestWebApplicationFactory factory) => _factory = factory;

    private static async Task<long> ScalarAsync(DomCoreContext db, string sql)
    {
        var conn = db.Database.GetDbConnection();
        if (conn.State != ConnectionState.Open) await conn.OpenAsync();
        await using var cmd = conn.CreateCommand();
        cmd.CommandText = sql;
        return Convert.ToInt64(await cmd.ExecuteScalarAsync());
    }

    private static async Task<Guid> SeedCompanyAsync(DomCoreContext db, string tag)
    {
        var c = new Company { Id = Guid.NewGuid(), Name = $"CRM-{tag}-{Guid.NewGuid():N}", Status = CompanyStatus.Active };
        db.Companies.Add(c);
        await db.SaveChangesAsync();
        return c.Id;
    }

    private static async Task<Guid> SeedCustomerAsync(DomCoreContext db, Guid companyId)
    {
        var c = new Customer { CompanyId = companyId, Name = $"Cust-{Guid.NewGuid():N}", Phone = "0100000001" };
        db.Customers.Add(c);
        await db.SaveChangesAsync();
        return c.Id;
    }

    [Fact]
    public async Task Migration_Applied_AndCrmTablesExist()
    {
        using var scope = _factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<DomCoreContext>();
        var count = await ScalarAsync(db, @"
            SELECT COUNT(*) FROM information_schema.tables
            WHERE table_schema='public' AND table_name IN
                ('Leads','Opportunities','Interactions','FollowUps');");
        count.Should().Be(4);
    }

    [Fact]
    public async Task Leads_HasFilteredUniqueConvertedCustomerIndex()
    {
        using var scope = _factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<DomCoreContext>();
        var count = await ScalarAsync(db, @"
            SELECT COUNT(*) FROM pg_indexes
            WHERE schemaname='public' AND tablename='Leads'
              AND indexdef ILIKE '%UNIQUE%' AND indexdef ILIKE '%ConvertedCustomerId%'
              AND indexdef ILIKE '%IS NOT NULL%';");
        count.Should().BeGreaterOrEqualTo(1);
    }

    [Fact]
    public async Task Opportunities_HasLeadOrCustomerCheck()
    {
        using var scope = _factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<DomCoreContext>();
        var count = await ScalarAsync(db, @"
            SELECT COUNT(*) FROM pg_constraint
            WHERE contype='c' AND conrelid='public.""Opportunities""'::regclass
              AND conname='CK_Opportunities_HasLeadOrCustomer';");
        count.Should().Be(1);
    }

    [Fact]
    public async Task Interactions_HasTargetCheck()
    {
        using var scope = _factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<DomCoreContext>();
        var count = await ScalarAsync(db, @"
            SELECT COUNT(*) FROM pg_constraint
            WHERE contype='c' AND conrelid='public.""Interactions""'::regclass
              AND conname='CK_Interactions_HasTarget';");
        count.Should().Be(1);
    }

    [Fact]
    public async Task Leads_CrossCompanyConvertedCustomer_Rejected()
    {
        using var scope = _factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<DomCoreContext>();
        var companyA = await SeedCompanyAsync(db, "A");
        var companyB = await SeedCompanyAsync(db, "B");
        var customerB = await SeedCustomerAsync(db, companyB);

        db.Leads.Add(new Lead { CompanyId = companyA, Name = "Bad lead", ConvertedCustomerId = customerB });
        var ex = await Assert.ThrowsAsync<DbUpdateException>(() => db.SaveChangesAsync());
        ex.InnerException.Should().BeOfType<PostgresException>().Which.SqlState.Should().Be("23503");
    }

    [Fact]
    public async Task Opportunity_CrossCompanyLead_Rejected()
    {
        using var scope = _factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<DomCoreContext>();
        var companyA = await SeedCompanyAsync(db, "A");
        var companyB = await SeedCompanyAsync(db, "B");

        var leadB = new Lead { CompanyId = companyB, Name = "Lead B" };
        db.Leads.Add(leadB);
        await db.SaveChangesAsync();

        db.Opportunities.Add(new Opportunity
        {
            CompanyId = companyA, LeadId = leadB.Id, Title = "Bad opp", ExpectedValue = 10m
        });
        var ex = await Assert.ThrowsAsync<DbUpdateException>(() => db.SaveChangesAsync());
        ex.InnerException.Should().BeOfType<PostgresException>().Which.SqlState.Should().Be("23503");
    }

    [Fact]
    public async Task Interaction_CrossCompanyCustomer_Rejected()
    {
        using var scope = _factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<DomCoreContext>();
        var companyA = await SeedCompanyAsync(db, "A");
        var companyB = await SeedCompanyAsync(db, "B");
        var customerB = await SeedCustomerAsync(db, companyB);

        var user = new User
        {
            Id = Guid.NewGuid(), CompanyId = companyA, FullName = "CRM Tester",
            UserName = $"crm-{Guid.NewGuid():N}@t.local", Email = $"crm-{Guid.NewGuid():N}@t.local", IsActive = true
        };
        db.Users.Add(user);
        await db.SaveChangesAsync();

        db.Interactions.Add(new Interaction
        {
            CompanyId = companyA, CustomerId = customerB, Type = InteractionType.Call,
            OccurredAt = DateTime.UtcNow, CreatedBy = user.Id
        });
        var ex = await Assert.ThrowsAsync<DbUpdateException>(() => db.SaveChangesAsync());
        ex.InnerException.Should().BeOfType<PostgresException>().Which.SqlState.Should().Be("23503");
    }

    [Fact]
    public async Task FollowUp_CrossCompanyLead_Rejected()
    {
        using var scope = _factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<DomCoreContext>();
        var companyA = await SeedCompanyAsync(db, "A");
        var companyB = await SeedCompanyAsync(db, "B");

        var leadB = new Lead { CompanyId = companyB, Name = "Lead B" };
        db.Leads.Add(leadB);
        await db.SaveChangesAsync();

        db.FollowUps.Add(new FollowUp
        {
            CompanyId = companyA, LeadId = leadB.Id, DueDate = new DateOnly(2027, 1, 1)
        });
        var ex = await Assert.ThrowsAsync<DbUpdateException>(() => db.SaveChangesAsync());
        ex.InnerException.Should().BeOfType<PostgresException>().Which.SqlState.Should().Be("23503");
    }

    [Fact]
    public async Task QueryFilters_AreApplied_ToAllPhase4Entities()
    {
        using var scope = _factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<DomCoreContext>();
        var types = new[]
        {
            typeof(Lead), typeof(Opportunity), typeof(Interaction), typeof(FollowUp),
            typeof(DomCoreERP.Core.Entities.Modules.HR.Department),
            typeof(DomCoreERP.Core.Entities.Modules.HR.Position),
            typeof(DomCoreERP.Core.Entities.Modules.HR.Employee),
            typeof(DomCoreERP.Core.Entities.Modules.HR.AttendanceRecord),
            typeof(DomCoreERP.Core.Entities.Modules.HR.LeaveType),
            typeof(DomCoreERP.Core.Entities.Modules.HR.LeaveRequest),
            typeof(DomCoreERP.Core.Entities.Modules.HR.LeaveBalance)
        };
        foreach (var t in types)
        {
            db.Model.FindEntityType(t)!.GetQueryFilter().Should().NotBeNull($"{t.Name} must have a tenant query filter");
        }
    }

    [Fact]
    public async Task TenantQueryFilter_IsolatesCompanies()
    {
        using var scope = _factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<DomCoreContext>();
        var companyA = await SeedCompanyAsync(db, "A");
        var companyB = await SeedCompanyAsync(db, "B");

        db.Leads.AddRange(
            new Lead { CompanyId = companyA, Name = "Lead A" },
            new Lead { CompanyId = companyB, Name = "Lead B" });
        await db.SaveChangesAsync();

        var options = scope.ServiceProvider.GetRequiredService<DbContextOptions<DomCoreContext>>();
        var stub = new StubCurrentUser { CompanyId = companyA, ResolvedCompanyId = companyA, IsSuperAdmin = false };
        await using var ctx = new DomCoreContext(options, stub);

        var visible = await ctx.Leads.ToListAsync();
        visible.Should().OnlyContain(l => l.CompanyId == companyA);
    }

    [Fact]
    public async Task NavigationProperties_Work_WithInclude()
    {
        using var scope = _factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<DomCoreContext>();
        var companyId = await SeedCompanyAsync(db, "nav");

        var lead = new Lead { CompanyId = companyId, Name = "Lead 1", Status = LeadStatus.New };
        db.Leads.Add(lead);
        await db.SaveChangesAsync();

        var opp = new Opportunity
        {
            CompanyId = companyId, LeadId = lead.Id, Title = "Opp 1",
            Stage = OpportunityStage.Proposal, ExpectedValue = 100m
        };
        db.Opportunities.Add(opp);
        await db.SaveChangesAsync();

        var loaded = await db.Opportunities.IgnoreQueryFilters()
            .Include(o => o.Lead)
            .SingleAsync(o => o.Id == opp.Id);

        loaded.Lead.Should().NotBeNull();
        loaded.Lead!.Name.Should().Be("Lead 1");
    }

    private sealed class StubCurrentUser : ICurrentUserService
    {
        public Guid? UserId => null;
        public string? Role => "COMPANYADMIN";
        public Guid? CompanyId { get; init; }
        public bool IsSuperAdmin { get; init; }
        public Guid? ResolvedCompanyId { get; init; }
    }
}