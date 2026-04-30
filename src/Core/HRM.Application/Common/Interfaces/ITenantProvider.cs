
namespace HRM.Application.Common.Interfaces
{
    public interface ITenantProvider
    {
        Guid TenantId { get; }
        int CompanyId { get; }
        int UserId {  get; }
    }
}

