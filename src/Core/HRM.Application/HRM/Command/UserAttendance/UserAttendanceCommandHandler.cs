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


namespace HRM.Application
{
    public class AddUserAttendanceCommandHandler : IRequestHandler<AddUserAttendanceCommand, ErrorOr<UserAttendance>>
    {
        private readonly IUserAttendanceRepository _userAttendanceRepository;

        public AddUserAttendanceCommandHandler(IUserAttendanceRepository employeeAttendanceRepository)
        {
            _userAttendanceRepository = employeeAttendanceRepository;
        }

        public async Task<ErrorOr<UserAttendance>> Handle(AddUserAttendanceCommand command, CancellationToken cancellationToken)
        {

            var addedUserAttendance = await _userAttendanceRepository.AddUserAttendanceAsync(command.userAttendance);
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

