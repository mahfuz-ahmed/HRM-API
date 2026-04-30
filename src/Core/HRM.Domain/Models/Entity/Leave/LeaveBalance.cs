using HRM.Domain.Models.Entity.EmployeeModule;
using HRM.Domain.Models.Entity.Common;

namespace HRM.Domain.Models.Entity.LeaveModule
{
    public class LeaveBalance : Base
    {
        public int EmployeeId { get; set; }
        public Users Employee { get; set; } = null!;
        public int LeaveTypeId { get; set; }
        public LeaveType LeaveType { get; set; } = null!;
        public int Year { get; set; }
        public decimal TotalAllocated { get; set; }
        public decimal TotalUsed { get; set; }
        public decimal CarriedForward { get; set; }
        public decimal Remaining => TotalAllocated + CarriedForward - TotalUsed;
    }
}

