using HRM.Domain.Models.Entity.CompanyModule;
using HRM.Domain.Models.Entity.EmployeeModule;
using HRM.Domain.Models.Entity.Common;

namespace HRM.Domain.Models.Entity.AttendanceModule
{
    public class UserAttendance: Base
    {
        public int CompanyId { get; set; }
        public Company? Company { get; set; }
        public int UserId { get; set; }
        public Users? User { get; set; }
        public int AttendanceStatusId { get; set; }
        public AttendanceStatus? AttendanceStatus { get; set; }
        public DateTime AttendanceDate { get; set; }
        public DateTime? CheckIn { get; set; }
        public DateTime? CheckOut { get; set; }        
        public int Late { get; set; }
        public int ProductionHours { get; set; }
        public bool IsAdmin { get; set; }
    }
}

