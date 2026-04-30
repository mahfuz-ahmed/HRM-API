using HRM.Domain.Models.Entity.Common;
using HRM.Domain.Models.Entity.AttendanceModule;
using HRM.Domain.Models.Entity.CompanyModule;
using HRM.Domain.Models.Entity.EmployeeModule;
using HRM.Domain.Models.Entity.LeaveModule;
using HRM.Domain.Models.Entity.PayrollModule;
using HRM.Domain.Models.Entity.SaaSModule;
using HRM.Domain.Models.Entity.ATSModule;
using HRM.Domain.Models.Entity.PerformanceModule;
using HRM.Domain.Models.Entity.WorkflowModule;
using HRM.Domain;

namespace HRM.Application
{
    public interface IBankInformationRepository
    {
        Task<BankInformation> AddBankInformationAsync(BankInformation bankInformation);
        Task<BankInformation> UpdateBankInformationAsync(int bankInformationId, BankInformation bankInformation);
        Task<bool> DeleteBankInformationAsync(int bankInformationId);
        Task<BankInformation> BankInformationGetDataAsync(int Id);
        Task<List<BankInformation>> GetBankInformationByName(string name);
        Task<IEnumerable<BankInformation>> BankInformationGetAllDataAsync();
    }
}

