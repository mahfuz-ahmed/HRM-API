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
    public interface IUserDetailsRepository
    {
        Task<UserDetails> AddUserDetailsAsync(UserDetails userDetails);
        Task<UserDetails> UpdateUserDetailsAsync(int userDetailsId, UserDetails userDetails);
        Task<bool> DeleteUserDetailsAsync(int userDetailsId);
        Task<UserDetails?> UserDetailsGetDataAsync(int Id);
        Task<UserDetails?> UserDetailsGetDataByUserIDAsync(int UserId);
        Task<IEnumerable<UserDetails>> UserDetailsGetAllDataAsync();
    }
}

