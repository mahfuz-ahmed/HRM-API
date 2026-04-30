using HRM.Domain.Models.Entity.Common;
using HRM.Domain.Models.Entity.AttendanceModule;
using HRM.Domain.Models.Entity.EmployeeModule;
using HRM.Domain.Models.Entity.LeaveModule;
using HRM.Domain.Models.Entity.PayrollModule;
using HRM.Domain.Models.Entity.SaaSModule;
using HRM.Domain.Models.Entity.ATSModule;
using HRM.Domain.Models.Entity.PerformanceModule;
using HRM.Domain.Models.Entity.WorkflowModule;
using HRM.Application;
using HRM.Domain.Models.Entity.CompanyModule;
using Microsoft.EntityFrameworkCore;


namespace HRM.Infrastructure
{
    public class HolidaysRepository(AppDbContext dbContext): IHolidaysRepository
    {
        public async Task<Holidays> AddHolidaysAsync(Holidays holodays)
        {
            dbContext.Holidays.Add(holodays);
            await dbContext.SaveChangesAsync();
            return holodays;
        }

        public async Task<Holidays> UpdateHolidaysAsync(int Id, Holidays holidays)
        {
            var updateHolidays = await dbContext.Holidays.FirstOrDefaultAsync(x => x.Id == Id);
            if (updateHolidays is not null)
            {
                updateHolidays.Title = holidays.Title;
                updateHolidays.Date = holidays.Date;
                updateHolidays.HolidayName = holidays.HolidayName;
                updateHolidays.Description = holidays.Description;
                updateHolidays.IsActive = holidays.IsActive;
                updateHolidays.CreatedBy = holidays.CreatedBy;
                updateHolidays.CreatedAt = holidays.CreatedAt;
                updateHolidays.CreatedBy = holidays.CreatedBy;
                updateHolidays.UpdatedAt = holidays.UpdatedAt;
                await dbContext.SaveChangesAsync();
                return updateHolidays;
            }
            return holidays;
        }

        public async Task<bool> DeleteHolidaysAsync(int Id)
        {
            var deleteHolidays = await dbContext.Holidays.FirstOrDefaultAsync(x => x.Id == Id);

            if (deleteHolidays is not null)
            {
                dbContext.Holidays.Remove(deleteHolidays);
                return await dbContext.SaveChangesAsync() > 0;
            }
            return false;
        }

        public async Task<Holidays> HolidaysGetDataAsync(int Id)
        {
            return await dbContext.Holidays.FirstOrDefaultAsync(x => x.Id == Id);
        }

        public async Task<IEnumerable<Holidays>> HolidaysGetAllDataAsync()
        {
            return await dbContext.Holidays.ToListAsync();
        }

        public async Task<List<Holidays>> GetHolidaysByName(string name)
        {
            return await dbContext.Holidays.Where(x => x.HolidayName == name).ToListAsync();
        }
    }
}

