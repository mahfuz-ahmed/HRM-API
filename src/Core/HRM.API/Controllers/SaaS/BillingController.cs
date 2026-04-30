using HRM.Application.SaaS.Commands;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HRM.API.Controllers.SaaS
{
    [ApiController]
    [Route("api/v1/[controller]")]
    [Authorize]
    public class BillingController : ControllerBase
    {
        private readonly IMediator _mediator;

        public BillingController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpPost("Upgrade")]
        public async Task<IActionResult> UpgradePlan([FromBody] UpgradeRequest request)
        {
            // Note: In real app, CompanyId would be securely fetched via the TenantProvider or ITokenUser
            var command = new UpgradeSubscriptionCommand(request.CompanyId, request.PlanId, request.StripeToken);
            var result = await _mediator.Send(command);

            return result.Match<IActionResult>(
                subscription => Ok(subscription),
                errors => BadRequest(errors)
            );
        }
    }

    public class UpgradeRequest
    {
        public int CompanyId { get; set; }
        public int PlanId { get; set; }
        public required string StripeToken { get; set; }
    }
}

