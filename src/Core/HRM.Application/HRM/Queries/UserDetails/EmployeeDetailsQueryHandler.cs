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
using HRM.Application.Common.Exceptions;
using HRM.Domain;
using MediatR;

namespace HRM.Application
{
    public class UserDetailsGetDataQueryHandler : IRequestHandler<UserDetailsGetDataQuery, ErrorOr<UserDetails>>
    {
        public readonly IUserDetailsRepository _userDetailsRepository;

        public UserDetailsGetDataQueryHandler(IUserDetailsRepository userDetailsRepository)
        {
            _userDetailsRepository = userDetailsRepository;
        }
        public async Task<ErrorOr<UserDetails>> Handle(UserDetailsGetDataQuery query, CancellationToken cancellationToken)
        {
            return await _userDetailsRepository.UserDetailsGetDataAsync(query.Id);
        }
    }
    public class UserDetailsGetAllDataQueryHandler : IRequestHandler<UserDetailsGetAllDataQuery, ErrorOr<IEnumerable<UserDetails>>>
    {
        public readonly IUserDetailsRepository _userDetailsRepository;

        public UserDetailsGetAllDataQueryHandler(IUserDetailsRepository userDetailsRepository)
        {
            _userDetailsRepository = userDetailsRepository;
        }

        public async Task<ErrorOr<IEnumerable<UserDetails>>> Handle(UserDetailsGetAllDataQuery query, CancellationToken cancellationToken)
        {
            var userDetails = await _userDetailsRepository.UserDetailsGetAllDataAsync();

            if (!userDetails.Any())
            {
                throw new NotFoundException("UserDetails not found");
            }

            return ErrorOrFactory.From(userDetails);
        }
    }
}

