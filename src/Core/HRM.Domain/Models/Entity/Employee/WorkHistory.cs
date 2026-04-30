using HRM.Domain.Models.Entity.Common;
namespace HRM.Domain.Models.Entity.EmployeeModule;

public class WorkHistory : Base
{
    public int UserId { get; set; }
    public Users? User { get; set; }
    public required string CompanyName { get; set; }
    public required string Designation { get; set; }
    public DateTime StartDate { get; set; }
    public DateTime? EndDate { get; set; }
    public string? Responsibilities { get; set; }
}