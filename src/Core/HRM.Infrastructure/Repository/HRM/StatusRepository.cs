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
    public class StatusRepository(AppDbContext dbContext) : IStatusRepository
    {
        public async Task<RequestStatus> AddStatusAsync(RequestStatus status)
        {
            dbContext.Status.Add(status);
            await dbContext.SaveChangesAsync();
            return status;
        }

        public async Task<RequestStatus> UpdateStatusAsync(int Id, RequestStatus status)
        {
            var updateStatus = await dbContext.Status.FirstOrDefaultAsync(x => x.Id == Id);
            if (updateStatus is not null)
            {
                updateStatus.Status = status.Status;
                updateStatus.CreatedBy = status.CreatedBy;
                updateStatus.CreatedAt = status.CreatedAt;
                updateStatus.UpdatedBy = status.UpdatedBy;
                updateStatus.UpdatedAt = status.UpdatedAt;
                await dbContext.SaveChangesAsync();
                return updateStatus;
            }
            return status;
        }

        public async Task<bool> DeleteStatusAsync(int Id)
        {
            var deleteStatus = await dbContext.Status.FirstOrDefaultAsync(x => x.Id == Id);

            if (deleteStatus is not null)
            {
                dbContext.Status.Remove(deleteStatus);
                return await dbContext.SaveChangesAsync() > 0;
            }
            return false;
        }

        public async Task<RequestStatus> StatusGetDataAsync(int Id)
        {
            return await dbContext.Status.FirstOrDefaultAsync(x => x.Id == Id);
        }

        public async Task<IEnumerable<RequestStatus>> StatusGetAllDataAsync()
        {
            return await dbContext.Status.ToListAsync();
        }

        //public async Task<List<Status>> GetHolidaysByName(string name)
        //{
        //    return await dbContext.Status.Where(x => x.HolidayName == name).ToListAsync();
        //}
    }
}

