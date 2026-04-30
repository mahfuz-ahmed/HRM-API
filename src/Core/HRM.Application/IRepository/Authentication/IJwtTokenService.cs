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
using HRM.Domain.Authentication;
using System.Security.Claims;

namespace HRM.Application.IRepository.Authentication
{
    public interface IJwtTokenService
    {
        string GenerateAccessToken(Users employee);
        RefreshToken GenerateRefreshToken(int employeeId, string jwtId);
        ClaimsPrincipal? GetPrincipalFromExpiredToken(string token);
    }
}

