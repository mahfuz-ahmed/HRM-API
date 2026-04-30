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
    public class PaySlipGetDataQueryHandler : IRequestHandler<PaySlipGetDataQuery, PaySlip>
    {
        public readonly IPaySlipRepository _paySlipRepository;

        public PaySlipGetDataQueryHandler(IPaySlipRepository paySlipRepository)
        {
            _paySlipRepository = paySlipRepository;
        }
        public async Task<PaySlip> Handle(PaySlipGetDataQuery query, CancellationToken cancellationToken)
        {
            return await _paySlipRepository.PaySlipGetDataAsync(query.Id);
        }
    }

    public class PaySlipGetAllDataQueryHandler : IRequestHandler<PaySlipGetAllDataQuery, IEnumerable<PaySlip>>
    {
        public readonly IPaySlipRepository _paySlipRepository;

        public PaySlipGetAllDataQueryHandler(IPaySlipRepository paySlipRepository)
        {
            _paySlipRepository = paySlipRepository;
        }

        public async Task<IEnumerable<PaySlip>> Handle(PaySlipGetAllDataQuery query, CancellationToken cancellationToken)
        {
            return await _paySlipRepository.PaySlipGetAllDataAsync();
        }
    }
}


