using HRM.Domain.Models.Entity.Common;
using HRM.Domain.Models.Entity.CompanyModule;

namespace HRM.Domain.Models.Entity.EmployeeModule
{
    public class UserDetails : Base
    {
        public int UserId { get; set; }
        public Users? User { get; set; }
        public required string FirstName { get; set; }
        public string? LastName { get; set; }
        public string? Gender { get; set; }
        public DateTime BirthDate { get; set; }
        public required string NIDNumber { get; set; }
        public int? DepartmentId { get; set; }
        public Department? Department { get; set; }
        public int? DesignationId { get; set; }
        public Designation? Designation { get; set; }
        public string? PresentAddress { get; set; }
        public string? PermanentAddress { get; set; }
        public string? About { get; set; }
        public string? Image { get; set; }
        public string? Signature { get; set; }
    }
}

