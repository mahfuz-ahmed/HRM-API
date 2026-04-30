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
using MediatR;

namespace HRM.Application
{
    public record AddAttendanceStatusCommand(AttendanceStatus attendanceStatus) : IRequest<AttendanceStatus>;
    public record UpdateAttendanceStatusCommand(int AttendanceStatusId, AttendanceStatus attendanceStatus) : IRequest<AttendanceStatus>;
    public record DeleteAttendanceStatusCommand(int AttendanceStatusId) : IRequest<bool>;
}

