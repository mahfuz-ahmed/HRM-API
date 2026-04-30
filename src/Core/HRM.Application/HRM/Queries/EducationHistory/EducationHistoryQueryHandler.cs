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
    public class EducationHistoryGetDataQueryHandler : IRequestHandler<EducationHistoryGetDataQuery, EducationHistory>
    {
        public readonly IEducationHistoryRepository _educationHistoryRepository;

        public EducationHistoryGetDataQueryHandler(IEducationHistoryRepository educationHistoryRepository)
        {
            _educationHistoryRepository = educationHistoryRepository;
        }
        public async Task<EducationHistory> Handle(EducationHistoryGetDataQuery query, CancellationToken cancellationToken)
        {
            return await _educationHistoryRepository.EducationHistoryGetDataAsync(query.Id);
        }
    }

    public class EducationHistoryGetAllDataQueryHandler : IRequestHandler<EducationHistoryGetAllDataQuery, IEnumerable<EducationHistory>>
    {
        public readonly IEducationHistoryRepository _educationHistoryRepository;

        public EducationHistoryGetAllDataQueryHandler(IEducationHistoryRepository educationHistoryRepository)
        {
            _educationHistoryRepository = educationHistoryRepository;
        }

        public async Task<IEnumerable<EducationHistory>> Handle(EducationHistoryGetAllDataQuery query, CancellationToken cancellationToken)
        {
            return await _educationHistoryRepository.EducationHistoryGetAllDataAsync();
        }
    }
}

