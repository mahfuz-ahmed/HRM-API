using HRM.Domain.Models.Entity.Common;
using HRM.Domain.Models.Entity.CompanyModule;

namespace HRM.Domain.Models.Entity.EmployeeModule
{
    public class BankInformation : Base
    {
        public int UserId { get; set; }
        public Users? User { get; set; }
        public int CompanyId { get; set; }
        public Company? Company { get; set; }
        public required string BankName { get; set; }
        public required string BranchName { get; set; }
        public string? AccountNumber { get; set; }
    }
}

