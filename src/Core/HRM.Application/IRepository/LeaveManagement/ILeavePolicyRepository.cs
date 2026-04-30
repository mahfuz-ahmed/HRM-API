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

namespace HRM.Application.IRepository.LeaveManagement
{
    public interface ILeavePolicyRepository
    {
        Task<LeavePolicy> AddAsync(LeavePolicy entity);
        Task<IEnumerable<LeavePolicy>> GetAllAsync(int tenantId);
    }
}

