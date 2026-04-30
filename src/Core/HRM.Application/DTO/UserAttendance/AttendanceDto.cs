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
    public class AttendanceDto
    {
        public int Id { get; set; }
        public int CompanyId { get; set; }
        public int UserId { get; set; }
        public string FullName { get; set; }
        public string DepartmentName { get; set; }
        public DateTime? AttendanceDate { get; set; }
        public DateTime? CheckIn { get; set; }
        public DateTime? CheckOut { get; set; }
        public int BreakMinutes { get; set; }
        public int? TotalMinutes { get; set; }
        public int? ProductionMinutes { get; set; }
        public int LateMinutes { get; set; }
        public int OverTimeMinutes { get; set; }
        public string Status { get; set; }
    }
}

