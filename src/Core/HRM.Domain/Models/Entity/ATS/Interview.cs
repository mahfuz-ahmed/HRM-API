using HRM.Domain.Models.Entity.Common;
using HRM.Domain.Models.Entity.EmployeeModule;

namespace HRM.Domain.Models.Entity.ATSModule
{
    public class Interview : Base
    {
        public int CandidateId { get; set; }
        public Candidate Candidate { get; set; } = null!;

        public int InterviewerId { get; set; } // Reference to Users entity (Employee Id)
        public Users Interviewer { get; set; } = null!;

        public DateTime ScheduledDate { get; set; }
        public int DurationMinutes { get; set; }

        public string? MeetingLink { get; set; } // For virtual interviews
        public string? Location { get; set; } // For physical interviews

        public InterviewStatus Status { get; set; }

        public string? Feedback { get; set; }
        public int? RatingScore { get; set; } // e.g. 1-10
    }

    public enum InterviewStatus
    {
        Scheduled,
        Completed,
        Cancelled,
        NoShow
    }
}

