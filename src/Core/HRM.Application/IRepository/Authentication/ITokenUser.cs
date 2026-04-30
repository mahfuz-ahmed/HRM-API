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

using System.Security.Claims;

namespace HRM.Application.IRepository.Authentication
{
    public interface ITokenUser
    {
        ClaimsPrincipal GetCurrentUser();
        string GetUserId();
        string GetUserCompanyId();
        string GetUserName();
        string GetUserFullName();
        string GetUserEmail();
        string GetUserRole();
        bool IsActive();
    }
}

