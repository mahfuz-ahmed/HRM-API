using HRM.Domain.Models.Entity.Common;

namespace HRM.Domain.Models.Entity.SaaSModule
{
    public class FeatureAccess : Base
    {
        public int PlanId { get; set; }
        public Plan Plan { get; set; } = null!;

        public required string ModuleName { get; set; } // e.g., "Payroll", "ATS", "Workflow"
        public bool IsEnabled { get; set; }
    }
}

