using HRM.Domain.Models.Entity.Common;

namespace HRM.Domain.Models.Entity.EmployeeModule;

public class EmployeeDocument : Base
{
    public int UserId { get; set; }
    public Users? User { get; set; }
    public required string DocumentName { get; set; }
    public required string DocumentType { get; set; }
    public required string DocumentUrl { get; set; }
}