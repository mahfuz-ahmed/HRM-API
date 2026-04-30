using MassTransit;
using Shared.Events;
using System;

namespace Shared.Saga
{
    public class OnboardingSaga : MassTransitStateMachine<OnboardingSagaState>
    {
        public OnboardingSaga()
        {
            InstanceState(x => x.CurrentState);

            Event(() => EmployeeCreated, x => x.CorrelateById(context => context.Message.CorrelationId));
            Event(() => PayrollConfigured, x => x.CorrelateById(context => context.Message.CorrelationId));
            Event(() => AttendanceConfigured, x => x.CorrelateById(context => context.Message.CorrelationId));
            
            // Fault Events (Compensation triggers)
            Event(() => PayrollFailed, x => x.CorrelateById(context => context.Message.Message.CorrelationId));

            Initially(
                When(EmployeeCreated)
                    .Then(context =>
                    {
                        context.Saga.EmployeeId = context.Message.EmployeeId;
                        context.Saga.FirstName = context.Message.FirstName;
                        context.Saga.LastName = context.Message.LastName;
                        context.Saga.Email = context.Message.Email;
                        context.Saga.TenantId = context.Message.TenantId;
                        context.Saga.CreatedDateTime = DateTime.UtcNow;
                    })
                    .TransitionTo(WaitingForPayroll)
                    .Publish(context => new SetupPayrollCommand(context.Saga.CorrelationId, context.Saga.EmployeeId))
            );

            During(WaitingForPayroll,
                When(PayrollConfigured)
                    .TransitionTo(WaitingForAttendance)
                    .Publish(context => new SetupAttendanceCommand(context.Saga.CorrelationId, context.Saga.EmployeeId)),
                
                When(PayrollFailed)
                    .Then(context => { /* Log failure */ })
                    .Publish(context => new RollbackEmployee(context.Saga.CorrelationId, context.Saga.EmployeeId, "Payroll Setup Failed"))
                    .TransitionTo(Failed)
            );

            During(WaitingForAttendance,
                When(AttendanceConfigured)
                    .TransitionTo(Completed)
                    .Then(context => Console.WriteLine($"Onboarding Completed for {context.Saga.EmployeeId}"))
            );
        }

        // States
        public State WaitingForPayroll { get; private set; } = null!;
        public State WaitingForAttendance { get; private set; } = null!;
        public State Completed { get; private set; } = null!;
        public State Failed { get; private set; } = null!;

        // Events
        public Event<EmployeeCreated> EmployeeCreated { get; private set; } = null!;
        public Event<PayrollConfigured> PayrollConfigured { get; private set; } = null!;
        public Event<AttendanceConfigured> AttendanceConfigured { get; private set; } = null!;
        
        public Event<Fault<SetupPayrollCommand>> PayrollFailed { get; private set; } = null!;
    }

    // Helper Commands for Saga
    public record SetupPayrollCommand(Guid CorrelationId, int EmployeeId);
    public record SetupAttendanceCommand(Guid CorrelationId, int EmployeeId);
}
