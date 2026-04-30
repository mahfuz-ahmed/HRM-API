using HRM.Domain.Models.Entity.Common;
using HRM.Domain.Models.Entity.AttendanceModule;
using HRM.Domain.Models.Entity.LeaveModule;
using HRM.Domain.Models.Entity.SaaSModule;
using HRM.Domain.Models.Entity.ATSModule;
using HRM.Domain.Models.Entity.PerformanceModule;
using HRM.Domain.Models.Entity.WorkflowModule;
using HRM.Application;
using HRM.Domain.Models.Entity.PayrollModule;
using HRM.Domain.Models.Entity.CompanyModule;
using HRM.Domain.Models.Entity.EmployeeModule;
using Microsoft.EntityFrameworkCore;


namespace HRM.Infrastructure
{
    public class PaySlipRepository(AppDbContext dbContext) : IPaySlipRepository
    {
        public async Task<PaySlip> AddPaySlipAsync(PaySlip paySlip)
        {
            dbContext.PaySlip.Add(paySlip);
            await dbContext.SaveChangesAsync();
            return paySlip;
        }

        public async Task<PaySlip> UpdatePaySlipAsync(int Id, PaySlip paySlip)
        {
            var updatePaySlip = await dbContext.PaySlip.FirstOrDefaultAsync(x => x.Id == Id);
            if (updatePaySlip is not null)
            {
                updatePaySlip.UserId = paySlip.UserId;
                updatePaySlip.BasicSalary = paySlip.BasicSalary;
                updatePaySlip.HousingAllowance = paySlip.HousingAllowance;
                updatePaySlip.TransportAllowance = paySlip.TransportAllowance;
                updatePaySlip.OtherAllowances = paySlip.OtherAllowances;
                updatePaySlip.TotalSalary = paySlip.TotalSalary;
                updatePaySlip.IsActive = paySlip.IsActive;
                updatePaySlip.CreatedBy = paySlip.CreatedBy;
                updatePaySlip.CreatedAt = paySlip.CreatedAt;
                updatePaySlip.UpdatedBy = paySlip.UpdatedBy;
                updatePaySlip.UpdatedAt = paySlip.UpdatedAt;
                await dbContext.SaveChangesAsync();
                return updatePaySlip;
            }
            return paySlip;
        }

        public async Task<bool> DeletePaySlipAsync(int Id)
        {
            var deletePaySlip = await dbContext.PaySlip.FirstOrDefaultAsync(x => x.Id == Id);

            if (deletePaySlip is not null)
            {
                dbContext.PaySlip.Remove(deletePaySlip);
                return await dbContext.SaveChangesAsync() > 0;
            }
            return false;
        }

        public async Task<PaySlip> PaySlipGetDataAsync(int Id)
        {
            return await dbContext.PaySlip.FirstOrDefaultAsync(x => x.Id == Id);
        }

        public async Task<IEnumerable<PaySlip>> PaySlipGetAllDataAsync()
        {
            return await dbContext.PaySlip.ToListAsync();
        }

        //public async Task<List<PaySlip>> GetPaySlipByName(string name)
        //{
        //    return await dbContext.PaySlip.Where(x => x.HolidayName == name).ToListAsync();
        //}
    }
}

