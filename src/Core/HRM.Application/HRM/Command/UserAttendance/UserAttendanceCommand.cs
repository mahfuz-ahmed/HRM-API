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
using HRM.Domain;
using MediatR;

namespace HRM.Application
{
    public record AddUserAttendanceCommand(UserAttendance userAttendance) : IRequest<ErrorOr<UserAttendance>>;
    public record UpdateUserAttendanceCommand(int userAttendanceId, UserAttendance userAttendance) : IRequest<ErrorOr<UserAttendance>>;
    public record DeleteUserAttendanceCommand(int userAttendanceId) : IRequest<ErrorOr<bool>>;
    public record CheckInUserAttendanceCommand(UserAttendance userAttendance) : IRequest<ErrorOr<UserAttendance>>;
    public record CheckOutUserAttendanceCommand(UserAttendance userAttendance) : IRequest<ErrorOr<UserAttendance>>;
}

