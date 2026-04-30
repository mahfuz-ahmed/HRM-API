using HRM.Domain.Models.Entity.Common;
using HRM.Domain.Models.Entity.AttendanceModule;
using HRM.Domain.Models.Entity.CompanyModule;
using HRM.Domain.Models.Entity.EmployeeModule;
using HRM.Domain.Models.Entity.LeaveModule;
using HRM.Domain.Models.Entity.PayrollModule;
using HRM.Domain.Models.Entity.ATSModule;
using HRM.Domain.Models.Entity.PerformanceModule;
using HRM.Domain.Models.Entity.WorkflowModule;
using HRM.Domain.Models.Entity.SaaSModule;

namespace HRM.Application.IRepository.SaaS
{
    public interface ISubscriptionRepository
    {
        Task<Subscription> AddAsync(Subscription entity);
        Task<Subscription?> GetByCompanyIdAsync(int CompanyId);
        Task UpdateAsync(Subscription entity);
        Task<Plan?> GetPlanByIdAsync(int planId);
    }
}

