using MassTransit;
using Shared.Events;
using System.Threading.Tasks;
using Payroll.API.Data;
using Payroll.API.Models;
using Microsoft.Extensions.Logging;

namespace Payroll.API.Consumers
{
    public class SetupPayrollConsumer : IConsumer<SetupPayrollCommand>
    {
        private readonly PayrollDbContext _dbContext;
        private readonly ILogger<SetupPayrollConsumer> _logger;

        public SetupPayrollConsumer(PayrollDbContext dbContext, ILogger<SetupPayrollConsumer> logger)
        {
            _dbContext = dbContext;
            _logger = logger;
        }

        public async Task Consume(ConsumeContext<SetupPayrollCommand> context)
        {
            _logger.LogInformation("Setting up payroll for employee {EmployeeId}", context.Message.EmployeeId);
            
            // Logic to initialize payroll (e.g., set base salary, tax info)
            // For now, just ensure the employee exists (they should have been synced via EmployeeCreated event)
            
            await context.Publish(new PayrollConfigured(context.Message.CorrelationId, context.Message.EmployeeId));
        }
    }
}
