using Microsoft.AspNetCore.Mvc;
using Payroll.API.Data;
using Payroll.API.Models;
using Microsoft.EntityFrameworkCore;

namespace Payroll.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PayslipController : ControllerBase
    {
        private readonly PayrollDbContext _context;
        private readonly ILogger<PayslipController> _logger;

        public PayslipController(PayrollDbContext context, ILogger<PayslipController> logger)
        {
            _context = context;
            _logger = logger;
        }

        /// <summary>Returns all payslips for a given employee.</summary>
        [HttpGet("{employeeId}")]
        public async Task<IActionResult> GetByEmployee(int employeeId)
        {
            var payslips = await _context.Payslips
                .Where(p => p.EmployeeId == employeeId)
                .OrderByDescending(p => p.Year).ThenByDescending(p => p.Month)
                .ToListAsync();
            return Ok(payslips);
        }

        /// <summary>Returns the payslip for a specific employee, month and year.</summary>
        [HttpGet("{employeeId}/{year}/{month}")]
        public async Task<IActionResult> GetPayslip(int employeeId, int year, int month)
        {
            var payslip = await _context.Payslips
                .FirstOrDefaultAsync(p => p.EmployeeId == employeeId && p.Year == year && p.Month == month);

            if (payslip == null)
                return NotFound($"No payslip found for Employee {employeeId} — {month}/{year}.");

            return Ok(payslip);
        }

        /// <summary>
        /// Locks a payslip so it cannot be further modified.
        /// A locked payslip is ready for payment processing.
        /// </summary>
        [HttpPatch("{employeeId}/{year}/{month}/lock")]
        public async Task<IActionResult> LockPayslip(int employeeId, int year, int month)
        {
            var payslip = await _context.Payslips
                .FirstOrDefaultAsync(p => p.EmployeeId == employeeId && p.Year == year && p.Month == month);

            if (payslip == null)
                return NotFound($"No payslip found for Employee {employeeId} — {month}/{year}.");

            if (payslip.IsLocked)
                return Conflict("Payslip is already locked.");

            payslip.IsLocked = true;
            payslip.UpdateDate = DateTime.UtcNow;
            await _context.SaveChangesAsync();

            _logger.LogInformation("Payslip locked for Employee {EmployeeId} — {Month}/{Year}.", employeeId, month, year);
            return Ok(payslip);
        }

        /// <summary>Marks a payslip as paid.</summary>
        [HttpPatch("{employeeId}/{year}/{month}/mark-paid")]
        public async Task<IActionResult> MarkAsPaid(int employeeId, int year, int month)
        {
            var payslip = await _context.Payslips
                .FirstOrDefaultAsync(p => p.EmployeeId == employeeId && p.Year == year && p.Month == month);

            if (payslip == null)
                return NotFound($"No payslip found for Employee {employeeId} — {month}/{year}.");

            if (!payslip.IsLocked)
                return BadRequest("Payslip must be locked before it can be marked as paid.");

            if (payslip.IsPaid)
                return Conflict("Payslip is already marked as paid.");

            payslip.IsPaid = true;
            payslip.UpdateDate = DateTime.UtcNow;
            await _context.SaveChangesAsync();

            _logger.LogInformation("Payslip marked as paid for Employee {EmployeeId} — {Month}/{Year}.", employeeId, month, year);
            return Ok(payslip);
        }
    }
}
