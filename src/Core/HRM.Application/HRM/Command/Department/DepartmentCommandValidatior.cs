using FluentValidation;

namespace HRM.Application.HRM.Command.Department
{
    public class AddDepartmentCommandValidator: AbstractValidator<AddDepartmentCommand>
    {
        public AddDepartmentCommandValidator()
        {
            RuleFor(x => x.department).NotNull();

            RuleFor(x => x.department.DepartmentName)
                .NotEmpty().WithMessage("Department name is required")
                .MaximumLength(100);

            RuleFor(x => x.department.DepartmentCode)
                .NotEmpty().WithMessage("Department code is required")
                .MaximumLength(20);

            RuleFor(x => x.department.CompanyId)
                .GreaterThan(0).WithMessage("CompanyId is required");

            // Security: should NOT come from frontend

            //RuleFor(x => x.department.TenantId)
            //    .Empty().WithMessage("TenantId should not be provided");

            //RuleFor(x => x.department.Id)
            //    .Equal(0).WithMessage("Id must be 0 for create");
        }
    }

    public class UpdateDepartmentCommandValidator: AbstractValidator<UpdateDepartmentCommand>
    {
        public UpdateDepartmentCommandValidator()
        {
            RuleFor(x => x.DepartmentId)
                .GreaterThan(0).WithMessage("Invalid DepartmentId");

            RuleFor(x => x.department).NotNull();

            RuleFor(x => x.department.DepartmentName)
                .NotEmpty().WithMessage("Department name is required")
                .MaximumLength(100);

            RuleFor(x => x.department.DepartmentCode)
                .NotEmpty().WithMessage("Department code is required")
                .MaximumLength(20);

            RuleFor(x => x.department.CompanyId)
                .GreaterThan(0).WithMessage("CompanyId is required");

            // prevent frontend override
            //RuleFor(x => x.department.TenantId)
            //    .Empty().WithMessage("TenantId should not be provided");
        }
    }

    public class DeleteDepartmentCommandValidator: AbstractValidator<DeleteDepartmentCommand>
    {
        public DeleteDepartmentCommandValidator()
        {
            RuleFor(x => x.DepartmentId)
                .GreaterThan(0)
                .WithMessage("Invalid DepartmentId");
        }
    }
}