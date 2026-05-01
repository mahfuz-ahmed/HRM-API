using HRM.Domain.Models.Entity.Common;
using HRM.Domain.Models.Entity.AttendanceModule;
using HRM.Domain.Models.Entity.CompanyModule;
using HRM.Domain.Models.Entity.EmployeeModule;
using HRM.Domain.Models.Entity.LeaveModule;
using HRM.Domain.Models.Entity.PayrollModule;
using HRM.Domain.Models.Entity.SaaSModule;
using HRM.Domain.Models.Entity.ATSModule;
using HRM.Domain.Models.Entity.PerformanceModule;
using HRM.Domain.Models.Entity.WorkflowModule;
using ErrorOr;
using HRM.Domain;
using MediatR;
using MassTransit;
using Shared.Events;


namespace HRM.Application
{
    public class AddUserAttendanceCommandHandler : IRequestHandler<AddUserAttendanceCommand, ErrorOr<UserAttendance>>
    {
        private readonly IUserAttendanceRepository _userAttendanceRepository;
        private readonly IPublishEndpoint _publishEndpoint;

        public AddUserAttendanceCommandHandler(
            IUserAttendanceRepository employeeAttendanceRepository,
            IPublishEndpoint publishEndpoint)
        {
            _userAttendanceRepository = employeeAttendanceRepository;
            _publishEndpoint = publishEndpoint;
        }

        public async Task<ErrorOr<UserAttendance>> Handle(AddUserAttendanceCommand command, CancellationToken cancellationToken)
        {
            var addedUserAttendance = await _userAttendanceRepository.AddUserAttendanceAsync(command.userAttendance);

            if (addedUserAttendance != null)
            {
                var attendance = addedUserAttendance;

                // Publish to Attendance microservice for calculation (TotalHours, OT, LateMinutes)
                await _publishEndpoint.Publish<IAttendanceLoggedEvent>(new
                {
                    EmployeeId  = attendance.UserId,
                    Date        = attendance.AttendanceDate,
                    ClockInTime = attendance.CheckIn?.TimeOfDay,
                    ClockOutTime= attendance.CheckOut?.TimeOfDay,
                    IsManual    = true,
                    TenantId    = attendance.TenantId
                });
            }

            if (addedUserAttendance == null)
            {
                return Error.Failure("Failed to add user attendance");
            }

            return addedUserAttendance;
        }
    }


    public class UpdateUserAttendanceCommandHandler : IRequestHandler<UpdateUserAttendanceCommand, ErrorOr<UserAttendance>>
    {
        private readonly IUserAttendanceRepository _userAttendanceRepository;

        public UpdateUserAttendanceCommandHandler(IUserAttendanceRepository userAttendanceRepository)
        {
            _userAttendanceRepository = userAttendanceRepository;
        }

        public async Task<ErrorOr<UserAttendance>> Handle(UpdateUserAttendanceCommand command, CancellationToken cancellationToken)
        {
            return await _userAttendanceRepository.UpdateUserAttendanceAsync(command.userAttendanceId, command.userAttendance);
        }
    }

    public class DeleteUserAttendanceCommandHandler : IRequestHandler<DeleteUserAttendanceCommand, ErrorOr<bool>>
    {
        private readonly IUserAttendanceRepository _userAttendanceRepository;

        public DeleteUserAttendanceCommandHandler(IUserAttendanceRepository employeeAttendanceRepository)
        {
            _userAttendanceRepository = employeeAttendanceRepository;
        }
        public async Task<ErrorOr<bool>> Handle(DeleteUserAttendanceCommand command, CancellationToken cancellationToken)
        {
            return await _userAttendanceRepository.DeleteUserAttendanceAsync(command.userAttendanceId);
        }
    }
}

