using FluentValidation;

namespace HRM.Application.HRM.Command.Designation
{
    public class AddDesignationCommandValidator: AbstractValidator<AddDesignationCommand>
    {
        public AddDesignationCommandValidator()
        {
            RuleFor(x => x.designation).NotNull();

            RuleFor(x => x.designation.DesignationName)
                .NotEmpty().WithMessage("Designation name is required")
                .MaximumLength(100);

            RuleFor(x => x.designation.DesignationCode)
                .NotEmpty().WithMessage("Designation code is required")
                .MaximumLength(20);

            RuleFor(x => x.designation.DepartmentId)
                .GreaterThan(0).WithMessage("DepartmentId must be valid");

            RuleFor(x => x.designation.Id)
                .Equal(0).WithMessage("Id must be 0 for create");

            //Security: prevent frontend override

            //RuleFor(x => x.designation.TenantId)
            //    .Empty().WithMessage("TenantId should not be provided");

            //RuleFor(x => x.designation.CompanyId)
            //    .Equal(0).WithMessage("CompanyId should not be provided");
        }
    }

    public class UpdateDesignationCommandValidator: AbstractValidator<UpdateDesignationCommand>
    {
        public UpdateDesignationCommandValidator()
        {
            RuleFor(x => x.DesignationId)
                .GreaterThan(0).WithMessage("Invalid DesignationId");

            RuleFor(x => x.designation).NotNull();

            RuleFor(x => x.designation.DesignationName)
                .NotEmpty().WithMessage("Designation name is required")
                .MaximumLength(100);

            RuleFor(x => x.designation.DesignationCode)
                .NotEmpty().WithMessage("Designation code is required")
                .MaximumLength(20);

            RuleFor(x => x.designation.DepartmentId)
                .GreaterThan(0).WithMessage("DepartmentId must be valid");

            // 🔒 Security
            RuleFor(x => x.designation.TenantId)
                .Empty().WithMessage("TenantId should not be provided");

            RuleFor(x => x.designation.CompanyId)
                .Equal(0).WithMessage("CompanyId should not be provided");
        }
    }

    public class DeleteDesignationCommandValidator: AbstractValidator<DeleteDesignationCommand>
    {
        public DeleteDesignationCommandValidator()
        {
            RuleFor(x => x.DesignationId)
                .GreaterThan(0).WithMessage("Invalid DesignationId");
        }
    }
}