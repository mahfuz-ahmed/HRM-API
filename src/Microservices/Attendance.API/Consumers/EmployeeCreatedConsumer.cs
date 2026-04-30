using System;
using System.Threading.Tasks;
using MassTransit;
using Shared.Events;
using Microsoft.Extensions.Logging;
using Attendance.API.Data;
using Attendance.API.Models;

namespace Attendance.API.Consumers
{
    public class EmployeeCreatedConsumer : IConsumer<IEmployeeCreatedEvent>
    {
        private readonly ILogger<EmployeeCreatedConsumer> _logger;
        private readonly AttendanceDbContext _dbContext;

        public EmployeeCreatedConsumer(ILogger<EmployeeCreatedConsumer> logger, AttendanceDbContext dbContext)
        {
            _logger = logger;
            _dbContext = dbContext;
        }

        public async Task Consume(ConsumeContext<IEmployeeCreatedEvent> context)
        {
            var data = context.Message;
            _logger.LogInformation("Received EmployeeCreatedEvent for {FirstName} {LastName} (TenantId: {TenantId})", 
                data.FirstName, data.LastName, data.TenantId);
            
            var employee = await _dbContext.Employees.FindAsync(data.EmployeeId);
            if (employee == null)
            {
                _dbContext.Employees.Add(new EmployeeDetails
                {
                    EmployeeId = data.EmployeeId,
                    FirstName = data.FirstName,
                    LastName = data.LastName,
                    Email = data.Email,
                    CurrentShiftId = data.DefaultShiftId,
                    TenantId = data.TenantId,
                    EntryDate = DateTime.UtcNow,
                    EntryUserId = 1 // System
                });
                await _dbContext.SaveChangesAsync();
                _logger.LogInformation("Successfully synced Employee {EmployeeId} to local DB", data.EmployeeId);
            }
        }
    }
}

