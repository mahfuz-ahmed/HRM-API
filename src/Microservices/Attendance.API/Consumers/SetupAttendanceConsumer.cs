using MassTransit;
using Shared.Events;
using System.Threading.Tasks;
using Attendance.API.Data;
using Attendance.API.Models;
using Microsoft.Extensions.Logging;
using Microsoft.EntityFrameworkCore;

namespace Attendance.API.Consumers
{
    public class SetupAttendanceConsumer : IConsumer<SetupAttendanceCommand>
    {
        private readonly AttendanceDbContext _dbContext;
        private readonly ILogger<SetupAttendanceConsumer> _logger;

        public SetupAttendanceConsumer(AttendanceDbContext dbContext, ILogger<SetupAttendanceConsumer> logger)
        {
            _dbContext = dbContext;
            _logger = logger;
        }

        public async Task Consume(ConsumeContext<SetupAttendanceCommand> context)
        {
            var employeeId = context.Message.EmployeeId;
            _logger.LogInformation("Setting up attendance for employee {EmployeeId}", employeeId);

            // 1. Verify the employee was synced via EmployeeCreatedConsumer
            var employee = await _dbContext.Employees
                .Include(e => e.CurrentShift)
                .FirstOrDefaultAsync(e => e.EmployeeId == employeeId);

            if (employee == null)
            {
                _logger.LogError("Cannot setup attendance — Employee {EmployeeId} not found in local DB.", employeeId);
                throw new InvalidOperationException($"Employee {employeeId} not found. Cannot configure attendance setup.");
            }

            // 2. Ensure a default shift exists (Id = 1 by convention; create one if missing)
            var defaultShift = await _dbContext.Shifts.FirstOrDefaultAsync(s => s.IsActive);

            if (defaultShift == null)
            {
                _logger.LogWarning("No active shift found. Creating a default Morning Shift for Employee {EmployeeId}.", employeeId);
                defaultShift = new Shift
                {
                    Name = "Morning Shift",
                    StartTime = new TimeSpan(9, 0, 0),
                    EndTime = new TimeSpan(17, 0, 0),
                    GracePeriodMinutes = 15,
                    HalfDayMinutes = 240, // 4 hours
                    IsActive = true,
                    TenantId = employee.TenantId,
                    EntryDate = DateTime.UtcNow
                };
                _dbContext.Shifts.Add(defaultShift);
                await _dbContext.SaveChangesAsync();
            }

            // 3. Assign the shift to the employee if not already set
            if (employee.CurrentShiftId == null || employee.CurrentShiftId == 0)
            {
                employee.CurrentShiftId = defaultShift.Id;
                employee.UpdateDate = DateTime.UtcNow;
                await _dbContext.SaveChangesAsync();
                _logger.LogInformation("Assigned Shift '{ShiftName}' to Employee {EmployeeId}.", defaultShift.Name, employeeId);
            }

            // 4. Confirm setup is complete
            await context.Publish(new AttendanceConfigured(context.Message.CorrelationId, employeeId));
            _logger.LogInformation("Attendance setup confirmed for Employee {EmployeeId}.", employeeId);
        }
    }
}
