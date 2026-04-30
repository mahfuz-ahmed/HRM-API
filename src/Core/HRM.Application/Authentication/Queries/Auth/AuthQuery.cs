using MediatR;

namespace HRM.Application
{
    public record SignInQuery(string email, string password) : IRequest<QueryUserDto>;
}

