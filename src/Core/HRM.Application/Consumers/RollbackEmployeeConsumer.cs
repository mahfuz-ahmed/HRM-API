using MassTransit;
using Shared.Events;
using System.Threading.Tasks;
using HRM.Application.IRepository.Authentication;
using Microsoft.Extensions.Logging;

namespace HRM.Application.Consumers
{
    public class RollbackEmployeeConsumer : IConsumer<RollbackEmployee>
    {
        private readonly IUserDetailsRepository _repository;
        private readonly ILogger<RollbackEmployeeConsumer> _logger;

        public RollbackEmployeeConsumer(IUserDetailsRepository repository, ILogger<RollbackEmployeeConsumer> logger)
        {
            _repository = repository;
            _logger = logger;
        }

        public async Task Consume(ConsumeContext<RollbackEmployee> context)
        {
            _logger.LogWarning("Rolling back employee {EmployeeId} due to: {Reason}", context.Message.EmployeeId, context.Message.Reason);
            
            // Delete or deactivate the employee record to maintain consistency
            await _repository.DeleteUserDetailsAsync(context.Message.EmployeeId);
        }
    }
}
