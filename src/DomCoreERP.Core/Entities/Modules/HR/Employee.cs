using System.Text.Json;
using DomCoreERP.Core.Entities.Core;
using DomCoreERP.Core.Entities.Modules.Core;
using DomCoreERP.Core.Enums;

namespace DomCoreERP.Core.Entities.Modules.HR;

public class Employee : BaseEntity, ITenantEntity
{
    public Guid CompanyId { get; set; }
    public Guid BranchId { get; set; }
    public Guid? DepartmentId { get; set; }
    public Guid? PositionId { get; set; }
    public Guid? UserId { get; set; }
    public string Code { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
    public string? Email { get; set; }
    public DateOnly HireDate { get; set; }
    public EmployeeStatus Status { get; set; } = EmployeeStatus.Active;
    public JsonDocument? CustomFields { get; set; }

    public Branch Branch { get; set; } = null!;
    public Department? Department { get; set; }
    public Position? Position { get; set; }
    public User? User { get; set; }
    public ICollection<AttendanceRecord> AttendanceRecords { get; set; } = new List<AttendanceRecord>();
    public ICollection<LeaveRequest> LeaveRequests { get; set; } = new List<LeaveRequest>();
    public ICollection<LeaveBalance> LeaveBalances { get; set; } = new List<LeaveBalance>();
}