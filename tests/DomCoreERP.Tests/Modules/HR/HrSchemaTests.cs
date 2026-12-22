using System.Data;

using DomCoreERP.Core.Entities;
using DomCoreERP.Core.Entities.Core;
using DomCoreERP.Core.Entities.Modules.Core;
using DomCoreERP.Core.Entities.Modules.HR;
using DomCoreERP.Core.Enums;
using DomCoreERP.Repository;
using DomCoreERP.Tests.Fixture;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Npgsql;

namespace DomCoreERP.Tests.Modules.HR;

[Collection("TestApi")]
public class HrSchemaTests
{
    private readonly TestWebApplicationFactory _factory;
    public HrSchemaTests(TestWebApplicationFactory factory) => _factory = factory;

    private static async Task<long> ScalarAsync(DomCoreContext db, string sql)
    {
        var conn = db.Database.GetDbConnection();
        if (conn.State != ConnectionState.Open) await conn.OpenAsync();
        await using var cmd = conn.CreateCommand();
        cmd.CommandText = sql;
        return Convert.ToInt64(await cmd.ExecuteScalarAsync());
    }

    private sealed class Seed
    {
        public Guid CompanyId, BranchId, DepartmentId, PositionId, EmployeeId, LeaveTypeId, BalanceId;
    }

    private static async Task<Seed> SeedHrAsync(DomCoreContext db)
    {
        var s = new Seed();
        var company = new Company { Id = Guid.NewGuid(), Name = $"HR-{Guid.NewGuid():N}", Status = CompanyStatus.Active };
        db.Companies.Add(company);
        s.CompanyId = company.Id;

        var branch = new Branch { CompanyId = s.CompanyId, Name = $"B-{Guid.NewGuid():N}", Code = $"B-{Guid.NewGuid():N}", IsActive = true };
        db.Branches.Add(branch);
        s.BranchId = branch.Id;
        await db.SaveChangesAsync();

        var dept = new Department { CompanyId = s.CompanyId, Name = $"Dept-{Guid.NewGuid():N}", IsActive = true };
        db.Departments.Add(dept);
        s.DepartmentId = dept.Id;
        await db.SaveChangesAsync();

        var pos = new Position { CompanyId = s.CompanyId, DepartmentId = dept.Id, Name = "Dev", IsActive = true };
        db.Positions.Add(pos);
        s.PositionId = pos.Id;
        await db.SaveChangesAsync();

        var emp = new Employee
        {
            CompanyId = s.CompanyId, BranchId = s.BranchId, DepartmentId = dept.Id, PositionId = pos.Id,
            Code = $"E-{Guid.NewGuid():N}", FullName = "Emp One", HireDate = new DateOnly(2026, 1, 1),
            Status = EmployeeStatus.Active
        };
        db.Employees.Add(emp);
        s.EmployeeId = emp.Id;
        await db.SaveChangesAsync();

        var lt = new LeaveType { CompanyId = s.CompanyId, Name = $"Annual-{Guid.NewGuid():N}", IsPaid = true, DefaultAnnualDays = 21m };
        db.LeaveTypes.Add(lt);
        s.LeaveTypeId = lt.Id;
        await db.SaveChangesAsync();

        var bal = new LeaveBalance
        {
            CompanyId = s.CompanyId, EmployeeId = emp.Id, LeaveTypeId = lt.Id, Year = 2026,
            Entitled = 21m, Used = 0m
        };
        db.LeaveBalances.Add(bal);
        s.BalanceId = bal.Id;
        await db.SaveChangesAsync();
        db.ChangeTracker.Clear();
        return s;
    }

    [Fact]
    public async Task Migration_Applied_AndHrTablesExist()
    {
        using var scope = _factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<DomCoreContext>();
        var count = await ScalarAsync(db, @"
            SELECT COUNT(*) FROM information_schema.tables
            WHERE table_schema='public' AND table_name IN
                ('Departments','Positions','Employees','AttendanceRecords','LeaveTypes','LeaveRequests','LeaveBalances');");
        count.Should().Be(7);
    }

    [Fact]
    public async Task UniqueConstraints_Exist()
    {
        using var scope = _factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<DomCoreContext>();
        var count = await ScalarAsync(db, @"
            SELECT COUNT(*) FROM pg_indexes
            WHERE schemaname='public' AND indexdef ILIKE '%UNIQUE%' AND (
                (tablename='Departments' AND indexdef ILIKE '%Name%') OR
                (tablename='Employees' AND indexdef ILIKE '%Code%') OR
                (tablename='AttendanceRecords' AND indexdef ILIKE '%EmployeeId%' AND indexdef ILIKE '%Date%') OR
                (tablename='LeaveTypes' AND indexdef ILIKE '%Name%') OR
                (tablename='LeaveBalances' AND indexdef ILIKE '%EmployeeId%' AND indexdef ILIKE '%LeaveTypeId%' AND indexdef ILIKE '%Year%'));");
        count.Should().BeGreaterOrEqualTo(5);
    }

    [Fact]
    public async Task Employees_HasCompositeTenantFks()
    {
        using var scope = _factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<DomCoreContext>();
        var count = await ScalarAsync(db, @"
            SELECT COUNT(*) FROM pg_constraint
            WHERE contype='f' AND conrelid='public.""Employees""'::regclass
              AND replace(pg_get_constraintdef(oid), '""', '') ILIKE '%(CompanyId, BranchId)%'
              AND replace(pg_get_constraintdef(oid), '""', '') ILIKE '%REFERENCES Branches%';");
        count.Should().Be(1);
    }

    [Fact]
    public async Task Employee_CrossCompanyBranch_Rejected()
    {
        using var scope = _factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<DomCoreContext>();
        var a = await SeedHrAsync(db);
        var b = await SeedHrAsync(db);

        db.Employees.Add(new Employee
        {
            CompanyId = a.CompanyId, BranchId = b.BranchId, Code = $"BAD-{Guid.NewGuid():N}",
            FullName = "Bad", HireDate = new DateOnly(2026, 1, 1)
        });
        var ex = await Assert.ThrowsAsync<DbUpdateException>(() => db.SaveChangesAsync());
        ex.InnerException.Should().BeOfType<PostgresException>().Which.SqlState.Should().Be("23503");
    }

    [Fact]
    public async Task Position_CrossCompanyDepartment_Rejected()
    {
        using var scope = _factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<DomCoreContext>();
        var a = await SeedHrAsync(db);
        var b = await SeedHrAsync(db);

        db.Positions.Add(new Position
        {
            CompanyId = a.CompanyId, DepartmentId = b.DepartmentId, Name = "Bad pos", IsActive = true
        });
        var ex = await Assert.ThrowsAsync<DbUpdateException>(() => db.SaveChangesAsync());
        ex.InnerException.Should().BeOfType<PostgresException>().Which.SqlState.Should().Be("23503");
    }

    [Fact]
    public async Task Attendance_CrossCompanyEmployee_Rejected()
    {
        using var scope = _factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<DomCoreContext>();
        var a = await SeedHrAsync(db);
        var b = await SeedHrAsync(db);

        db.AttendanceRecords.Add(new AttendanceRecord
        {
            CompanyId = a.CompanyId, EmployeeId = b.EmployeeId, Date = new DateOnly(2026, 5, 1)
        });
        var ex = await Assert.ThrowsAsync<DbUpdateException>(() => db.SaveChangesAsync());
        ex.InnerException.Should().BeOfType<PostgresException>().Which.SqlState.Should().Be("23503");
    }

    [Fact]
    public async Task LeaveRequest_EndBeforeStart_Rejected()
    {
        using var scope = _factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<DomCoreContext>();
        var s = await SeedHrAsync(db);

        db.LeaveRequests.Add(new LeaveRequest
        {
            CompanyId = s.CompanyId, EmployeeId = s.EmployeeId, LeaveTypeId = s.LeaveTypeId,
            StartDate = new DateOnly(2026, 5, 10), EndDate = new DateOnly(2026, 5, 9), Days = 1m
        });
        var ex = await Assert.ThrowsAsync<DbUpdateException>(() => db.SaveChangesAsync());
        ex.InnerException.Should().BeOfType<PostgresException>().Which.SqlState.Should().Be("23514");
    }

    [Fact]
    public async Task LeaveBalances_HasNoPhysicalXminColumn()
    {
        using var scope = _factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<DomCoreContext>();
        var count = await ScalarAsync(db, @"
            SELECT COUNT(*) FROM information_schema.columns
            WHERE table_schema='public' AND table_name='LeaveBalances'
              AND column_name IN ('xmin','RowVersion','Version');");
        count.Should().Be(0);
    }

    [Fact]
    public async Task LeaveBalances_XminConcurrency_OneSucceedsOneThrows()
    {
        using var scope1 = _factory.Services.CreateScope();
        using var scope2 = _factory.Services.CreateScope();
        var db1 = scope1.ServiceProvider.GetRequiredService<DomCoreContext>();
        var db2 = scope2.ServiceProvider.GetRequiredService<DomCoreContext>();

        var s = await SeedHrAsync(db1);

        var b1 = await db1.LeaveBalances.IgnoreQueryFilters().SingleAsync(x => x.Id == s.BalanceId);
        var b2 = await db2.LeaveBalances.IgnoreQueryFilters().SingleAsync(x => x.Id == s.BalanceId);
        b1.Used = 1m;
        b2.Used = 2m;

        var t1 = db1.SaveChangesAsync();
        var t2 = db2.SaveChangesAsync();

        var failures = new List<Exception>();
        async Task Observe(Task t)
        {
            try { await t; }
            catch (Exception ex) { lock (failures) failures.Add(ex); }
        }
        await Task.WhenAll(Observe(t1), Observe(t2));

        failures.Should().ContainSingle();
        failures[0].Should().BeOfType<DbUpdateConcurrencyException>();
    }

    [Fact]
    public async Task NavigationProperties_Work_WithInclude_ThenInclude()
    {
        using var scope = _factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<DomCoreContext>();
        var s = await SeedHrAsync(db);

        var dept = await db.Departments.IgnoreQueryFilters()
            .Include(d => d.Employees)
            .ThenInclude(e => e.Branch)
            .SingleAsync(d => d.Id == s.DepartmentId);

        dept.Employees.Should().ContainSingle(e => e.Id == s.EmployeeId);
        dept.Employees.Single().Branch.Id.Should().Be(s.BranchId);
    }
}