using HRM.Domain.Models.Entity.LeaveModule;
using HRM.Application.LeaveManagement.Commands;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HRM.API.Controllers.LeaveManagement
{
    [ApiController]
    [Route("api/v1/[controller]")]
    [Authorize]
    public class LeaveManagementController : ControllerBase
    {
        private readonly IMediator _mediator;

        public LeaveManagementController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpPost("Policies")]
        public async Task<IActionResult> CreateLeavePolicy([FromBody] LeavePolicy policy)
        {
            var command = new CreateLeavePolicyCommand(policy);
            var result = await _mediator.Send(command);

            return result.Match<IActionResult>(
                created => Ok(created),
                errors => BadRequest(errors)
            );
        }
    }
}

