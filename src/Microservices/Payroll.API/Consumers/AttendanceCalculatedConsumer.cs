using MassTransit;
using Shared.Events;
using System.Threading.Tasks;
using Payroll.API.Data;
using Payroll.API.Models;
using Microsoft.Extensions.Logging;
using Microsoft.EntityFrameworkCore;

namespace Payroll.API.Consumers
{
    public class AttendanceCalculatedConsumer : IConsumer<IAttendanceCalculatedEvent>
    {
        private readonly PayrollDbContext _dbContext;
        private readonly ILogger<AttendanceCalculatedConsumer> _logger;

        public AttendanceCalculatedConsumer(PayrollDbContext dbContext, ILogger<AttendanceCalculatedConsumer> logger)
        {
            _dbContext = dbContext;
            _logger = logger;
        }

        public async Task Consume(ConsumeContext<IAttendanceCalculatedEvent> context)
        {
            var evt = context.Message;
            _logger.LogInformation(
                "Received AttendanceCalculatedEvent for Employee {EmployeeId} on {Date}: {TotalHours}h, OT:{OvertimeHours}h, Late:{LateMinutes}min",
                evt.EmployeeId, evt.Date.ToShortDateString(), evt.TotalHours, evt.OvertimeHours, evt.LateMinutes);

            // 1. Verify employee exists in Payroll DB
            var employee = await _dbContext.Employees.FirstOrDefaultAsync(e => e.EmployeeId == evt.EmployeeId);
            if (employee == null)
            {
                _logger.LogWarning("Employee {EmployeeId} not found in Payroll DB. Skipping payslip computation.", evt.EmployeeId);
                return;
            }

            // 2. Load the salary structure with components for this employee
            var salaryStructure = await _dbContext.SalaryStructures
                .Include(s => s.Components)
                .FirstOrDefaultAsync(s => s.IsActive && s.TenantId == evt.TenantId);

            if (salaryStructure == null)
            {
                _logger.LogWarning("No active SalaryStructure found for TenantId {TenantId}. Using base salary only.", evt.TenantId);
            }

            // 3. Calculate pay components
            var workingDaysInMonth = 22m; // Standard assumption; can be made configurable
            var dailyRate = employee.BaseSalary / workingDaysInMonth;
            var hourlyRate = dailyRate / 8m;

            var totalAllowances = 0m;
            var totalDeductions = 0m;
            var taxDeduction = 0m;

            if (salaryStructure != null)
            {
                foreach (var component in salaryStructure.Components)
                {
                    var amount = component.ValueType == SalaryValueType.Percentage
                        ? employee.BaseSalary * (component.Value / 100m)
                        : component.Value;

                    if (component.Type == ComponentType.Earning)
                        totalAllowances += amount;
                    else
                        totalDeductions += amount;

                    if (component.IsTaxable && component.Type == ComponentType.Earning)
                        taxDeduction += amount * 0.10m; // Flat 10% tax on taxable earnings
                }
            }

            // Deduct for absent / half day
            var absentDeduction = evt.IsAbsent ? dailyRate : (evt.IsHalfDay ? dailyRate / 2m : 0m);
            totalDeductions += absentDeduction;

            // Overtime pay (1.5x hourly rate)
            var overtimePay = evt.OvertimeHours * hourlyRate * 1.5m;

            var netSalary = employee.BaseSalary + totalAllowances + overtimePay - totalDeductions - taxDeduction;

            // 4. Upsert the monthly Payslip (one per employee per month)
            var month = evt.Date.Month;
            var year = evt.Date.Year;

            var payslip = await _dbContext.Payslips
                .FirstOrDefaultAsync(p => p.EmployeeId == evt.EmployeeId && p.Month == month && p.Year == year);

            if (payslip == null)
            {
                payslip = new Payslip
                {
                    EmployeeId = evt.EmployeeId,
                    Month = month,
                    Year = year,
                    BasicSalary = employee.BaseSalary,
                    TotalAllowances = totalAllowances,
                    TotalDeductions = totalDeductions,
                    TaxDeduction = taxDeduction,
                    OvertimePay = overtimePay,
                    NetSalary = netSalary,
                    IsLocked = false,
                    IsPaid = false,
                    TenantId = evt.TenantId,
                    EntryDate = DateTime.UtcNow
                };
                _dbContext.Payslips.Add(payslip);
            }
            else
            {
                // Accumulate overtime and deductions across multiple attendance entries in the same month
                payslip.OvertimePay += overtimePay;
                payslip.TotalDeductions += absentDeduction;
                payslip.NetSalary = payslip.BasicSalary + payslip.TotalAllowances + payslip.OvertimePay
                                    - payslip.TotalDeductions - payslip.TaxDeduction;
                payslip.UpdateDate = DateTime.UtcNow;
            }

            await _dbContext.SaveChangesAsync();

            _logger.LogInformation(
                "Payslip upserted for Employee {EmployeeId} — {Month}/{Year}: Net={NetSalary:C}",
                evt.EmployeeId, month, year, payslip.NetSalary);
        }
    }
}

