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
    public class BankInformationGetDataQueryHandler : IRequestHandler<BankInformationGetDataQuery, BankInformation>
    {
        public readonly IBankInformationRepository _bankInformationRepository;

        public BankInformationGetDataQueryHandler(IBankInformationRepository bankInformationRepository)
        {
            _bankInformationRepository = bankInformationRepository;
        }
        public async Task<BankInformation> Handle(BankInformationGetDataQuery query, CancellationToken cancellationToken)
        {
            return await _bankInformationRepository.BankInformationGetDataAsync(query.Id);
        }
    }

    public class BankInformationGetAllDataQueryHandler : IRequestHandler<BankInformationGetAllDataQuery, IEnumerable<BankInformation>>
    {
        public readonly IBankInformationRepository _bankInformationRepository;

        public BankInformationGetAllDataQueryHandler(IBankInformationRepository bankInformationRepository)
        {
            _bankInformationRepository = bankInformationRepository;
        }

        public async Task<IEnumerable<BankInformation>> Handle(BankInformationGetAllDataQuery query, CancellationToken cancellationToken)
        {
            return await _bankInformationRepository.BankInformationGetAllDataAsync();
        }
    }
}

