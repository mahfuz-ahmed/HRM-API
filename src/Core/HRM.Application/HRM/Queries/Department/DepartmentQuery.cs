using HRM.Domain.Models.Entity.CompanyModule;
using ErrorOr;
using MediatR;

namespace HRM.Application
{
    public record DepartmentGetDataQuery(int Id) : IRequest<ErrorOr<Department>>;
    public record DepartmentGetDataByCompanyIdQuery(int CompanyId) : IRequest<ErrorOr<IEnumerable<Department>>>;
    public record DepartmentGetAllDataQuery() : IRequest<ErrorOr<IEnumerable<Department>>>;
}

