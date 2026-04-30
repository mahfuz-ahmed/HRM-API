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


using FluentValidation;

namespace HRM.Application
{
    public class GetEmployeeByIdQueryValidator : AbstractValidator<UserGetDataQuery>
    {
        public GetEmployeeByIdQueryValidator()
        {
            RuleFor(item => item.Id).Must(value => (value is int intValue && intValue > 0))
                    .WithMessage("Id must be greater then zero")
                    .NotEmpty().WithMessage("Id cannot be empty.");
        }
    }
}

