using HRM.Domain.Models.Entity.Common;

namespace HRM.Domain.Models.Entity.WorkflowModule
{
    public class WorkflowTemplate : Base
    {
        public int Id { get; set; }
        public required string Name { get; set; } // e.g., "Standard Leave Approval"
        public required string ModuleName { get; set; } // e.g., "LeaveManagement", "ATS", "Performance"
        public bool IsActive { get; set; }

        public ICollection<WorkflowStep> Steps { get; set; } = new List<WorkflowStep>();
    }
}

