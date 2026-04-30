using HRM.Domain.Models.Entity.CompanyModule;
using HRM.Domain.Models.Entity.EmployeeModule;
using HRM.Domain.Models.Entity.Common;

namespace HRM.Domain.Models.Entity.LeaveModule
{
    public class Leave : Base
    {
        public int CompanyId { get; set; }
        public Company? Company { get; set; }
        public int UserId { get; set; }
        public Users? User { get; set; }
        public int LeaveTypeId { get; set; }
        public LeaveType? LeaveType { get; set; }
        public DateOnly StartDate { get; set; }
        public DateOnly EndDate { get; set; }
        public required string Reason { get; set; }
        public int StatusId { get; set; }
        public RequestStatus? Status { get; set; }
        public int RemainingAnnualLeave { get; set; }
        public int RemainingCasualLeave { get; set; }
        public int RemainingMedicalLeave { get; set; }
        public int ApprovalId { get; set; }
        public DateTime ApprovalDate { get; set; }
        public required string ApprovalComments { get; set; }
        public bool IsAdmin { get; set; }
    }
}

