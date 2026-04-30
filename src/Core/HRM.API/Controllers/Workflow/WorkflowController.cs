using HRM.Application.Workflow.Commands;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HRM.API.Controllers.Workflow
{
    [ApiController]
    [Route("api/v1/[controller]")]
    [Authorize]
    public class WorkflowController : ControllerBase
    {
        private readonly IMediator _mediator;

        public WorkflowController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpPost("Start")]
        public async Task<IActionResult> StartWorkflow([FromBody] StartWorkflowRequest request)
        {
            var command = new StartWorkflowCommand(
                request.TemplateName, 
                request.TargetEntityType, 
                request.TargetEntityId, 
                request.RequesterId);
                
            var result = await _mediator.Send(command);

            return result.Match<IActionResult>(
                instance => Ok(instance),
                errors => BadRequest(errors)
            );
        }
    }

    public class StartWorkflowRequest
    {
        public required string TemplateName { get; set; }
        public required string TargetEntityType { get; set; }
        public int TargetEntityId { get; set; }
        public int RequesterId { get; set; }
    }
}

