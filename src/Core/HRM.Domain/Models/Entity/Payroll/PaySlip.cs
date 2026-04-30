using HRM.Domain.Models.Entity.CompanyModule;
using HRM.Domain.Models.Entity.EmployeeModule;
using HRM.Domain.Models.Entity.Common;

namespace HRM.Domain.Models.Entity.PayrollModule
{
    public class PaySlip : Base
    {
        public int CompanyId { get; set; }
        public Company? Company { get; set; }
        public required int UserId { get; set; }
        public Users? User { get; set; }
        public int BasicSalary { get; set; }
        public int HousingAllowance { get; set; }
        public int TransportAllowance { get; set; }
        public int OtherAllowances { get; set; }
        public int TotalSalary { get; set; }
        public bool IsActive { get; set; }
    }
}

