using HRM.Domain.Models.Entity.EmployeeModule;
using ErrorOr;
using MediatR;
using Microsoft.AspNetCore.Http;

namespace HRM.Application
{
    public record AddUserCommand(Users user,IFormFile image, IFormFile signature) : IRequest<ErrorOr<Users>>;
    public record UpdateUserCommand(Users user, IFormFile image, IFormFile signature) : IRequest<ErrorOr<Users>>;
    public record DeleteUserCommand(int UserId) : IRequest<ErrorOr<bool>>;
}

