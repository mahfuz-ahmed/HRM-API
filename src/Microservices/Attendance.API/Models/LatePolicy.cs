using System;

namespace Attendance.API.Models
{
    public class LatePolicy : BaseEntity
    {
        public required string Name { get; set; }
        public int MaxLateMinutesAllowed { get; set; }
        public decimal SalaryDeductionPercentage { get; set; }
        public decimal LeaveDeductionDays { get; set; } 
        // e.g. If late by 30 mins 3 days in a row, deduct 1 leave
    }
}

