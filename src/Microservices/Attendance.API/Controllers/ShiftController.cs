using MediatR;
using Microsoft.AspNetCore.Mvc;
using Attendance.API.Models;
using Attendance.API.Data;
using Microsoft.EntityFrameworkCore;

namespace Attendance.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ShiftController : ControllerBase
    {
        private readonly AttendanceDbContext _context;

        public ShiftController(AttendanceDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> GetShifts()
        {
            return Ok(await _context.Shifts.ToListAsync());
        }

        [HttpPost]
        public async Task<IActionResult> CreateShift([FromBody] Shift shift)
        {
            _context.Shifts.Add(shift);
            await _context.SaveChangesAsync();
            return CreatedAtAction(nameof(GetShifts), new { Id = shift.Id }, shift);
        }
    }
}

