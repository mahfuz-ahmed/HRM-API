using System;

namespace Attendance.API.Models
{
    public class EmployeeDetails : BaseEntity
    {
        // This acts as a Read Model synced from the Core Monolith via RabbitMQ
        public int EmployeeId { get; set; } // Reference to the Core users Id
        public required string FirstName { get; set; }
        public required string LastName { get; set; }
        public required string Email { get; set; }
        public int? CurrentShiftId { get; set; }
        public Shift? CurrentShift { get; set; }
    }
}

