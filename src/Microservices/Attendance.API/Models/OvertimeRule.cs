using System;

namespace Attendance.API.Models
{
    public class OvertimeRule : BaseEntity
    {
        public required string Name { get; set; }
        public decimal MinimumMinutes { get; set; }
        public decimal Multiplier { get; set; } // e.g., 1.5x regular pay
        public bool IsActive { get; set; }
    }
}

