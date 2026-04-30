using HRM.Domain.Models.Entity.Common;
using HRM.Domain.Models.Entity.CompanyModule;

namespace HRM.Domain.Models.Entity.SaaSModule
{
    public class Subscription : Base
    {
        public int CompanyId { get; set; }
        public Company Company { get; set; } = null!;

        public int PlanId { get; set; }
        public Plan Plan { get; set; } = null!;

        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public bool IsActive { get; set; }
        public bool IsCanceled { get; set; }
        public string? LastPaymentStatus { get; set; }
    }
}
