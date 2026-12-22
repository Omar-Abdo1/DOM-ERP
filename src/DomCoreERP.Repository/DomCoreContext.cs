using System.Linq.Expressions;
using System.Reflection;
using DomCoreERP.Core.Entities;
using DomCoreERP.Core.Entities.Core;
using DomCoreERP.Core.Entities.Modules.Core;
using DomCoreERP.Core.Entities.Modules.CRM;
using DomCoreERP.Core.Entities.Modules.Finance;
using DomCoreERP.Core.Entities.Modules.HR;
using DomCoreERP.Core.Entities.Modules.Inventory;
using DomCoreERP.Core.Entities.Modules.Purchasing;
using DomCoreERP.Core.Entities.Modules.Sales;

using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Query;

using Module = DomCoreERP.Core.Entities.Modules.Core.Module;

namespace DomCoreERP.Repository;

public class DomCoreContext : IdentityDbContext<User, IdentityRole<Guid>, Guid>
{
    private readonly ICurrentUserService _currentUser;

    public DomCoreContext(
        DbContextOptions<DomCoreContext> options,
        ICurrentUserService currentUser) : base(options)
    {
        _currentUser = currentUser;
    }

    protected override void ConfigureConventions(ModelConfigurationBuilder configurationBuilder)
    {
        configurationBuilder.Properties<Enum>().HaveConversion<string>();
        configurationBuilder.Properties<decimal>().HavePrecision(18, 4);
    }

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);
        
        builder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());

        builder.Entity<User>().ToTable("Users");
        builder.Entity<IdentityRole<Guid>>().ToTable("Roles");
        builder.Entity<IdentityUserRole<Guid>>().ToTable("UserRoles");
        builder.Entity<IdentityUserClaim<Guid>>().ToTable("UserClaims");
        builder.Entity<IdentityUserLogin<Guid>>().ToTable("UserLogins");
        builder.Entity<IdentityRoleClaim<Guid>>().ToTable("RoleClaims");
        builder.Entity<IdentityUserToken<Guid>>().ToTable("UserTokens");
        
        // Define the filter template once outside the loop
        Expression<Func<ITenantEntity, bool>> tenantFilter = e =>
            (_currentUser.IsSuperAdmin && _currentUser.ResolvedCompanyId == null) ||
            EF.Property<Guid>(e, nameof(ITenantEntity.CompanyId)) == (_currentUser.ResolvedCompanyId ?? _currentUser.CompanyId);

           // Apply it to every entity implementing ITenantEntity
        foreach (var entityType in builder.Model.GetEntityTypes())
        {
            if (typeof(ITenantEntity).IsAssignableFrom(entityType.ClrType))
            {
                var parameter = Expression.Parameter(entityType.ClrType, "e");
                var body = ReplacingExpressionVisitor.Replace(tenantFilter.Parameters[0], parameter, tenantFilter.Body);
                builder.Entity(entityType.ClrType).HasQueryFilter(Expression.Lambda(body, parameter));
            }
        }

        // User has nullable CompanyId — SuperAdmin has none
        builder.Entity<User>().HasQueryFilter(u =>
    (_currentUser.IsSuperAdmin && _currentUser.ResolvedCompanyId == null) // Clause 1
    || u.CompanyId == (_currentUser.ResolvedCompanyId ?? _currentUser.CompanyId) // Clause 2
    || u.CompanyId == null); // Clause 3 , when joining so the row is not disapper when im super admin 

        // ActivityLog has nullable CompanyId — system-wide logs (null) only visible to SA
        builder.Entity<ActivityLog>().HasQueryFilter(a =>
            (_currentUser.IsSuperAdmin && _currentUser.ResolvedCompanyId == null)
            || a.CompanyId == (_currentUser.ResolvedCompanyId ?? _currentUser.CompanyId));
        
    }

    public DbSet<Company> Companies => Set<Company>();
    public DbSet<RefreshToken> RefreshTokens => Set<RefreshToken>();
    public DbSet<Product> Products => Set<Product>();
    public DbSet<Customer> Customers => Set<Customer>();
    public DbSet<Invoice> Invoices => Set<Invoice>();
    public DbSet<InvoiceItem> InvoiceItems => Set<InvoiceItem>();
    public DbSet<Payment> Payments => Set<Payment>();
    public DbSet<InventoryMovement> InventoryMovements => Set<InventoryMovement>();
    public DbSet<ActivityLog> ActivityLogs => Set<ActivityLog>();
    
    //phase 0
    public DbSet<Module> Modules => Set<Module>();
    public DbSet<CompanyModule> CompanyModules => Set<CompanyModule>();
    public DbSet<CompanyModuleEvent> CompanyModuleEvents =>  Set<CompanyModuleEvent>();
    
    //phase 1
    public DbSet<CompanySettings> CompanySettings => Set<CompanySettings>();
    public DbSet<Branch> Branches => Set<Branch>();
    public DbSet<CompanyRole> CompanyRoles => Set<CompanyRole>();
    public DbSet<CompanyRolePermission> CompanyRolePermissions => Set<CompanyRolePermission>();
    public DbSet<UserCompanyRole> UserCompanyRoles => Set<UserCompanyRole>();
    public DbSet<UserCompanyRoleBranch> UserCompanyRoleBranches => Set<UserCompanyRoleBranch>();
    public DbSet<CustomFieldDefinition> CustomFieldDefinitions => Set<CustomFieldDefinition>();
    public DbSet<DocumentSequence> DocumentSequences => Set<DocumentSequence>();
    public DbSet<Category> Categories => Set<Category>();
    public DbSet<Unit> Units => Set<Unit>();
    
    //phase 2
    public DbSet<Warehouse> Warehouses => Set<Warehouse>();
    public DbSet<StockLevel> StockLevels => Set<StockLevel>();
    public DbSet<StockTransfer> StockTransfers => Set<StockTransfer>();
    public DbSet<StockTransferItem> StockTransferItems => Set<StockTransferItem>();
    public DbSet<ProductInventorySettings> ProductInventorySettings => Set<ProductInventorySettings>();
    public DbSet<SalesReturn> SalesReturns => Set<SalesReturn>();
    public DbSet<SalesReturnItem> SalesReturnItems => Set<SalesReturnItem>();
    
    // Phase 3 — Purchasing
    public DbSet<Supplier> Suppliers => Set<Supplier>();
    public DbSet<PurchaseOrder> PurchaseOrders => Set<PurchaseOrder>();
    public DbSet<PurchaseOrderItem> PurchaseOrderItems => Set<PurchaseOrderItem>();
    public DbSet<PurchaseReceipt> PurchaseReceipts => Set<PurchaseReceipt>();
    public DbSet<PurchaseReceiptItem> PurchaseReceiptItems => Set<PurchaseReceiptItem>();
    public DbSet<SupplierInvoice> SupplierInvoices => Set<SupplierInvoice>();
    public DbSet<SupplierPayment> SupplierPayments => Set<SupplierPayment>();
    public DbSet<PurchaseReturn> PurchaseReturns => Set<PurchaseReturn>();
    public DbSet<PurchaseReturnItem> PurchaseReturnItems => Set<PurchaseReturnItem>();

// Phase 3 — Finance
    public DbSet<Account> Accounts => Set<Account>();
    public DbSet<FinanceCategory> FinanceCategories => Set<FinanceCategory>();
    public DbSet<AccountTransaction> AccountTransactions => Set<AccountTransaction>();
    
    // Phase 4 — CRM
    public DbSet<Lead> Leads => Set<Lead>();
    public DbSet<Opportunity> Opportunities => Set<Opportunity>();
    public DbSet<Interaction> Interactions => Set<Interaction>();
    public DbSet<FollowUp> FollowUps => Set<FollowUp>();
// Phase 4 — HR
    public DbSet<Department> Departments => Set<Department>();
    public DbSet<Position> Positions => Set<Position>();
    public DbSet<Employee> Employees => Set<Employee>();
    public DbSet<AttendanceRecord> AttendanceRecords => Set<AttendanceRecord>();
    public DbSet<LeaveType> LeaveTypes => Set<LeaveType>();
    public DbSet<LeaveRequest> LeaveRequests => Set<LeaveRequest>();
    public DbSet<LeaveBalance> LeaveBalances => Set<LeaveBalance>();
    
}