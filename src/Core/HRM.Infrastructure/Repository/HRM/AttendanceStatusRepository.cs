using HRM.Domain.Models.Entity.Common;
using HRM.Domain.Models.Entity.CompanyModule;
using HRM.Domain.Models.Entity.EmployeeModule;
using HRM.Domain.Models.Entity.LeaveModule;
using HRM.Domain.Models.Entity.PayrollModule;
using HRM.Domain.Models.Entity.SaaSModule;
using HRM.Domain.Models.Entity.ATSModule;
using HRM.Domain.Models.Entity.PerformanceModule;
using HRM.Domain.Models.Entity.WorkflowModule;
using HRM.Application;
using HRM.Domain.Models.Entity.AttendanceModule;
using Microsoft.EntityFrameworkCore;


namespace HRM.Infrastructure
{
    public class AttendanceStatusRepository(AppDbContext dbContext) : IAttendanceStatusRepository
    {
        public async Task<AttendanceStatus> AddAttendanceStatusAsync(AttendanceStatus attendanceStatus)
        {
            dbContext.AttendanceStatus.Add(attendanceStatus);
            await dbContext.SaveChangesAsync();
            return attendanceStatus;
        }

        public async Task<AttendanceStatus> UpdateAttendanceStatusAsync(int Id, AttendanceStatus attendanceStatus)
        {
            var updateAttendanceStatus = await dbContext.AttendanceStatus.FirstOrDefaultAsync(x => x.Id == Id);
            if (updateAttendanceStatus is not null)
            {
                updateAttendanceStatus.Status = attendanceStatus.Status;
                updateAttendanceStatus.CreatedBy = attendanceStatus.CreatedBy;
                updateAttendanceStatus.CreatedAt = attendanceStatus.CreatedAt;
                updateAttendanceStatus.UpdatedBy = attendanceStatus.UpdatedBy;
                updateAttendanceStatus.UpdatedAt = attendanceStatus.UpdatedAt;
                await dbContext.SaveChangesAsync();
                return updateAttendanceStatus;
            }
            return attendanceStatus;
        }

        public async Task<bool> DeleteAttendanceStatusAsync(int Id)
        {
            var deleteAttendanceStatus = await dbContext.AttendanceStatus.FirstOrDefaultAsync(x => x.Id == Id);

            if (deleteAttendanceStatus is not null)
            {
                dbContext.AttendanceStatus.Remove(deleteAttendanceStatus);
                return await dbContext.SaveChangesAsync() > 0;
            }
            return false;
        }

        public async Task<AttendanceStatus> AttendanceStatusGetDataAsync(int Id)
        {
            return await dbContext.AttendanceStatus.FirstOrDefaultAsync(x => x.Id == Id);
        }

        public async Task<IEnumerable<AttendanceStatus>> AttendanceStatusGetAllDataAsync()
        {
            return await dbContext.AttendanceStatus.ToListAsync();
        }

        //public async Task<List<AttendanceStatus>> GetHolidaysByName(string name)
        //{
        //    return await dbContext.AttendanceStatus.Where(x => x.HolidayName == name).ToListAsync();
        //}
    }
}

