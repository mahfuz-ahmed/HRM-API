using HRM.Domain.Models.Entity.Common;
using HRM.Domain.Models.Entity.AttendanceModule;
using HRM.Domain.Models.Entity.CompanyModule;
using HRM.Domain.Models.Entity.EmployeeModule;
using HRM.Domain.Models.Entity.LeaveModule;
using HRM.Domain.Models.Entity.PayrollModule;
using HRM.Domain.Models.Entity.SaaSModule;
using HRM.Domain.Models.Entity.ATSModule;
using HRM.Domain.Models.Entity.WorkflowModule;
using ErrorOr;
using HRM.Application.IRepository.Performance;
using HRM.Domain.Models.Entity.PerformanceModule;
using MediatR;

namespace HRM.Application.Performance.Commands
{
    public record SubmitAppraisalCommand(Appraisal Appraisal) : IRequest<ErrorOr<Appraisal>>;

    public class SubmitAppraisalCommandHandler : IRequestHandler<SubmitAppraisalCommand, ErrorOr<Appraisal>>
    {
        private readonly IAppraisalRepository _repository;

        public SubmitAppraisalCommandHandler(IAppraisalRepository repository)
        {
            _repository = repository;
        }

        public async Task<ErrorOr<Appraisal>> Handle(SubmitAppraisalCommand request, CancellationToken cancellationToken)
        {
            request.Appraisal.Status = AppraisalStatus.Draft;
            await _repository.AddAsync(request.Appraisal);
            return request.Appraisal;
        }
    }
}

