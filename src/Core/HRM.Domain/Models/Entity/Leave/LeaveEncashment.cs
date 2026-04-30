using HRM.Domain.Models.Entity.EmployeeModule;
using HRM.Domain.Models.Entity.Common;

namespace HRM.Domain.Models.Entity.LeaveModule
{
    public class LeaveEncashment : Base
    {
        public int EmployeeId { get; set; }
        public Users Employee { get; set; } = null!;
        public int LeaveTypeId { get; set; }
        public LeaveType LeaveType { get; set; } = null!;
        public decimal LeaveDaysToEncash { get; set; }
        public decimal EncashmentAmount { get; set; }     
        public EncashmentStatus Status { get; set; }
        public DateTime RequestedDate { get; set; }
        public DateTime? ApprovedDate { get; set; }
    }

    public enum EncashmentStatus
    {
        Pending,
        Approved,
        Rejected,
        ProcessedForPayroll
    }
}

