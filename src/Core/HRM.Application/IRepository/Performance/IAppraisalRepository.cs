using HRM.Domain.Models.Entity.Common;
using HRM.Domain.Models.Entity.AttendanceModule;
using HRM.Domain.Models.Entity.CompanyModule;
using HRM.Domain.Models.Entity.EmployeeModule;
using HRM.Domain.Models.Entity.LeaveModule;
using HRM.Domain.Models.Entity.PayrollModule;
using HRM.Domain.Models.Entity.SaaSModule;
using HRM.Domain.Models.Entity.ATSModule;
using HRM.Domain.Models.Entity.WorkflowModule;
using HRM.Domain.Models.Entity.PerformanceModule;

namespace HRM.Application.IRepository.Performance
{
    public interface IAppraisalRepository
    {
        Task<Appraisal> AddAsync(Appraisal entity);
        Task<Appraisal?> GetByIdAsync(int Id);
        Task UpdateAsync(Appraisal entity);
    }
}

