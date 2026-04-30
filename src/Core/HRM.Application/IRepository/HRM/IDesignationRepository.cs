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
    public interface IDesignationRepository
    {
        Task<Designation> AddDesignationAsync(Designation designation);
        Task<Designation> UpdateDesignationAsync(int DesignationId, Designation designation);
        Task<bool> DeleteDesignationAsync(Designation designation);
        Task<List<Designation>> GetDesignationByName(string name);
        Task<Designation> DesignationGetDataAsync(int Id);
        Task<IEnumerable<Designation>> DesignationGetDataByCompanyIdAsync(int CompanyId);
        Task<IEnumerable<Designation>> DesignationGetAllDataAsync();
        Task<bool> IsDesignationExistAsync(string designationName, int CompanyId);
        Task<bool> IsDesignationInUseAsync(int DesignationId);
    }
}

