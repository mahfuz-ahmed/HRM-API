using HRM.Domain.Models.Entity.Common;
using HRM.Domain.Models.Entity.CompanyModule;

namespace HRM.Domain.Models.Entity.ATSModule
{
    public class JobPosting : Base
    {
        public required string Title { get; set; }
        public required string Description { get; set; }
        public int DepartmentId { get; set; }
        public Department Department { get; set; } = null!;
        public int DesignationId { get; set; }
        public Designation Designation { get; set; } = null!;
        public int Vacancies { get; set; }
        public DateTime ApplicationDeadline { get; set; }
        public JobPostingStatus Status { get; set; }
    }

    public enum JobPostingStatus
    {
        Draft,
        Published,
        Closed,
        Cancelled
    }
}

