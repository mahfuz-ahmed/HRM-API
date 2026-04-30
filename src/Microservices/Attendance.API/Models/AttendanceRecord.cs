using System;

namespace Attendance.API.Models
{
    public class AttendanceRecord : BaseEntity
    {
        public int EmployeeId { get; set; }
        public EmployeeDetails Employee { get; set; } = null!;
        public DateTime Date { get; set; }
        public TimeSpan? ClockInTime { get; set; }
        public TimeSpan? ClockOutTime { get; set; }
        
        public bool IsManual { get; set; }
        public bool IsBiometric { get; set; }
        
        public decimal TotalHours { get; set; }
        public decimal OvertimeHours { get; set; }
        public int LateMinutes { get; set; }
        public AttendanceStatus Status { get; set; }
    }

    public enum AttendanceStatus
    {
        Present,
        Absent,
        HalfDay,
        Late,
        OnLeave
    }
}

