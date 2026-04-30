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
using HRM.Application.IRepository.LeaveManagement;
using MediatR;

namespace HRM.Application.LeaveManagement.Commands
{
    public record CreateLeavePolicyCommand(LeavePolicy LeavePolicy) : IRequest<ErrorOr<LeavePolicy>>;

    public class CreateLeavePolicyCommandHandler : IRequestHandler<CreateLeavePolicyCommand, ErrorOr<LeavePolicy>>
    {
        private readonly ILeavePolicyRepository _repository;

        public CreateLeavePolicyCommandHandler(ILeavePolicyRepository repository)
        {
            _repository = repository;
        }

        public async Task<ErrorOr<LeavePolicy>> Handle(CreateLeavePolicyCommand request, CancellationToken cancellationToken)
        {
            await _repository.AddAsync(request.LeavePolicy);
            return request.LeavePolicy;
        }
    }
}

