using MediatR;

namespace HRM.Application
{
    public record SignUpCommand(CommandCompanyDto signUpDto) : IRequest<CommandCompanyDto>;
}

