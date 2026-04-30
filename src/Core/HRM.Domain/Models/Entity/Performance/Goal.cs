using HRM.Domain.Models.Entity.Common;
using HRM.Domain.Models.Entity.EmployeeModule;

namespace HRM.Domain.Models.Entity.PerformanceModule
{
    public class Goal : Base
    {
        public int EmployeeId { get; set; } // References Users Id
        public Users Employee { get; set; } = null!;    
        public int? KpiId { get; set; } // Optional: link to department KPI
        public KPI? Kpi { get; set; }
        public required string Title { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        
        public GoalStatus Status { get; set; }
        public decimal CurrentProgress { get; set; }
        public decimal TargetValue { get; set; }
    }

    public enum GoalStatus
    {
        NotStarted,
        InProgress,
        Completed,
        Failed,
        Cancelled
    }
}

