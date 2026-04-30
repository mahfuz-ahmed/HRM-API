using FluentValidation;

namespace HRM.Application.HRM.Query.Department
{
    public class DepartmentGetDataQueryValidator
        : AbstractValidator<DepartmentGetDataQuery>
    {
        public DepartmentGetDataQueryValidator()
        {
            RuleFor(x => x.Id)
                .GreaterThan(0)
                .WithMessage("Invalid Department Id");
        }
    }

    public class DepartmentGetDataByCompanyIdQueryValidator
        : AbstractValidator<DepartmentGetDataByCompanyIdQuery>
    {
        public DepartmentGetDataByCompanyIdQueryValidator()
        {
            RuleFor(x => x.CompanyId)
                .GreaterThan(0)
                .WithMessage("Invalid Company Id");
        }
    }

    public class DepartmentGetAllDataQueryValidator
        : AbstractValidator<DepartmentGetAllDataQuery>
    {
        public DepartmentGetAllDataQueryValidator()
        {
            // No validation needed
        }
    }
}