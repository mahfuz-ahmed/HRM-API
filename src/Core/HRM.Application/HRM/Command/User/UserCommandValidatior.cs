using FluentValidation;

namespace HRM.Application
{
    public class AddUSerCommandValidator : AbstractValidator<AddUserCommand>
    {
        public AddUSerCommandValidator()
        {
            RuleFor(x => x.user.userDetails.DepartmentId).NotEmpty().WithMessage("DocumentID is required");
            RuleFor(x => x.user.userDetails.DesignationId).NotEmpty().WithMessage("DesignationId is required");
            RuleFor(x => x.user.Email).NotEmpty().WithMessage("Email is required");
            RuleFor(x => x.user.FullName).NotEmpty().WithMessage("FullName is required");
        }
    }
}

