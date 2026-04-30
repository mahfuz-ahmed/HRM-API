using HRM.Infrastructure;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace HRM.API.Controllers.SuperAdmin
{
    [ApiController]
    [Route("api/v1/[controller]")]
    // [Authorize(Roles = "SuperAdmin")] // In a real app we restrict to global Super Admins
    public class SuperAdminController : ControllerBase
    {
        private readonly AppDbContext _context;

        public SuperAdminController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet("Tenants/Overview")]
        public async Task<IActionResult> GetTenantsOverview()
        {
            // By ignoring Query Filters, the Super Admin can see ALL companies/tenants across the SaaS platform
            var tenants = await _context.Company
                .IgnoreQueryFilters()
                .Select(c => new
                {
                    CompanyId = c.Id,
                    CompanyName = c.Name,
                    Status = "Active",
                    JoinDate = c.CreatedAt
                })
                .ToListAsync();

            return Ok(tenants);
        }

        [HttpGet("Billing/GlobalSubscriptions")]
        public async Task<IActionResult> GetGlobalSubscriptions()
        {
            var subscriptions = await _context.Subscriptions
                .IgnoreQueryFilters()
                .Include(s => s.Company)
                .Include(s => s.Plan)
                .Where(s => !s.IsCanceled)
                .Select(s => new
                {
                    SubscriptionId = s.Id,
                    CompanyName = s.Company.Name,
                    PlanName = s.Plan.Name,
                    MonthlyRevenue = s.Plan.MonthlyPrice,
                    LastPaymentStatus = s.LastPaymentStatus,
                    EndDate = s.EndDate
                })
                .ToListAsync();

            return Ok(subscriptions);
        }
    }
}

