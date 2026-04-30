using HRM.Domain.Models.Entity.CompanyModule;
using ErrorOr;
using MediatR;

namespace HRM.Application
{
    public record AddDepartmentCommand(Department department) : IRequest<ErrorOr<Department>>;
    public record UpdateDepartmentCommand(int DepartmentId, Department department) : IRequest<ErrorOr<Department>>;
    public record DeleteDepartmentCommand(int DepartmentId) : IRequest<ErrorOr<bool>>;
}

