using HRM.Application.Performance.Commands;
using HRM.Domain.Models.Entity.PerformanceModule;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HRM.API.Controllers.Performance
{
    [ApiController]
    [Route("api/v1/[controller]")]
    [Authorize]
    public class PerformanceController : ControllerBase
    {
        private readonly IMediator _mediator;

        public PerformanceController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpPost("Appraisals")]
        public async Task<IActionResult> SubmitAppraisal([FromBody] Appraisal appraisal)
        {
            var command = new SubmitAppraisalCommand(appraisal);
            var result = await _mediator.Send(command);

            return result.Match<IActionResult>(
                created => Ok(created),
                errors => BadRequest(errors)
            );
        }
    }
}

