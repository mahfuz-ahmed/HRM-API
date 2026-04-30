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
    public interface IAttendanceStatusRepository
    {
        Task<AttendanceStatus> AddAttendanceStatusAsync(AttendanceStatus attendanceStatus);
        Task<AttendanceStatus> UpdateAttendanceStatusAsync(int AttendanceStatusId, AttendanceStatus attendanceStatus);
        Task<bool> DeleteAttendanceStatusAsync(int AttendanceStatusId);
        Task<AttendanceStatus> AttendanceStatusGetDataAsync(int Id);
        //Task<List<AttendanceStatus>> GetAttendanceStatusByName(string name);
        Task<IEnumerable<AttendanceStatus>> AttendanceStatusGetAllDataAsync();
    }
}

