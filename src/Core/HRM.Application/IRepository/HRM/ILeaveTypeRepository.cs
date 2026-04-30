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
    public interface ILeaveTypeRepository
    {
        Task<LeaveType> AddLeaveTypeAsync(LeaveType leaveType);
        Task<LeaveType> UpdateLeaveTypeAsync(int leaveTypeId, LeaveType leaveType);
        Task<bool> DeleteLeaveTypeAsync(int leaveTypeId);
        Task<LeaveType> LeaveTypeGetDataAsync(int Id);
        //Task<List<LeaveType>> GetLeaveTypeByName(string name);
        Task<IEnumerable<LeaveType>> LeaveTypeGetAllDataAsync();
    }
}

