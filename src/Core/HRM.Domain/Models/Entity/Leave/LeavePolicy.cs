using HRM.Domain.Models.Entity.Common;

namespace HRM.Domain.Models.Entity.LeaveModule
{
    public class LeavePolicy : Base
    {
        public int LeaveTypeId { get; set; }
        public LeaveType LeaveType { get; set; } = null!;       
        public decimal MaxDaysPerYear { get; set; }
        public bool IsCarryForwardAllowed { get; set; }
        public decimal MaxCarryForwardDays { get; set; }
        public bool IsEncashmentAllowed { get; set; }     
        public int RequiredApprovalLevels { get; set; }
    }
}

