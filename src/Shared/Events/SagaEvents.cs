using System;

namespace Shared.Events
{
    // Events
    public record EmployeeCreated(Guid CorrelationId, int EmployeeId, string FirstName, string LastName, string Email, Guid TenantId);
    public record PayrollConfigured(Guid CorrelationId, int EmployeeId);
    public record AttendanceConfigured(Guid CorrelationId, int EmployeeId);
    
    // Commands (for orchestration)
    public record SetupPayrollCommand(Guid CorrelationId, int EmployeeId);
    public record SetupAttendanceCommand(Guid CorrelationId, int EmployeeId);
    
    // Commands (for compensation)
    public record RollbackEmployee(Guid CorrelationId, int EmployeeId, string Reason);
    public record RollbackPayroll(Guid CorrelationId, int EmployeeId);
}

