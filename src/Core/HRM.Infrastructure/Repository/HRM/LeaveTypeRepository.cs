using HRM.Domain.Models.Entity.Common;
using HRM.Domain.Models.Entity.AttendanceModule;
using HRM.Domain.Models.Entity.CompanyModule;
using HRM.Domain.Models.Entity.EmployeeModule;
using HRM.Domain.Models.Entity.PayrollModule;
using HRM.Domain.Models.Entity.SaaSModule;
using HRM.Domain.Models.Entity.ATSModule;
using HRM.Domain.Models.Entity.PerformanceModule;
using HRM.Domain.Models.Entity.WorkflowModule;
using HRM.Application;
using HRM.Domain.Models.Entity.LeaveModule;
using Microsoft.EntityFrameworkCore;


namespace HRM.Infrastructure
{
    public class LeaveTypeRepository(AppDbContext dbContext) : ILeaveTypeRepository
    {
        public async Task<LeaveType> AddLeaveTypeAsync(LeaveType leaveType)
        {
            dbContext.LeaveType.Add(leaveType);
            await dbContext.SaveChangesAsync();
            return leaveType;
        }

        public async Task<LeaveType> UpdateLeaveTypeAsync(int Id, LeaveType leaveType)
        {
            var updateLeaveType = await dbContext.LeaveType.FirstOrDefaultAsync(x => x.Id == Id);
            if (updateLeaveType is not null)
            {
                updateLeaveType.Type = leaveType.Type;
                updateLeaveType.CreatedBy = leaveType.CreatedBy;
                updateLeaveType.CreatedAt = leaveType.CreatedAt;
                updateLeaveType.UpdatedBy = leaveType.UpdatedBy;
                updateLeaveType.UpdatedAt = leaveType.UpdatedAt;
                await dbContext.SaveChangesAsync();
                return updateLeaveType;
            }
            return leaveType;
        }

        public async Task<bool> DeleteLeaveTypeAsync(int Id)
        {
            var deleteLeaveType = await dbContext.LeaveType.FirstOrDefaultAsync(x => x.Id == Id);

            if (deleteLeaveType is not null)
            {
                dbContext.LeaveType.Remove(deleteLeaveType);
                return await dbContext.SaveChangesAsync() > 0;
            }
            return false;
        }

        public async Task<LeaveType> LeaveTypeGetDataAsync(int Id)
        {
            return await dbContext.LeaveType.FirstOrDefaultAsync(x => x.Id == Id);
        }

        public async Task<IEnumerable<LeaveType>> LeaveTypeGetAllDataAsync()
        {
            return await dbContext.LeaveType.ToListAsync();
        }

        //public async Task<List<LeaveType>> GetLeaveTypeByName(string name)
        //{
        //    return await dbContext.LeaveType.Where(x => x.HolidayName == name).ToListAsync();
        //}
    }
}

