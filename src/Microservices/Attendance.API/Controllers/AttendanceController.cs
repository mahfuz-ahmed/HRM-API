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

        public AttendanceController(AttendanceDbContext context, IPublishEndpoint publishEndpoint)
        {
            _context = context;
            _publishEndpoint = publishEndpoint;
        }

        [HttpGet]
        public async Task<IActionResult> GetAttendanceRecords()
        {
            return Ok(await _context.AttendanceRecords.Include(a => a.Employee).ToListAsync());
        }

        [HttpPost("AutoCalculate")]
        public async Task<IActionResult> AutoCalculate(int employeeId, DateTime date)
        {
            // Dummy logic for MVP Event Generation
            var record = new AttendanceRecord 
            {
                EmployeeId = employeeId,
                Date = date,
                ClockInTime = new TimeSpan(9, 0, 0),
                ClockOutTime = new TimeSpan(17, 0, 0),
                IsManual = false,
                TotalHours = 8,
                Status = AttendanceStatus.Present
            };

            _context.AttendanceRecords.Add(record);
            await _context.SaveChangesAsync();

            return Ok(record);
        }
    }
}

