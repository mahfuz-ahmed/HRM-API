using System;

namespace Attendance.API.Models
{
    public class Shift : BaseEntity
    {
        public required string Name { get; set; } // e.g. "Morning Shift", "Night Shift"
        public TimeSpan StartTime { get; set; }
        public TimeSpan EndTime { get; set; }
        public int GracePeriodMinutes { get; set; } // Allowed late arrival time
        public int HalfDayMinutes { get; set; } // Minutes before marked as half day
        public bool IsActive { get; set; }
    }
}

