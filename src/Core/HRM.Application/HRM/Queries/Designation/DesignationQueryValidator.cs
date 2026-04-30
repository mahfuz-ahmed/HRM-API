using FluentValidation;

namespace HRM.Application.HRM.Query.Designation
{
    public class DesignationGetDataQueryValidator: AbstractValidator<DesignationGetDataQuery>
    {
        public DesignationGetDataQueryValidator()
        {
            RuleFor(x => x.Id)
                .GreaterThan(0)
                .WithMessage("Invalid Designation Id");
        }
    }

    public class DesignationGetDataByCompanyIdQueryValidator: AbstractValidator<DesignationGetDataByCompanyIdQuery>
    {
        public DesignationGetDataByCompanyIdQueryValidator()
        {
            RuleFor(x => x.CompanyId)
                .GreaterThan(0)
                .WithMessage("Invalid Company Id");
        }
    }

    public class DesignationGetAllDataQueryValidator: AbstractValidator<DesignationGetAllDataQuery>
    {
        public DesignationGetAllDataQueryValidator()
        {
            // No validation needed (but keep class for consistency)
        }
    }
}