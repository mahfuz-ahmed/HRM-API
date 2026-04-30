using System;

namespace Attendance.API.Models
{
    public class BiometricLog : BaseEntity
    {
        public required string DeviceId { get; set; }
        public required string EmployeeBiometricId { get; set; }
        public DateTime Timestamp { get; set; }
        public bool IsProcessed { get; set; } // indicates if this log has been converted to an AttendanceRecord
    }
}

