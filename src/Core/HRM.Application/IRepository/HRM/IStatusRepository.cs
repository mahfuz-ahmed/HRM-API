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
    public interface IStatusRepository
    {
        Task<RequestStatus> AddStatusAsync(RequestStatus status);
        Task<RequestStatus> UpdateStatusAsync(int statuseId, RequestStatus status);
        Task<bool> DeleteStatusAsync(int statuseId);
        Task<RequestStatus> StatusGetDataAsync(int Id);
        //Task<List<LeaveType>> GetLeaveTypeByName(string name);
        Task<IEnumerable<RequestStatus>> StatusGetAllDataAsync();
    }
}

