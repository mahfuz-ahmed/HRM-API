using MassTransit;
using Shared.Events;
using System.Threading.Tasks;
using Attendance.API.Data;
using Microsoft.Extensions.Logging;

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
            _logger.LogInformation("Setting up attendance for employee {EmployeeId}", context.Message.EmployeeId);
            
            // Logic to assign default shift, etc.
            
            await context.Publish(new AttendanceConfigured(context.Message.CorrelationId, context.Message.EmployeeId));
        }
    }
}
