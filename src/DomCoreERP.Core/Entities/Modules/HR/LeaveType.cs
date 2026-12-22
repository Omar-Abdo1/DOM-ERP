using DomCoreERP.Core.Entities.Core;

namespace DomCoreERP.Core.Entities.Modules.HR;

public class LeaveType : BaseEntity, ITenantEntity
{
    public Guid CompanyId { get; set; }
    public string Name { get; set; } = string.Empty;
    public bool IsPaid { get; set; }
    public decimal DefaultAnnualDays { get; set; }

    public ICollection<LeaveRequest> LeaveRequests { get; set; } = new List<LeaveRequest>();
    public ICollection<LeaveBalance> LeaveBalances { get; set; } = new List<LeaveBalance>();
}