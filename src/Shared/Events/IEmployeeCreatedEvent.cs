using System;

namespace Shared.Events
{
    public interface IEmployeeCreatedEvent
    {
        int EmployeeId { get; }
        string FirstName { get; }
        string LastName { get; }
        string Email { get; }
        int DefaultShiftId { get; }
        Guid TenantId { get; }
    }
}

