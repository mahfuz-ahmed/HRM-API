using MassTransit;
using Shared.Events;
using System.Threading.Tasks;
using Attendance.API.Data;
using Attendance.API.Models;
using Microsoft.Extensions.Logging;
using Microsoft.EntityFrameworkCore;

namespace Attendance.API.Consumers
{
    /// <summary>
    /// Consumes raw attendance punch data published by the Core HRM monolith.
    /// Performs shift-based calculation (TotalHours, OvertimeHours, LateMinutes, Status)
    /// and publishes IAttendanceCalculatedEvent so Payroll.API can update the payslip.
    /// </summary>
    public class AttendanceLoggedConsumer : IConsumer<IAttendanceLoggedEvent>
    {
        private readonly AttendanceDbContext _dbContext;
        private readonly IPublishEndpoint _publishEndpoint;
        private readonly ILogger<AttendanceLoggedConsumer> _logger;

        public AttendanceLoggedConsumer(
            AttendanceDbContext dbContext,
            IPublishEndpoint publishEndpoint,
            ILogger<AttendanceLoggedConsumer> logger)
        {
            _dbContext = dbContext;
            _publishEndpoint = publishEndpoint;
            _logger = logger;
        }

        public async Task Consume(ConsumeContext<IAttendanceLoggedEvent> context)
        {
            var evt = context.Message;
            _logger.LogInformation("Received AttendanceLoggedEvent for Employee {EmployeeId} on {Date}", evt.EmployeeId, evt.Date);

            // 1. Load employee with their assigned shift
            var employee = await _dbContext.Employees
                .Include(e => e.CurrentShift)
                .FirstOrDefaultAsync(e => e.EmployeeId == evt.EmployeeId);

            if (employee == null)
            {
                _logger.LogWarning("Employee {EmployeeId} not found in Attendance DB. Cannot calculate attendance.", evt.EmployeeId);
                return;
            }

            if (employee.CurrentShift == null)
            {
                _logger.LogWarning("Employee {EmployeeId} has no shift assigned. Cannot calculate attendance.", evt.EmployeeId);
                return;
            }

            var shift = employee.CurrentShift;
            var clockIn = evt.ClockInTime ?? shift.StartTime;
            var clockOut = evt.ClockOutTime ?? shift.EndTime;

            // 2. Business calculations (same rules as AttendanceController.AutoCalculate)
            var workedMinutes = (clockOut - clockIn).TotalMinutes;

            var totalHours = Math.Max(0, (decimal)(workedMinutes / 60));
            var lateMinutes = 0;
            var overtimeHours = 0m;
            var status = AttendanceStatus.Present;
            var isHalfDay = false;
            var isAbsent = false;

            var latestAllowedClockIn = shift.StartTime.Add(TimeSpan.FromMinutes(shift.GracePeriodMinutes));
            if (clockIn > latestAllowedClockIn)
            {
                lateMinutes = (int)(clockIn - shift.StartTime).TotalMinutes;
                status = AttendanceStatus.Late;
            }

            if (workedMinutes > 0 && workedMinutes < shift.HalfDayMinutes)
            {
                status = AttendanceStatus.HalfDay;
                isHalfDay = true;
            }

            if (workedMinutes <= 0)
            {
                status = AttendanceStatus.Absent;
                isAbsent = true;
                totalHours = 0;
            }

            if (!isAbsent && clockOut > shift.EndTime)
            {
                var overtimeMinutes = (clockOut - shift.EndTime).TotalMinutes;
                overtimeHours = (decimal)(overtimeMinutes / 60);
            }

            // 3. Prevent duplicate records for the same employee/date
            var existing = await _dbContext.AttendanceRecords
                .FirstOrDefaultAsync(r => r.EmployeeId == evt.EmployeeId && r.Date.Date == evt.Date.Date);

            if (existing != null)
            {
                _logger.LogWarning("Attendance record already exists for Employee {EmployeeId} on {Date}. Skipping.", evt.EmployeeId, evt.Date);
                return;
            }

            // 4. Save AttendanceRecord
            var record = new AttendanceRecord
            {
                EmployeeId = evt.EmployeeId,
                Date = evt.Date.Date,
                ClockInTime = clockIn,
                ClockOutTime = clockOut,
                IsManual = evt.IsManual,
                IsBiometric = false,
                TotalHours = totalHours,
                OvertimeHours = overtimeHours,
                LateMinutes = lateMinutes,
                Status = status,
                TenantId = evt.TenantId,
                EntryDate = DateTime.UtcNow
            };

            _dbContext.AttendanceRecords.Add(record);
            await _dbContext.SaveChangesAsync();

            // 5. Publish IAttendanceCalculatedEvent → consumed by Payroll.API
            await _publishEndpoint.Publish<IAttendanceCalculatedEvent>(new
            {
                EmployeeId   = evt.EmployeeId,
                Date         = evt.Date.Date,
                TotalHours   = totalHours,
                OvertimeHours= overtimeHours,
                LateMinutes  = lateMinutes,
                TenantId     = evt.TenantId,
                IsHalfDay    = isHalfDay,
                IsAbsent     = isAbsent
            });

            _logger.LogInformation(
                "Attendance calculated via event for Employee {EmployeeId} on {Date}: {Status}, {TotalHours}h, {OvertimeHours}h OT, {LateMinutes}min late",
                evt.EmployeeId, evt.Date, status, totalHours, overtimeHours, lateMinutes);
        }
    }
}
