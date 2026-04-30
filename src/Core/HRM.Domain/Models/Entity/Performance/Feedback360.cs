using HRM.Domain.Models.Entity.Common;
using HRM.Domain.Models.Entity.EmployeeModule;

namespace HRM.Domain.Models.Entity.PerformanceModule
{
    public class Feedback360 : Base
    {
        public int EmployeeId { get; set; }
        public Users Employee { get; set; } = null!;
        public int ProviderId { get; set; }
        public Users Provider { get; set; } = null!;
        public string? FeedbackText { get; set; }
        public int Rating { get; set; }
        public DateTime DateProvided { get; set; }
    }
}

