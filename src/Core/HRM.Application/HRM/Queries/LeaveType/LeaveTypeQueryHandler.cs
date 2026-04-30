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
    public class LeaveTypeGetDataQueryHandler : IRequestHandler<LeaveTypeGetDataQuery, LeaveType>
    {
        public readonly ILeaveTypeRepository _leaveTypeRepository;

        public LeaveTypeGetDataQueryHandler(ILeaveTypeRepository leaveTypeRepository)
        {
            _leaveTypeRepository = leaveTypeRepository;
        }
        public async Task<LeaveType> Handle(LeaveTypeGetDataQuery query, CancellationToken cancellationToken)
        {
            return await _leaveTypeRepository.LeaveTypeGetDataAsync(query.Id);
        }
    }

    public class LeaveTypeGetAllDataQueryHandler : IRequestHandler<LeaveTypeGetAllDataQuery, IEnumerable<LeaveType>>
    {
        public readonly ILeaveTypeRepository _leaveTypeRepository;

        public LeaveTypeGetAllDataQueryHandler(ILeaveTypeRepository leaveTypeRepository)
        {
            _leaveTypeRepository = leaveTypeRepository;
        }

        public async Task<IEnumerable<LeaveType>> Handle(LeaveTypeGetAllDataQuery query, CancellationToken cancellationToken)
        {
            return await _leaveTypeRepository.LeaveTypeGetAllDataAsync();
        }
    }
}


