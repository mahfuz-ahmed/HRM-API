using HRM.Domain.Models.Entity.CompanyModule;
using ErrorOr;
using MediatR;

namespace HRM.Application
{
    public record AddDesignationCommand(Designation designation) : IRequest<ErrorOr<Designation>>;
    public record UpdateDesignationCommand(int DesignationId, Designation designation) : IRequest<ErrorOr<Designation>>;
    public record DeleteDesignationCommand(int DesignationId) : IRequest<ErrorOr<bool>>;
}

