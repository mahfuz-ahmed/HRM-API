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
    public class AddStatusCommandHandler : IRequestHandler<AddStatusCommand, RequestStatus>
    {
        private readonly IStatusRepository _statusRepository;

        public AddStatusCommandHandler(IStatusRepository statusRepository)
        {
            _statusRepository = statusRepository;
        }

        public async Task<RequestStatus> Handle(AddStatusCommand command, CancellationToken cancellationToken)
        {

            var addedStatus = await _statusRepository.AddStatusAsync(command.status);
            return addedStatus;
        }
    }

    public class UpdateStatusCommandHandler : IRequestHandler<UpdateStatusCommand, RequestStatus>
    {
        private readonly IStatusRepository _statusRepository;

        public UpdateStatusCommandHandler(IStatusRepository statusRepository)
        {
            _statusRepository = statusRepository;
        }

        public async Task<RequestStatus> Handle(UpdateStatusCommand command, CancellationToken cancellationToken)
        {
            return await _statusRepository.UpdateStatusAsync(command.statusId, command.status);
        }
    }

    public class DeleteStatusCommandHandler : IRequestHandler<DeleteStatusCommand, bool>
    {
        private readonly IStatusRepository _statusRepository;

        public DeleteStatusCommandHandler(IStatusRepository statusRepository)
        {
            _statusRepository = statusRepository;
        }
        public async Task<bool> Handle(DeleteStatusCommand command, CancellationToken cancellationToken)
        {
            return await _statusRepository.DeleteStatusAsync(command.statusId);
        }
    }
}

