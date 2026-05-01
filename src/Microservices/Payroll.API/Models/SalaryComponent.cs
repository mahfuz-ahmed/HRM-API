using System;

namespace Payroll.API.Models
{
    public enum ComponentType { Earning, Deduction }
    public enum SalaryValueType { FlatAmount, Percentage }

    public class SalaryComponent : BaseEntity
    {
        public int SalaryStructureId { get; set; }
        public SalaryStructure SalaryStructure { get; set; } = null!;
        public required string Name { get; set; } // e.g. "Basic Pay", "Transport Allowance", "Tax"
        public ComponentType Type { get; set; }
        public SalaryValueType ValueType { get; set; }
        public decimal Value { get; set; } // e.g. 5000 flat, or 40 for 40%
        public bool IsTaxable { get; set; }
    }
}

