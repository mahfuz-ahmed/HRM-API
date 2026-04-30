using HRM.Domain.Models.Entity.Common;
using HRM.Domain.Models.Entity.AttendanceModule;
using HRM.Domain.Models.Entity.CompanyModule;
using HRM.Domain.Models.Entity.LeaveModule;
using HRM.Domain.Models.Entity.PayrollModule;
using HRM.Domain.Models.Entity.SaaSModule;
using HRM.Domain.Models.Entity.ATSModule;
using HRM.Domain.Models.Entity.PerformanceModule;
using HRM.Domain.Models.Entity.WorkflowModule;
using HRM.Application;
using HRM.Domain.Models.Entity.EmployeeModule;
using Microsoft.EntityFrameworkCore;

namespace HRM.Infrastructure
{
    public class BankInformationRepository(AppDbContext dbContext) : IBankInformationRepository
    {
        public async Task<BankInformation> AddBankInformationAsync(BankInformation bankInformation)
        {
            dbContext.BankInformation.Add(bankInformation);
            await dbContext.SaveChangesAsync();
            return bankInformation;
        }

        public async Task<BankInformation> UpdateBankInformationAsync(int Id, BankInformation bankInformation)
        {
            var updateBankInformation = await dbContext.BankInformation.FirstOrDefaultAsync(x => x.Id == Id);
            if (updateBankInformation is not null)
            {
                updateBankInformation.UserId = bankInformation.UserId;
                updateBankInformation.BankName = bankInformation.BankName;
                updateBankInformation.AccountNumber = bankInformation.AccountNumber;
                updateBankInformation.BranchName = bankInformation.BranchName;
                updateBankInformation.CreatedBy = bankInformation.CreatedBy;
                updateBankInformation.CreatedAt = bankInformation.CreatedAt;
                updateBankInformation.CreatedBy = bankInformation.CreatedBy;
                updateBankInformation.UpdatedAt = bankInformation.UpdatedAt;
                await dbContext.SaveChangesAsync();
                return updateBankInformation;
            }
            return bankInformation;
        }

        public async Task<bool> DeleteBankInformationAsync(int Id)
        {
            var deleteBankInformation = await dbContext.BankInformation.FirstOrDefaultAsync(x => x.Id == Id);

            if (deleteBankInformation is not null)
            {
                dbContext.BankInformation.Remove(deleteBankInformation);
                return await dbContext.SaveChangesAsync() > 0;
            }
            return false;
        }

        public async Task<BankInformation> BankInformationGetDataAsync(int Id)
        {
            return await dbContext.BankInformation.FirstOrDefaultAsync(x => x.Id == Id);
        }

        public async Task<IEnumerable<BankInformation>> BankInformationGetAllDataAsync()
        {
            return await dbContext.BankInformation.ToListAsync();
        }

        public async Task<List<BankInformation>> GetBankInformationByName(string name)
        {
            return await dbContext.BankInformation.Where(x => x.BranchName == name).ToListAsync();
        }
    }
}

