using HRM.Domain.Models.Entity.CompanyModule;
using HRM.Domain.Models.Entity.Common;

namespace HRM.Domain.Models.Entity.AttendanceModule
{
    public class AttendanceStatus : Base
    {
        public int CompanyId { get; set; }
        public Company? Company { get; set; }    
        public required string Status { get; set; }
    }
}

