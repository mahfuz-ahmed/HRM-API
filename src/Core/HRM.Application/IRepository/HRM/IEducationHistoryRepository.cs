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
using HRM.Domain;

namespace HRM.Application
{
    public interface IEducationHistoryRepository
    {
        Task<EducationHistory> AddEducationHistoryAsync(EducationHistory educationHistory);
        Task<EducationHistory> UpdateEducationHistoryAsync(int educationHistoryId, EducationHistory educationHistory);
        Task<bool> DeleteEducationHistoryAsync(int educationHistoryId);
        Task<List<EducationHistory>> GetEducationHistoryByName(string name);
        Task<EducationHistory> EducationHistoryGetDataAsync(int Id);
        Task<IEnumerable<EducationHistory>> EducationHistoryGetAllDataAsync();
    }
}

