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
using ErrorOr;
using HRM.Application;
using HRM.Domain;
using MediatR;

namespace HRM.Application
{
    public record UserGetDataQuery(int Id) : IRequest<ErrorOr<QueryUserDto>>;
    public record UserGetAllDataQuery() : IRequest<ErrorOr<IEnumerable<QueryUserDto>>>;
    public record UserGetDataByCompanyIdQuery(int CompanyId) : IRequest<ErrorOr<IEnumerable<QueryUserDto>>>;
    public record UserDuplicateCheckQuery(string checkData) : IRequest<ErrorOr<bool>>;
}

