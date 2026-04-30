using HRM.Domain.Models.Entity.Common;
using HRM.Domain.Models.Entity.EmployeeModule;

namespace HRM.Domain.Models.Entity.PerformanceModule
{
    public class Appraisal : Base
    {
        public int EmployeeId { get; set; }
        public Users Employee { get; set; } = null!;
        public int ReviewerId { get; set; }
        public Users Reviewer { get; set; } = null!;
        public DateTime ReviewDate { get; set; }
        public decimal FinalScore { get; set; }
        public string? Comments { get; set; }
        public AppraisalStatus Status { get; set; }
    }

    public enum AppraisalStatus
    {
        Draft,
        Submitted,
        Reviewed,
        Finalized,
        Cancelled
    }
}
