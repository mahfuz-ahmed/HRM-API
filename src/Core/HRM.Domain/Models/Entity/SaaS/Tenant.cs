using HRM.Domain.Models.Entity.Common;

namespace HRM.Domain.Models.Entity.SaaSModule
{
    public class Tenant : Base
    {
        public required string Name { get; set; }
        public required string Domain { get; set; } // unique identifier
        public bool IsActive { get; set; }
    }
}

