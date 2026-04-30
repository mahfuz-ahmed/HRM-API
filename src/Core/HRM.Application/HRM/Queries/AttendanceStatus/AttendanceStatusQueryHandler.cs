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
    public class AttendanceStatusGetDataQueryHandler : IRequestHandler<AttendanceStatusGetDataQuery, AttendanceStatus>
    {
        public readonly IAttendanceStatusRepository _attendanceStatusRepository;

        public AttendanceStatusGetDataQueryHandler(IAttendanceStatusRepository attendanceStatusRepository)
        {
            _attendanceStatusRepository = attendanceStatusRepository;
        }
        public async Task<AttendanceStatus> Handle(AttendanceStatusGetDataQuery query, CancellationToken cancellationToken)
        {
            return await _attendanceStatusRepository.AttendanceStatusGetDataAsync(query.Id);
        }
    }

    public class AttendanceStatusGetAllDataQueryHandler : IRequestHandler<AttendanceStatusGetAllDataQuery, IEnumerable<AttendanceStatus>>
    {
        public readonly IAttendanceStatusRepository _attendanceStatusRepository;

        public AttendanceStatusGetAllDataQueryHandler(IAttendanceStatusRepository attendanceStatusRepository)
        {
            _attendanceStatusRepository = attendanceStatusRepository;
        }

        public async Task<IEnumerable<AttendanceStatus>> Handle(AttendanceStatusGetAllDataQuery query, CancellationToken cancellationToken)
        {
            return await _attendanceStatusRepository.AttendanceStatusGetAllDataAsync();
        }
    }
}

