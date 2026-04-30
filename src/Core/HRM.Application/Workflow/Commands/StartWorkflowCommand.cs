using HRM.Domain.Models.Entity.Common;
using HRM.Domain.Models.Entity.AttendanceModule;
using HRM.Domain.Models.Entity.CompanyModule;
using HRM.Domain.Models.Entity.EmployeeModule;
using HRM.Domain.Models.Entity.LeaveModule;
using HRM.Domain.Models.Entity.PayrollModule;
using HRM.Domain.Models.Entity.SaaSModule;
using HRM.Domain.Models.Entity.ATSModule;
using HRM.Domain.Models.Entity.PerformanceModule;
using ErrorOr;
using HRM.Application.IRepository.Workflow;
using HRM.Domain.Models.Entity.WorkflowModule;
using MediatR;

namespace HRM.Application.Workflow.Commands
{
    public record StartWorkflowCommand(
        string TemplateName, 
        string TargetEntityType, 
        int TargetEntityId, 
        int RequesterId) : IRequest<ErrorOr<WorkflowInstance>>;

    public class StartWorkflowCommandHandler : IRequestHandler<StartWorkflowCommand, ErrorOr<WorkflowInstance>>
    {
        private readonly IWorkflowRepository _repository;

        public StartWorkflowCommandHandler(IWorkflowRepository repository)
        {
            _repository = repository;
        }

        public async Task<ErrorOr<WorkflowInstance>> Handle(StartWorkflowCommand request, CancellationToken cancellationToken)
        {
            var template = await _repository.GetTemplateByNameAsync(request.TemplateName);
            if (template == null) return Error.NotFound("Workflow.TemplateNotFound", "Workflow template not found");

            var instance = new WorkflowInstance
            {
                WorkflowTemplateId = template.Id,
                RequesterId = request.RequesterId,
                TargetEntityType = request.TargetEntityType,
                TargetEntityId = request.TargetEntityId,
                EntityType = request.TargetEntityType,
                Status = WorkflowStatus.Pending,
                CreatedAt = DateTime.UtcNow,
                CreatedBy = request.RequesterId
            };

            await _repository.CreateInstanceAsync(instance);
            return instance;
        }
    }
}

