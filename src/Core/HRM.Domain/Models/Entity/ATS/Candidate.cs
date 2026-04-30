using HRM.Domain.Models.Entity.Common;

namespace HRM.Domain.Models.Entity.ATSModule;

public class Candidate : Base
{
    public int JobPostingId { get; set; }
    public JobPosting JobPosting { get; set; } = null!;

    public required string FirstName { get; set; }
    public required string LastName { get; set; }
    public required string Email { get; set; }

    public string? Phone { get; set; }

    public string? ResumeFilePath { get; set; }
    public string? CoverLetterFilePath { get; set; }

    public CandidateStatus Status { get; set; }

    public decimal? ExpectedSalary { get; set; }
}

public enum CandidateStatus
{
    Applied,
    Screening,
    Shortlisted,
    InterviewScheduled,
    Interviewed,
    Offered,
    Hired,
    Rejected
}