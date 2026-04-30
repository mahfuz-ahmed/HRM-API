
using HRM.Application.ATS.Commands;
using HRM.Domain.Models.Entity.ATSModule;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HRM.API.Controllers.ATS
{
    [ApiController]
    [Route("api/v1/[controller]")]
    [Authorize] // Enforcing tenant isolation via JWT middleware
    public class RecruitmentController : ControllerBase
    {
        private readonly IMediator _mediator;

        public RecruitmentController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpPost("JobPosting")]
        public async Task<IActionResult> CreateJobPosting([FromBody] JobPosting jobPosting)
        {
            var command = new CreateJobPostingCommand(jobPosting);
            var result = await _mediator.Send(command);

            return result.Match<IActionResult>(
                posting => Ok(posting),
                errors => BadRequest(errors)
            );
        }

        [HttpPost("Apply")]
        [AllowAnonymous] // Candidates might not have accounts
        public async Task<IActionResult> ApplyForJob([FromBody] Candidate candidate)
        {
            // Note: Since AllowAnonymous is used, the TenantId must be passed in the request body 
            // or inferred from a specialized Company slug/URL in a real scenario.
            var command = new ApplyForJobCommand(candidate);
            var result = await _mediator.Send(command);

            return result.Match<IActionResult>(
                applied => Ok(applied),
                errors => BadRequest(errors)
            );
        }
    }
}

