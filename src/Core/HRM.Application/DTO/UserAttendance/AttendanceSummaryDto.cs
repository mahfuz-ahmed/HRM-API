using HRM.Domain.Models.Entity.Common;
using HRM.Domain.Models.Entity.AttendanceModule;
using HRM.Domain.Models.Entity.CompanyModule;
using HRM.Domain.Models.Entity.EmployeeModule;
using HRM.Domain.Models.Entity.LeaveModule;
using HRM.Domain.Models.Entity.PayrollModule;
using HRM.Domain.Models.Entity.SaaSModule;
using HRM.Domain.Models.Entity.ATSModule;
using HRM.Domain.Models.Entity.PerformanceModule;
using HRM.Domain.Models.Entity.WorkflowModule;


namespace HRM.Application.DTO
{
    public class AttendanceSummaryDto
    {
        public int TotalPresent { get; set; }
        public int TotalAbsent{ get; set; }
        public int TotalLate{ get; set; }
        public int TotalLeave{ get; set; }
    }
}

