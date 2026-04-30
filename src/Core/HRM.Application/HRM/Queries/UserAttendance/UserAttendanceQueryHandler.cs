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
    public class UserAttendanceGetDataQueryHandler : IRequestHandler<UserAttendanceGetDataQuery, ErrorOr<UserAttendance>>
    {
        public readonly IUserAttendanceRepository _userAttendanceRepository;

        public UserAttendanceGetDataQueryHandler(IUserAttendanceRepository userAttendanceRepository)
        {
            _userAttendanceRepository = userAttendanceRepository;
        }
        public async Task<ErrorOr<UserAttendance>> Handle(UserAttendanceGetDataQuery query, CancellationToken cancellationToken)
        {
            return await _userAttendanceRepository.UserAttendanceGetDataAsync(query.Id);
        }
    }

    public class UserAttendanceGetAllDataQueryHandler : IRequestHandler<UserAttendanceGetAllDataQuery, ErrorOr<IEnumerable<UserAttendance>>>
    {
        public readonly IUserAttendanceRepository _userAttendanceRepository;

        public UserAttendanceGetAllDataQueryHandler(IUserAttendanceRepository userAttendanceRepository)
        {
            _userAttendanceRepository = userAttendanceRepository;
        }

        public async Task<ErrorOr<IEnumerable<UserAttendance>>> Handle(UserAttendanceGetAllDataQuery query, CancellationToken cancellationToken)
        {
            var userAttendance = await _userAttendanceRepository.UserAttendanceGetAllDataAsync();

            return ErrorOrFactory.From(userAttendance);
        }
    }

    public class UserAttendanceGetDataByDateQueryHandler : IRequestHandler<UserAttendanceGetDataByDateQuery, ErrorOr<IEnumerable<AttendanceDto>>>
    {
        public readonly IUserAttendanceRepository _userAttendanceRepository;

        public UserAttendanceGetDataByDateQueryHandler(IUserAttendanceRepository userAttendanceRepository)
        {
            _userAttendanceRepository = userAttendanceRepository;
        }

        public async Task<ErrorOr<IEnumerable<AttendanceDto>>> Handle(UserAttendanceGetDataByDateQuery query, CancellationToken cancellationToken)
        {
            var userAttendance = await _userAttendanceRepository.UserAttendanceGetDataByDateAsync(query.CompanyId, query.startDate, query.endDate);

            return ErrorOrFactory.From(userAttendance);
        }
    }

    public class UserAttendanceSummaryQueryHandler : IRequestHandler<UserAttendanceSummaryQuery, ErrorOr<AttendanceSummaryDto>>
    {
        public readonly IUserAttendanceRepository _userAttendanceRepository;

        public UserAttendanceSummaryQueryHandler(IUserAttendanceRepository userAttendanceRepository)
        {
            _userAttendanceRepository = userAttendanceRepository;
        }

        public async Task<ErrorOr<AttendanceSummaryDto>> Handle(UserAttendanceSummaryQuery query, CancellationToken cancellationToken)
        {
            var userAttendance = await _userAttendanceRepository.UserAttendanceGetSummaryAsync(query.CompanyId, query.startDate, query.endDate);

            return userAttendance;
        }
    }
}


