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
    public class EducationHistoryRepository(AppDbContext dbContext) : IEducationHistoryRepository
    {
        public async Task<EducationHistory> AddEducationHistoryAsync(EducationHistory educationHistory)
        {
            dbContext.EducationHistory.Add(educationHistory);
            await dbContext.SaveChangesAsync();
            return educationHistory;
        }

        public async Task<EducationHistory> UpdateEducationHistoryAsync(int Id, EducationHistory educationHistory)
        {
            var updateEducationHistory = await dbContext.EducationHistory.FirstOrDefaultAsync(x => x.Id == Id);

            if (updateEducationHistory is not null)
            {
                updateEducationHistory.UserId = educationHistory.UserId;
                updateEducationHistory.Institute = educationHistory.Institute;
                updateEducationHistory.Subject = educationHistory.Subject;
                updateEducationHistory.PassingYear = educationHistory.PassingYear;
                updateEducationHistory.CreatedBy = educationHistory.CreatedBy;
                updateEducationHistory.CreatedAt = educationHistory.CreatedAt;
                updateEducationHistory.UpdatedBy = educationHistory.UpdatedBy;
                updateEducationHistory.UpdatedAt = educationHistory.UpdatedAt;
                await dbContext.SaveChangesAsync();
                return updateEducationHistory;
            }
            return educationHistory;
        }

        public async Task<bool> DeleteEducationHistoryAsync(int Id)
        {
            var deleteEducationHistory = await dbContext.EducationHistory.FirstOrDefaultAsync(x => x.Id == Id);

            if (deleteEducationHistory is not null)
            {
                dbContext.EducationHistory.Remove(deleteEducationHistory);
                return await dbContext.SaveChangesAsync() > 0;
            }
            return false;
        }

        public async Task<EducationHistory> EducationHistoryGetDataAsync(int Id)
        {
            return await dbContext.EducationHistory.FirstOrDefaultAsync(x => x.Id == Id);
        }

        public async Task<IEnumerable<EducationHistory>> EducationHistoryGetAllDataAsync()
        {
            return await dbContext.EducationHistory.ToListAsync();
        }

        public async Task<List<EducationHistory>> GetEducationHistoryByName(string name)
        {
            return await dbContext.EducationHistory.Where(x => x.Institute == name).ToListAsync();
        }
    }
}

