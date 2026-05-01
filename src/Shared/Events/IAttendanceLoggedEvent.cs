using System;

namespace Shared.Events
{
    /// <summary>
    /// Published by the Core HRM monolith when a raw attendance record (check-in/out)
    /// is saved. The Attendance microservice consumes this to calculate TotalHours,
    /// OvertimeHours, LateMinutes etc. and then publishes IAttendanceCalculatedEvent.
    /// </summary>
    public interface IAttendanceLoggedEvent
    {
        int EmployeeId { get; }
        DateTime Date { get; }
        TimeSpan? ClockInTime { get; }
        TimeSpan? ClockOutTime { get; }
        bool IsManual { get; }
        Guid TenantId { get; }
    }
}
