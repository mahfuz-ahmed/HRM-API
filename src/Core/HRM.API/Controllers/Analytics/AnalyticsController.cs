using HRM.Application.IRepository.Authentication;
using HRM.Infrastructure;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace HRM.API.Controllers.Analytics
{
    [ApiController]
    [Route("api/v1/[controller]")]
    [Authorize]
    public class AnalyticsController : ControllerBase
    {
        private readonly AppDbContext _context;
        private readonly ITokenUser _tokenUser;

        public AnalyticsController(AppDbContext context, ITokenUser tokenUser)
        {
            _context = context;
            _tokenUser = tokenUser;
        }

        [HttpGet("DashboardStats")]
        public async Task<IActionResult> GetDashboardStats()
        {
            var companyIdString = _tokenUser.GetUserCompanyId();
            if (!int.TryParse(companyIdString, out int CompanyId))
            {
                // Fallback or Handle invalid tenant parsing
            }

            // Headcount & Attrition logic could be very complex, but here we do base counts
            var totalEmployees = await _context.UserDetails.CountAsync();
            var totalDepartments = await _context.Department.CountAsync();
            var totalPendingLeaves = await _context.Leave
                .Include(l => l.Status)
                .CountAsync(l => l.Status != null && l.Status.Status == "Pending"); // Dummy status comparison fixed
            
            // Note: In an event-driven microservice system, some analytics might be cached 
            // in Redis or derived from Elasticsearch instead of running COUNT(*) directly.

            var stats = new
            {
                TotalEmployees = totalEmployees,
                TotalDepartments = totalDepartments,
                PendingLeavesToApprove = totalPendingLeaves,
                RecentHires = 5, // Mock data for now
                CurrentMonthPayroll = 1250000 // Mock data
            };

            return Ok(stats);
        }
    }
}

