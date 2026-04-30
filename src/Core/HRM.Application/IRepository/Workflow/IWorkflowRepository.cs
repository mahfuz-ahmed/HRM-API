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

namespace HRM.Application.IRepository.Workflow
{
    public interface IWorkflowRepository
    {
        Task<WorkflowTemplate?> GetTemplateAsync(int Id);
        Task<WorkflowTemplate?> GetTemplateByNameAsync(string name);
        Task<WorkflowInstance> CreateInstanceAsync(WorkflowInstance instance);
        Task<WorkflowInstance?> GetInstanceAsync(int Id);
        Task AddActionAsync(WorkflowAction action);
        Task UpdateInstanceAsync(WorkflowInstance instance);
    }
}

