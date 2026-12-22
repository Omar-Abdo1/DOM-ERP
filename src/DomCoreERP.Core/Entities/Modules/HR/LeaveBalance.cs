using DomCoreERP.Core.Entities.Core;

namespace DomCoreERP.Core.Entities.Modules.HR;

public class LeaveBalance : BaseEntity, ITenantEntity
{
    public Guid CompanyId { get; set; }
    public Guid EmployeeId { get; set; }
    public Guid LeaveTypeId { get; set; }
    public int Year { get; set; }
    public decimal Entitled { get; set; }
    public decimal Used { get; set; }
    public uint RowVersion { get; set; }          // PostgreSQL xmin

    public Employee Employee { get; set; } = null!;
    public LeaveType LeaveType { get; set; } = null!;
}