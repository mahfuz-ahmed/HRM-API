using MassTransit;
using Shared.Events;
using System.Threading.Tasks;

namespace Payroll.API.Consumers
{
    public class AttendanceCalculatedConsumer : IConsumer<IAttendanceCalculatedEvent>
    {
        public Task Consume(ConsumeContext<IAttendanceCalculatedEvent> context)
        {
            var evt = context.Message;
            
            // Logic to calculate payroll based on attendance goes here later.
            // i.e., fetching the SalaryStructure for this Employee and computing the payslip.
            
            System.Console.WriteLine($"\n--> Received Attendance for Employee {evt.EmployeeId} on {evt.Date.ToShortDateString()}");
            System.Console.WriteLine($"--- Total Hours: {evt.TotalHours}, Overtime: {evt.OvertimeHours}, Late: {evt.LateMinutes}");

            return Task.CompletedTask;
        }
    }
}

