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
    public interface IHolidaysRepository
    {
        Task<Holidays> AddHolidaysAsync(Holidays holidays);
        Task<Holidays> UpdateHolidaysAsync(int holidaysId, Holidays holodays);
        Task<bool> DeleteHolidaysAsync(int holidaysId);
        Task<List<Holidays>> GetHolidaysByName(string name);
        Task<Holidays> HolidaysGetDataAsync(int Id);
        Task<IEnumerable<Holidays>> HolidaysGetAllDataAsync();
    }
}

