using HRM.Domain.Models.Entity.Common;
using HRM.Domain.Models.Entity.CompanyModule;

namespace HRM.Domain.Models.Entity.EmployeeModule
{
    public class Users : Base
    {
        public required int CompanyId { get; set; }
        public Company? Company { get; set; }
        public required string FullName { get; set; }
        public required string Email { get; set; }
        public required string Password { get; set; }
        public bool IsActive { get; set; }
        public bool IsAdmin { get; set; }
        public required DateTime JoinDate { get; set; }
        public UserDetails? userDetails { get; set; }
    }
}
