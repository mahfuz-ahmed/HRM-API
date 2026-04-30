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
    public class AddBankInformationCommandHandler : IRequestHandler<AddBankInformationCommand, BankInformation>
    {
        private readonly IBankInformationRepository _bankInformationRepository;

        public AddBankInformationCommandHandler(IBankInformationRepository bankInformationRepository)
        {
            _bankInformationRepository = bankInformationRepository;
        }

        public async Task<BankInformation> Handle(AddBankInformationCommand command, CancellationToken cancellationToken)
        {

            var addedBankInformation = await _bankInformationRepository.AddBankInformationAsync(command.bankInformation);
            return addedBankInformation;
        }
    }

    public class UpdateBankInformationCommandHandler : IRequestHandler<UpdateBankInformationCommand, BankInformation>
    {
        private readonly IBankInformationRepository _bankInformationRepository;

        public UpdateBankInformationCommandHandler(IBankInformationRepository bankInformationRepository)
        {
            _bankInformationRepository = bankInformationRepository;
        }

        public async Task<BankInformation> Handle(UpdateBankInformationCommand command, CancellationToken cancellationToken)
        {
            return await _bankInformationRepository.UpdateBankInformationAsync(command.bankInformationId, command.bankInformation);
        }
    }

    public class DeleteBankInformationCommandHandler : IRequestHandler<DeleteBankInformationCommand, bool>
    {
        private readonly IBankInformationRepository _bankInformationRepository;

        public DeleteBankInformationCommandHandler(IBankInformationRepository bankInformationRepository)
        {
            _bankInformationRepository = bankInformationRepository;
        }
        public async Task<bool> Handle(DeleteBankInformationCommand command, CancellationToken cancellationToken)
        {
            return await _bankInformationRepository.DeleteBankInformationAsync(command.bankInformationId);
        }
    }
}

