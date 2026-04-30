using HRM.Domain.Models.Entity.Common;

namespace HRM.Domain.Models.Entity.AttendanceModule
{
    public class AttendanceBreaks : Base
    {
        public int AttendanceId { get; set; }
        public UserAttendance? UserAttendance { get; set; }
        public DateTime BreakStart { get; set; }
        public DateTime BreakEnd { get; set; }
        public int BreakMinutes { get; set; }
    }
}

