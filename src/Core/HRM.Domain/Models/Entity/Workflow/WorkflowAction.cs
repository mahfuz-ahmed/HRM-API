using HRM.Domain.Models.Entity.Common;
using HRM.Domain.Models.Entity.EmployeeModule;

namespace HRM.Domain.Models.Entity.WorkflowModule
{
    public class WorkflowAction : Base
    {
        public int InstanceId { get; set; }
        public WorkflowInstance Instance { get; set; } = null!;

        public int StepId { get; set; }
        public WorkflowStep Step { get; set; } = null!;

        public int ActorId { get; set; }
        public Users Actor { get; set; } = null!;

        public required string Action { get; set; } // e.g., "Approved", "Rejected", "Commented"
        public string? Comment { get; set; }
        public DateTime ActionDate { get; set; }
    }
}

