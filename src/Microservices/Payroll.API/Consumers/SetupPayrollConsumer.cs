using MassTransit;
using Shared.Events;
using System.Threading.Tasks;
using Payroll.API.Data;
using Payroll.API.Models;
using Microsoft.Extensions.Logging;
using Microsoft.EntityFrameworkCore;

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
            var employeeId = context.Message.EmployeeId;
            _logger.LogInformation("Setting up payroll for employee {EmployeeId}", employeeId);

            // 1. Verify the employee was synced via EmployeeCreatedConsumer
            var employee = await _dbContext.Employees
                .FirstOrDefaultAsync(e => e.EmployeeId == employeeId);

            if (employee == null)
            {
                _logger.LogError("Cannot setup payroll — Employee {EmployeeId} not found in Payroll DB.", employeeId);
                throw new InvalidOperationException($"Employee {employeeId} not found. Cannot configure payroll setup.");
            }

            // 2. Ensure an active SalaryStructure exists for this tenant; create a default one if missing
            var existingStructure = await _dbContext.SalaryStructures
                .FirstOrDefaultAsync(s => s.IsActive && s.TenantId == employee.TenantId);

            if (existingStructure == null)
            {
                _logger.LogInformation("No SalaryStructure found for TenantId {TenantId}. Creating default structure.", employee.TenantId);

                var defaultStructure = new SalaryStructure
                {
                    Name = "Standard Pay Structure",
                    TotalGross = employee.BaseSalary > 0 ? employee.BaseSalary : 50000m,
                    IsActive = true,
                    TenantId = employee.TenantId,
                    EntryDate = DateTime.UtcNow
                };

                _dbContext.SalaryStructures.Add(defaultStructure);
                await _dbContext.SaveChangesAsync(); // Save to get the generated Id

                // Seed default components (Basic Pay + Transport Allowance)
                _dbContext.SalaryComponents.AddRange(
                    new SalaryComponent
                    {
                        SalaryStructureId = defaultStructure.Id,
                        Name = "Basic Pay",
                        Type = ComponentType.Earning,
                        ValueType = SalaryValueType.Percentage,
                        Value = 60m, // 60% of BaseSalary
                        IsTaxable = true,
                        TenantId = employee.TenantId,
                        EntryDate = DateTime.UtcNow
                    },
                    new SalaryComponent
                    {
                        SalaryStructureId = defaultStructure.Id,
                        Name = "Transport Allowance",
                        Type = ComponentType.Earning,
                        ValueType = SalaryValueType.FlatAmount,
                        Value = 2000m,
                        IsTaxable = false,
                        TenantId = employee.TenantId,
                        EntryDate = DateTime.UtcNow
                    },
                    new SalaryComponent
                    {
                        SalaryStructureId = defaultStructure.Id,
                        Name = "Provident Fund",
                        Type = ComponentType.Deduction,
                        ValueType = SalaryValueType.Percentage,
                        Value = 5m, // 5% deduction
                        IsTaxable = false,
                        TenantId = employee.TenantId,
                        EntryDate = DateTime.UtcNow
                    }
                );

                await _dbContext.SaveChangesAsync();
                _logger.LogInformation("Default SalaryStructure created for Employee {EmployeeId}.", employeeId);
            }

            // 3. Confirm payroll setup is complete
            await context.Publish(new PayrollConfigured(context.Message.CorrelationId, employeeId));
            _logger.LogInformation("Payroll setup confirmed for Employee {EmployeeId}.", employeeId);
        }
    }
}
