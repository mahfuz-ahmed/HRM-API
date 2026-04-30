using HRM.Domain.Models.Entity.Common;
using HRM.Domain.Models.Entity.CompanyModule;

namespace HRM.Domain.Models.Entity.PerformanceModule
{
    public class KPI : Base
    {
        public int DepartmentId { get; set; }
        public Department Department { get; set; } = null!;
        public required string Title { get; set; }
        public required string Description { get; set; }
        public decimal TargetScore { get; set; } // e.g., 5.0 scale, or $10000 sales
        public string? TargetUnit { get; set; } // e.g. "Numeric", "Percentage", "Currency"
        public bool IsActive { get; set; }
    }
}

