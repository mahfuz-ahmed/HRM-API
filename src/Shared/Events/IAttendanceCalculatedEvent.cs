using System;

namespace Shared.Events
{
    public interface IAttendanceCalculatedEvent
    {
        int EmployeeId { get; }
        DateTime Date { get; }
        decimal TotalHours { get; }
        decimal OvertimeHours { get; }
        int LateMinutes { get; }
        Guid TenantId { get; }
        bool IsHalfDay { get; }
        bool IsAbsent { get; }
    }
}

