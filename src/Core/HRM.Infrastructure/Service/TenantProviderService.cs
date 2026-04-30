using HRM.Application.Common.Interfaces;
using Microsoft.AspNetCore.Http;
using System.Security.Claims;

namespace HRM.Infrastructure.Service
{
    public class TenantProviderService : ITenantProvider
    {
        private readonly IHttpContextAccessor _httpContextAccessor;

        public TenantProviderService(IHttpContextAccessor httpContextAccessor)
        {
            _httpContextAccessor = httpContextAccessor;
        }

        private ClaimsPrincipal? User => _httpContextAccessor.HttpContext?.User;

        private string? TryGetClaim(string type)
        {
            return User?.FindFirst(type)?.Value;
        }

        public bool IsAuthenticated =>
            User?.Identity?.IsAuthenticated ?? false;

        public Guid TenantId
        {
            get
            {
                var claim = TryGetClaim("TenantId");
                return Guid.TryParse(claim, out var id) ? id : Guid.Empty;
            }
        }

        public int CompanyId
        {
            get
            {
                var claim = TryGetClaim("CompanyId");
                return int.TryParse(claim, out var id) ? id : 0;
            }
        }

        public int UserId
        {
            get
            {
                var claim = TryGetClaim(ClaimTypes.NameIdentifier);
                return int.TryParse(claim, out var id) ? id : 0;
            }
        }

        public string? Email => TryGetClaim(ClaimTypes.Email);

        public string? Role => TryGetClaim("role");
    }
}