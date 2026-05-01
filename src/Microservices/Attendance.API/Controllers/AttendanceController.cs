using MediatR;
using Microsoft.AspNetCore.Mvc;
using Attendance.API.Models;
using Attendance.API.Data;
using Microsoft.EntityFrameworkCore;
using MassTransit;
using Shared.Events;

namespace Attendance.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AttendanceController : ControllerBase
    {
        private readonly AttendanceDbContext _context;
        private readonly IPublishEndpoint _publishEndpoint;
        private readonly ILogger<AttendanceController> _logger;

        public AttendanceController(AttendanceDbContext context, IPublishEndpoint publishEndpoint, ILogger<AttendanceController> logger)
        {
            _context = context;
            _publishEndpoint = publishEndpoint;
            _logger = logger;
        }

        [HttpGet]
        public async Task<IActionResult> GetAttendanceRecords()
        {
            return Ok(await _context.AttendanceRecords.Include(a => a.Employee).ToListAsync());
        }

        [HttpGet("{employeeId}")]
        public async Task<IActionResult> GetByEmployee(int employeeId)
        {
            var records = await _context.AttendanceRecords
                .Where(a => a.EmployeeId == employeeId)
                .OrderByDescending(a => a.Date)
                .ToListAsync();
            return Ok(records);
        }

        /// <summary>
        /// Calculates attendance for an employee on a given date using their assigned shift rules,
        /// saves the AttendanceRecord and publishes IAttendanceCalculatedEvent for Payroll processing.
        /// </summary>
        [HttpPost("AutoCalculate")]
        public async Task<IActionResult> AutoCalculate(int employeeId, DateTime date, TimeSpan clockIn, TimeSpan clockOut)
        {
            // 1. Load the employee with their assigned shift
            var employee = await _context.Employees
                .Include(e => e.CurrentShift)
                .FirstOrDefaultAsync(e => e.EmployeeId == employeeId);

            if (employee == null)
                return NotFound($"Employee {employeeId} not found in Attendance service.");

            if (employee.CurrentShift == null)
                return BadRequest($"Employee {employeeId} has no shift assigned. Please configure a shift first.");

            var shift = employee.CurrentShift;

            // 2. Core business calculations
            var workedMinutes = (clockOut - clockIn).TotalMinutes;
            var scheduledMinutes = (shift.EndTime - shift.StartTime).TotalMinutes;

            var totalHours = Math.Max(0, (decimal)(workedMinutes / 60));
            var lateMinutes = 0;
            var overtimeHours = 0m;
            var status = AttendanceStatus.Present;
            var isHalfDay = false;
            var isAbsent = false;

            // Late arrival detection (clock-in after shift start + grace period)
            var latestAllowedClockIn = shift.StartTime.Add(TimeSpan.FromMinutes(shift.GracePeriodMinutes));
            if (clockIn > latestAllowedClockIn)
            {
                lateMinutes = (int)(clockIn - shift.StartTime).TotalMinutes;
                status = AttendanceStatus.Late;
            }

            // Half-day detection (worked less than HalfDayMinutes)
            if (workedMinutes > 0 && workedMinutes < shift.HalfDayMinutes)
            {
                status = AttendanceStatus.HalfDay;
                isHalfDay = true;
            }

            // Absent detection (no hours at all)
            if (workedMinutes <= 0)
            {
                status = AttendanceStatus.Absent;
                isAbsent = true;
                totalHours = 0;
            }

            // Overtime detection (worked beyond scheduled end time)
            if (!isAbsent && clockOut > shift.EndTime)
            {
                var overtimeMinutes = (clockOut - shift.EndTime).TotalMinutes;
                overtimeHours = (decimal)(overtimeMinutes / 60);
            }

            // 3. Prevent duplicate records for the same employee/date
            var existing = await _context.AttendanceRecords
                .FirstOrDefaultAsync(r => r.EmployeeId == employeeId && r.Date.Date == date.Date);

            if (existing != null)
                return Conflict($"Attendance record already exists for employee {employeeId} on {date:yyyy-MM-dd}.");

            // 4. Save AttendanceRecord
            var record = new AttendanceRecord
            {
                EmployeeId = employeeId,
                Date = date.Date,
                ClockInTime = clockIn,
                ClockOutTime = clockOut,
                IsManual = false,
                IsBiometric = false,
                TotalHours = totalHours,
                OvertimeHours = overtimeHours,
                LateMinutes = lateMinutes,
                Status = status,
                TenantId = employee.TenantId,
                EntryDate = DateTime.UtcNow
            };

            _context.AttendanceRecords.Add(record);
            await _context.SaveChangesAsync();

            // 5. Publish event so Payroll.API can compute the payslip
            await _publishEndpoint.Publish<IAttendanceCalculatedEvent>(new
            {
                EmployeeId = employeeId,
                Date = date.Date,
                TotalHours = totalHours,
                OvertimeHours = overtimeHours,
                LateMinutes = lateMinutes,
                TenantId = employee.TenantId,
                IsHalfDay = isHalfDay,
                IsAbsent = isAbsent
            });

            _logger.LogInformation(
                "Attendance calculated for Employee {EmployeeId} on {Date}: {Status}, {TotalHours}h worked, {OvertimeHours}h OT, {LateMinutes}min late",
                employeeId, date, status, totalHours, overtimeHours, lateMinutes);

            return Ok(record);
        }
    }
}
