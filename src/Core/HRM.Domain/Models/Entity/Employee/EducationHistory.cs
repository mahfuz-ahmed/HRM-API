using HRM.Domain.Models.Entity.Common;
using HRM.Domain.Models.Entity.CompanyModule;

namespace HRM.Domain.Models.Entity.EmployeeModule
{
    public class EducationHistory : Base
    {
        public int CompanyId { get; set; }
        public Company? Company { get; set; }
        public int UserId { get; set; }
        public Users? User { get; set; }
        public required string Institute { get; set; }
        public required string Subject { get; set; }
        public int PassingYear { get; set; }
    }
}

