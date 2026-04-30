using HRM.Domain.Models.Entity.Common;
using HRM.Domain.Models.Entity.EmployeeModule;

namespace HRM.Domain.Models.Entity.WorkflowModule
{
    public class WorkflowStep : Base
    {
        public int Id { get; set; }
        
        public int TemplateId { get; set; }
        public WorkflowTemplate Template { get; set; } = null!;

        public int SequenceNumber { get; set; }
        public required string StepName { get; set; }
        
        public int ApproverId { get; set; } // Fixed specific user or role
        public Users Approver { get; set; } = null!;

        public bool IsFinalStep { get; set; }
    }
}

