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
using HRM.Application.DTO;
using HRM.Domain;
using MediatR;

namespace HRM.Application
{
    public record UserAttendanceGetDataQuery(int Id) : IRequest<ErrorOr<UserAttendance>>;
    public record UserAttendanceGetDataByCompanyIdQuery(int CompanyId) : IRequest<ErrorOr<IEnumerable<UserAttendance>>>;
    public record UserAttendanceGetAllDataQuery() : IRequest<ErrorOr<IEnumerable<UserAttendance>>>;
    public record UserAttendanceGetDataByDateQuery(int CompanyId, string startDate, string endDate) : IRequest<ErrorOr<IEnumerable<AttendanceDto>>>;
    public record UserAttendanceSummaryQuery(int CompanyId, string startDate, string endDate) : IRequest<ErrorOr<AttendanceSummaryDto>>;
}

