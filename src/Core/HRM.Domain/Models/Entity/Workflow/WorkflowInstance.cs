using HRM.Domain.Models.Entity.Common;
using HRM.Domain.Models.Entity.EmployeeModule;

namespace HRM.Domain.Models.Entity.WorkflowModule
{
    public class WorkflowInstance : Base
    {   
        public int WorkflowTemplateId { get; set; }
        public WorkflowTemplate Template { get; set; } = null!;

        public int RequesterId { get; set; }
        public Users? Initiator { get; set; }

        public int CurrentStepId { get; set; }
        public WorkflowStep? CurrentStep { get; set; }

        public int CurrentStepOrder { get; set; }

        public int TargetEntityId { get; set; } // The ID of the leave request, etc.
        public required string TargetEntityType { get; set; } // "Leave", "Expense", etc.
        public required string EntityType { get; set; } // Alias for TargetEntityType if needed

        public WorkflowStatus Status { get; set; }
        public DateTime StartedAt { get; set; }
        public DateTime? CompletedAt { get; set; }

        public ICollection<WorkflowAction> Actions { get; set; } = new List<WorkflowAction>();
    }

    public enum WorkflowStatus
    {
        Pending,
        InProgress,
        Completed,
        Terminated
    }
}
