using HRM.Application.IRepository.Authentication;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HRM.API.Controllers.ESS
{
    [ApiController]
    [Route("api/v1/[controller]")]
    [Authorize]
    public class ESSController : ControllerBase
    {
        private readonly IMediator _mediator;
        private readonly ITokenUser _tokenUser;

        public ESSController(IMediator mediator, ITokenUser tokenUser)
        {
            _mediator = mediator;
            _tokenUser = tokenUser;
        }

        [HttpGet("DashboardSummary")]
        public async Task<IActionResult> GetMyDashboard()
        {
            var UserId = _tokenUser.GetUserId();
            var CompanyId = _tokenUser.GetUserCompanyId();

            // Here we would typically dispatch a Query like GetESSDashboardQuery(UserId, CompanyId)
            // returning aggregated data: upcoming holidays, pending leaves, recent payslips.
            
            var summary = new
            {
                EmployeeId = UserId,
                CompanyId = CompanyId,
                Message = "Welcome to the Employee Self Service Dashboard."
            };

            return Ok(summary);
        }

        // Additional endpoints would be routed here like:
        // [HttpGet("MyLeaves")]
        // [HttpGet("MyPayslips")]
        // [HttpGet("MyAttendance")]
    }
}

