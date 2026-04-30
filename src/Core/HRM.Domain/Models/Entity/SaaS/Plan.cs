using HRM.Domain.Models.Entity.Common;

namespace HRM.Domain.Models.Entity.SaaSModule
{
    public class Plan : Base
    {
        public required string Name { get; set; } // Basic, Pro, Enterprise
        public decimal MonthlyPrice { get; set; }
        public decimal YearlyPrice { get; set; }
        public int MaxEmployees { get; set; }
        public string? Features { get; set; } // JSON or comma separated feature keys
    }
}

