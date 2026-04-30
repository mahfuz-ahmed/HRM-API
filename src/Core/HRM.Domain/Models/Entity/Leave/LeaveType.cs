using HRM.Domain.Models.Entity.CompanyModule;
using HRM.Domain.Models.Entity.Common;

namespace HRM.Domain.Models.Entity.LeaveModule
{
    public class LeaveType : Base
    {
        public int CompanyId { get; set; }
        public Company? Company { get; set; }
        public string Type { get; set; } = null!;
    }
}

