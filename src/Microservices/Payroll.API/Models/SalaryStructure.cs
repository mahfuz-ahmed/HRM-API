using System;

namespace Payroll.API.Models
{
    public class SalaryStructure : BaseEntity
    {
        public required string Name { get; set; } // e.g., "Tier 1 Executive"
        public decimal TotalGross { get; set; }
        public bool IsActive { get; set; }
    }
}

