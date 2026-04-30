using HRM.Domain.Models.Entity.Common;

namespace HRM.Domain.Models.Entity.EmployeeModule;

public class EmergencyContact : Base
{
    public int UserId { get; set; }
    public Users? User { get; set; }
    public required string Name { get; set; }
    public required string Relationship { get; set; }
    public required string PhoneNumber { get; set; }
    public string? AlternativePhoneNumber { get; set; }
}