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
using HRM.Application.DTO;
using HRM.Domain;

namespace HRM.Application
{
    public interface IUserAttendanceRepository
    {
        Task<UserAttendance> AddUserAttendanceAsync(UserAttendance employeeAttendance);
        Task<UserAttendance> UpdateUserAttendanceAsync(int employeeAttendanceId, UserAttendance employeeAttendance);
        Task<bool> DeleteUserAttendanceAsync(int employeeAttendanceId);
        Task<UserAttendance> UserAttendanceGetDataAsync(int Id);
        //Task<List<EmployeeAttendance>> GetEmployeeAttendanceByName(string name);
        Task<IEnumerable<UserAttendance>> UserAttendanceGetAllDataAsync();
        Task<IEnumerable<AttendanceDto>> UserAttendanceGetDataByDateAsync(int CompanyId, string startDate, string endDate);
        Task<AttendanceSummaryDto> UserAttendanceGetSummaryAsync(int CompanyId, string startDate, string endDate);
        Task<UserAttendance> UserAttendanceCheckInAsync(UserAttendance userAttendance);
        Task<UserAttendance> UserAttendanceCheckOutAsync(UserAttendance userAttendance);
    }
}

