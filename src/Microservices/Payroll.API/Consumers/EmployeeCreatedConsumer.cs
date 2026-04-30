using System;
using System.Threading.Tasks;
using MassTransit;
using Shared.Events;
using Microsoft.Extensions.Logging;
using Payroll.API.Data;
using Payroll.API.Models;

namespace Payroll.API.Consumers
{
    public class EmployeeCreatedConsumer : IConsumer<IEmployeeCreatedEvent>
    {
        private readonly ILogger<EmployeeCreatedConsumer> _logger;
        private readonly PayrollDbContext _dbContext;

        public EmployeeCreatedConsumer(ILogger<EmployeeCreatedConsumer> logger, PayrollDbContext dbContext)
        {
            _logger = logger;
            _dbContext = dbContext;
        }

        public async Task Consume(ConsumeContext<IEmployeeCreatedEvent> context)
        {
            var data = context.Message;
            _logger.LogInformation("Received EmployeeCreatedEvent in Payroll for {FirstName} {LastName}", data.FirstName, data.LastName);
            
            var employee = await _dbContext.Employees.FindAsync(data.EmployeeId);
            if (employee == null)
            {
                _dbContext.Employees.Add(new EmployeeDetails
                {
                    EmployeeId = data.EmployeeId,
                    FirstName = data.FirstName,
                    LastName = data.LastName,
                    Email = data.Email,
                    BaseSalary = 0, // Will be updated via a SalaryAssignment event later
                    TenantId = data.TenantId,
                    EntryDate = DateTime.UtcNow,
                    EntryUserId = 1
                });
                await _dbContext.SaveChangesAsync();
                _logger.LogInformation("Successfully synced Employee {EmployeeId} to Payroll DB", data.EmployeeId);
            }
        }
    }
}

