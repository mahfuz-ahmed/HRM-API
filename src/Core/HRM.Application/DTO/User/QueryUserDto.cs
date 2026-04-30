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

namespace HRM.Application
{
    public class QueryUserDto
    {
        public int Id { get; set; }
        public int CompanyId { get; set; }
        public string FullName { get; set; } = default!;
        public string Email { get; set; } = default!;
        public DateTime JoinDate { get; set; }
        public bool IsActive { get; set; }
        public bool IsAdmin { get; set; }
        public string? JwtToken { get; set; }
        public string? RefreshToken { get; set; }
        public UserDetailsDto? UserDetails { get; set; }
    }
}

