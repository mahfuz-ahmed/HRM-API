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
    public class StatusGetDataQueryHandler : IRequestHandler<StatusGetDataQuery, RequestStatus>
    {
        public readonly IStatusRepository _statusRepository;

        public StatusGetDataQueryHandler(IStatusRepository statusRepository)
        {
            _statusRepository = statusRepository;
        }
        public async Task<RequestStatus> Handle(StatusGetDataQuery query, CancellationToken cancellationToken)
        {
            return await _statusRepository.StatusGetDataAsync(query.Id);
        }
    }

    public class StatusGetAllDataQueryHandler : IRequestHandler<StatusGetAllDataQuery, IEnumerable<RequestStatus>>
    {
        public readonly IStatusRepository _statusRepository;

        public StatusGetAllDataQueryHandler(IStatusRepository statusRepository)
        {
            _statusRepository = statusRepository;
        }

        public async Task<IEnumerable<RequestStatus>> Handle(StatusGetAllDataQuery query, CancellationToken cancellationToken)
        {
            return await _statusRepository.StatusGetAllDataAsync();
        }
    }
}


