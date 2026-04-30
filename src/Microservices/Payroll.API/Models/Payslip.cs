using System;

namespace Payroll.API.Models
{
    public class Payslip : BaseEntity
    {
        public int EmployeeId { get; set; } // References Monolith Users Id
        public int Month { get; set; }
        public int Year { get; set; }
        public decimal BasicSalary { get; set; }
        public decimal TotalAllowances { get; set; }
        public decimal TotalDeductions { get; set; }
        public decimal TaxDeduction { get; set; }
        public decimal OvertimePay { get; set; }
        public decimal NetSalary { get; set; }
        public bool IsLocked { get; set; }
        public bool IsPaid { get; set; }
    }
}

