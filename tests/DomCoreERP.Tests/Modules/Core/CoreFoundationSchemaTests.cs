using System.Data;
using DomCoreERP.Core.Entities;
using DomCoreERP.Core.Entities.Modules.Core;
using DomCoreERP.Core.Enums;
using DomCoreERP.Repository;
using DomCoreERP.Tests.Fixture;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace DomCoreERP.Tests.Modules.Core;

[Collection("TestApi")]
public class CoreFoundationSchemaTests
{
    private readonly TestWebApplicationFactory _factory;

    public CoreFoundationSchemaTests(TestWebApplicationFactory factory) => _factory = factory;

    private static async Task<long> ScalarAsync(DomCoreContext db, string sql)
    {
        var conn = db.Database.GetDbConnection();
        if (conn.State != ConnectionState.Open) await conn.OpenAsync();
        await using var cmd = conn.CreateCommand();
        cmd.CommandText = sql;
        var result = await cmd.ExecuteScalarAsync();
        return Convert.ToInt64(result);
    }

    private static async Task<Guid> SeedCompanyAsync(DomCoreContext db)
    {
        var company = new Company
        {
            Id = Guid.NewGuid(),
            Name = $"Co-{Guid.NewGuid():N}",
            Status = CompanyStatus.Active,
        };
        db.Companies.Add(company);
        await db.SaveChangesAsync();
        return company.Id;
    }

    private static async Task<CompanyRole> SeedRoleAsync(DomCoreContext db, Guid companyId)
    {
        var role = new CompanyRole
        {
            CompanyId = companyId,
            Name = $"Role-{Guid.NewGuid():N}",
            IsSystem = false,
            IsActive = true,
        };
        db.CompanyRoles.Add(role);
        await db.SaveChangesAsync();
        return role;
    }

    private static async Task<Branch> SeedBranchAsync(DomCoreContext db, Guid companyId)
    {
        var branch = new Branch
        {
            CompanyId = companyId,
            Name = $"Branch-{Guid.NewGuid():N}",
            Code = $"B-{Guid.NewGuid():N}",
            IsActive = true,
        };
        db.Branches.Add(branch);
        await db.SaveChangesAsync();
        return branch;
    }

    private static CompanySettings NewSettings(Guid companyId) => new()
    {
        CompanyId = companyId,
        Currency = "USD",
        TimeZone = "UTC",
        InvoicePrefix = "INV-",
        POPrefix = "PO-",
        GRNPrefix = "GRN-",
        RefundThreshold = 0m,
        SupportSessionMaxHours = 8,
    };

    [Fact]
    public async Task Migration_Applied_AndExpectedTablesExist()
    {
        using var scope = _factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<DomCoreContext>();

        var applied = (await db.Database.GetAppliedMigrationsAsync()).ToList();
        applied.Should().Contain(m => m.EndsWith("AddCoreFoundationTables"));

        var count = await ScalarAsync(db, @"
            SELECT COUNT(*) FROM information_schema.tables
            WHERE table_schema = 'public'
              AND table_name IN (
                'Companies','Customers','Products','Users','Roles','UserRoles','RoleClaims',
                'UserClaims','UserLogins','UserTokens','RefreshTokens','ActivityLogs',
                'InventoryMovements','Invoices','InvoiceItems','Payments',
                'Modules','CompanyModules','CompanyModuleEvents',
                'CompanySettings','Branches','CompanyRoles','CompanyRolePermissions',
                'UserCompanyRoles','UserCompanyRoleBranches','CustomFieldDefinitions',
                'DocumentSequences','Categories','Units');");

        count.Should().Be(29, "existing 16 MVP + 3 module catalog + 10 new core tables must exist");
    }

    [Fact]
    public async Task CompanySettings_DuplicateCompanyId_Throws()
    {
        using var scope = _factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<DomCoreContext>();

        var companyId = await SeedCompanyAsync(db);
        db.CompanySettings.Add(NewSettings(companyId));
        await db.SaveChangesAsync();
        db.ChangeTracker.Clear();

        db.CompanySettings.Add(NewSettings(companyId));
        await Assert.ThrowsAsync<DbUpdateException>(() => db.SaveChangesAsync());
    }

    [Fact]
    public async Task CompanyRole_DuplicateNamePerCompany_Throws()
    {
        using var scope = _factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<DomCoreContext>();

        var companyId = await SeedCompanyAsync(db);
        var name = $"Role-{Guid.NewGuid():N}";

        db.CompanyRoles.Add(new CompanyRole { CompanyId = companyId, Name = name, IsSystem = false, IsActive = true });
        await db.SaveChangesAsync();
        db.ChangeTracker.Clear();

        db.CompanyRoles.Add(new CompanyRole { CompanyId = companyId, Name = name, IsSystem = false, IsActive = true });
        await Assert.ThrowsAsync<DbUpdateException>(() => db.SaveChangesAsync());
    }

    [Fact]
    public async Task CompanyRolePermission_CrossCompanyRole_Throws()
    {
        using var scope = _factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<DomCoreContext>();

        var companyA = await SeedCompanyAsync(db);
        var companyB = await SeedCompanyAsync(db);
        var roleA = await SeedRoleAsync(db, companyA);
        db.ChangeTracker.Clear();

        db.CompanyRolePermissions.Add(new CompanyRolePermission
        {
            CompanyId = companyB,
            CompanyRoleId = roleA.Id,
            PermissionCode = "sales.read",
        });

        await Assert.ThrowsAsync<DbUpdateException>(() => db.SaveChangesAsync());
    }

    [Fact]
    public async Task CompanyRolePermission_DuplicatePermission_Throws()
    {
        using var scope = _factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<DomCoreContext>();

        var companyId = await SeedCompanyAsync(db);
        var role = await SeedRoleAsync(db, companyId);
        db.ChangeTracker.Clear();

        db.CompanyRolePermissions.Add(new CompanyRolePermission
        {
            CompanyId = companyId,
            CompanyRoleId = role.Id,
            PermissionCode = "sales.read",
        });
        await db.SaveChangesAsync();
        db.ChangeTracker.Clear();

        db.CompanyRolePermissions.Add(new CompanyRolePermission
        {
            CompanyId = companyId,
            CompanyRoleId = role.Id,
            PermissionCode = "sales.read",
        });
        await Assert.ThrowsAsync<DbUpdateException>(() => db.SaveChangesAsync());
    }

    [Fact]
    public async Task UserCompanyRole_DuplicateAssignment_Throws()
    {
        using var scope = _factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<DomCoreContext>();

        var user = await db.Users.IgnoreQueryFilters().FirstAsync(u => u.CompanyId != null);
        var companyId = user.CompanyId!.Value;
        var role = await SeedRoleAsync(db, companyId);
        db.ChangeTracker.Clear();

        db.UserCompanyRoles.Add(new UserCompanyRole
        {
            CompanyId = companyId,
            UserId = user.Id,
            CompanyRoleId = role.Id,
            ScopeType = CompanyRoleScope.Company,
            IsActive = true,
        });
        await db.SaveChangesAsync();
        db.ChangeTracker.Clear();

        db.UserCompanyRoles.Add(new UserCompanyRole
        {
            CompanyId = companyId,
            UserId = user.Id,
            CompanyRoleId = role.Id,
            ScopeType = CompanyRoleScope.Company,
            IsActive = true,
        });
        await Assert.ThrowsAsync<DbUpdateException>(() => db.SaveChangesAsync());
    }

    [Fact]
    public async Task UserCompanyRole_CrossCompanyRole_Throws()
    {
        using var scope = _factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<DomCoreContext>();

        var user = await db.Users.IgnoreQueryFilters().FirstAsync(u => u.CompanyId != null);
        var companyA = user.CompanyId!.Value;
        var companyB = await SeedCompanyAsync(db);
        var roleB = await SeedRoleAsync(db, companyB);
        db.ChangeTracker.Clear();

        db.UserCompanyRoles.Add(new UserCompanyRole
        {
            CompanyId = companyA,
            UserId = user.Id,
            CompanyRoleId = roleB.Id,
            ScopeType = CompanyRoleScope.Company,
            IsActive = true,
        });

        await Assert.ThrowsAsync<DbUpdateException>(() => db.SaveChangesAsync());
    }

    [Fact]
    public async Task UserCompanyRoleBranch_CrossCompanyBranch_Throws()
    {
        using var scope = _factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<DomCoreContext>();

        var user = await db.Users.IgnoreQueryFilters().FirstAsync(u => u.CompanyId != null);
        var companyA = user.CompanyId!.Value;
        var roleA = await SeedRoleAsync(db, companyA);

        var ucr = new UserCompanyRole
        {
            CompanyId = companyA,
            UserId = user.Id,
            CompanyRoleId = roleA.Id,
            ScopeType = CompanyRoleScope.Branch,
            IsActive = true,
        };
        db.UserCompanyRoles.Add(ucr);
        await db.SaveChangesAsync();

        var companyB = await SeedCompanyAsync(db);
        var branchB = await SeedBranchAsync(db, companyB);
        db.ChangeTracker.Clear();

        db.UserCompanyRoleBranches.Add(new UserCompanyRoleBranch
        {
            CompanyId = companyA,
            UserCompanyRoleId = ucr.Id,
            BranchId = branchB.Id,
        });

        await Assert.ThrowsAsync<DbUpdateException>(() => db.SaveChangesAsync());
    }

    [Fact]
    public async Task DocumentSequence_DuplicateCompanyAndKey_Throws()
    {
        using var scope = _factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<DomCoreContext>();

        var companyId = await SeedCompanyAsync(db);

        db.DocumentSequences.Add(new DocumentSequence
        {
            CompanyId = companyId,
            Key = "INV-2026",
            LastNumber = 1,
        });
        await db.SaveChangesAsync();
        db.ChangeTracker.Clear();

        db.DocumentSequences.Add(new DocumentSequence
        {
            CompanyId = companyId,
            Key = "INV-2026",
            LastNumber = 2,
        });
        await Assert.ThrowsAsync<DbUpdateException>(() => db.SaveChangesAsync());
    }

    [Fact]
    public async Task CustomFieldDefinition_DuplicateEntityTypeAndCode_Throws()
    {
        using var scope = _factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<DomCoreContext>();

        var companyId = await SeedCompanyAsync(db);

        db.CustomFieldDefinitions.Add(new CustomFieldDefinition
        {
            CompanyId = companyId,
            EntityType = CustomFieldEntityType.Product,
            Code = "FabricType",
            Label = "Fabric Type",
            DataType = CustomFieldDataType.Text,
            IsRequired = false,
            DisplayOrder = 1,
            IsActive = true,
        });
        await db.SaveChangesAsync();
        db.ChangeTracker.Clear();

        db.CustomFieldDefinitions.Add(new CustomFieldDefinition
        {
            CompanyId = companyId,
            EntityType = CustomFieldEntityType.Product,
            Code = "FabricType",
            Label = "Fabric Type",
            DataType = CustomFieldDataType.Text,
            IsRequired = false,
            DisplayOrder = 2,
            IsActive = true,
        });
        await Assert.ThrowsAsync<DbUpdateException>(() => db.SaveChangesAsync());
    }

    [Fact]
    public async Task Category_DuplicateNamePerCompany_Throws()
    {
        using var scope = _factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<DomCoreContext>();

        var companyId = await SeedCompanyAsync(db);
        var name = $"Cat-{Guid.NewGuid():N}";

        db.Categories.Add(new Category { CompanyId = companyId, Name = name, IsActive = true });
        await db.SaveChangesAsync();
        db.ChangeTracker.Clear();

        db.Categories.Add(new Category { CompanyId = companyId, Name = name, IsActive = true });
        await Assert.ThrowsAsync<DbUpdateException>(() => db.SaveChangesAsync());
    }

    [Fact]
    public async Task Unit_DuplicateCodePerCompany_Throws()
    {
        using var scope = _factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<DomCoreContext>();

        var companyId = await SeedCompanyAsync(db);
        var code = $"U-{Guid.NewGuid():N}";

        db.Units.Add(new Unit { CompanyId = companyId, Code = code, Name = "Unit A", IsActive = true });
        await db.SaveChangesAsync();
        db.ChangeTracker.Clear();

        db.Units.Add(new Unit { CompanyId = companyId, Code = code, Name = "Unit B", IsActive = true });
        await Assert.ThrowsAsync<DbUpdateException>(() => db.SaveChangesAsync());
    }
}