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
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRM.Application
{
    public class GetHolidaysByIdQueryValidator : AbstractValidator<HolidaysGetDataQuery>
    {
        public GetHolidaysByIdQueryValidator()
        {
            RuleFor(item => item.Id).Must(value => (value is int intValue && intValue > 0))
                    .WithMessage("Id must be greater then zero")
                    .NotEmpty().WithMessage("Id cannot be empty.");
        }
    }
}

