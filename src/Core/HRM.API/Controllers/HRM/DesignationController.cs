using HRM.Domain.Models.Entity.CompanyModule;
using Microsoft.AspNetCore.Mvc;
using HRM.Application;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using ErrorOr;

namespace HRM.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class DesignationController : ControllerBase
    {
        private readonly ISender _sender;
        public DesignationController(ISender sender)
        {
            _sender = sender;
        }

        [HttpPost("AddDesignation")]
        public async Task<IActionResult> AddDesignationAsync([FromBody] Designation designation)
        {
            AddDesignationCommand command = new AddDesignationCommand(designation);

            ErrorOr<Designation> response = await _sender.Send(new AddDesignationCommand(designation));

            return response.Match(
               success => Ok(success),
               error =>
               {
                   var firstError = error.First();
                   return Problem(
                       detail: firstError.Description,
                       title: firstError.Code
                   );
               }
          );
        }

        [HttpPut("UpdateDesignation/{DesignationId}")]
        public async Task<IActionResult> UpdateDesignationAsync([FromRoute] int DesignationId, [FromBody] Designation designation)
        {
            ErrorOr<Designation> response = await _sender.Send(new UpdateDesignationCommand(DesignationId, designation));
            return response.Match(
               success => Ok(success),
               error =>
               {
                   var firstError = error.First();
                   return Problem(
                       detail: firstError.Description,
                       title: firstError.Code
                   );
               }
            );
        }

        [HttpDelete("DeleteDesignationById/{DesignationId}")]
        public async Task<IActionResult> DeleteDesignationByIdAsync([FromRoute] int DesignationId)
        {
            ErrorOr<bool> response = await _sender.Send(new DeleteDesignationCommand(DesignationId));
            return response.Match(
               success => Ok(success),
               error =>
               {
                   var firstError = error.First();
                   return Problem(
                       detail: firstError.Description,
                       title: firstError.Code
                   );
               }
            );
        }

        [HttpGet("GetAllDesignation")]
        public async Task<IActionResult> GetAllDesignationAsync()
        {
            ErrorOr<IEnumerable<Designation>> response = await _sender.Send(new DesignationGetAllDataQuery());

            return response.Match(
                 success => Ok(success),
                 error =>
                 {
                     var firstError = error.First();
                     return Problem(
                         detail: firstError.Description,
                         title: firstError.Code
                     );
                 }
            );
        }

        [HttpGet("GetDesignationById/{DesignationId}")]
        public async Task<IActionResult> GetDesignationByIdAsync([FromRoute] int DesignationId)
        {
            var query = new DesignationGetDataQuery(DesignationId);

            ErrorOr<Designation> respone = await _sender.Send(query);

            return respone.Match(
                success => Ok(success),
                error =>
                {
                    var firstError = error.First();
                    return Problem(
                        detail: firstError.Description,
                        title: firstError.Code
                    );
                }
             );
        }

        [HttpGet("GetDataByCompanyId/{CompanyId}")]
        public async Task<IActionResult> GetDesignationByCompanyIdAsync([FromRoute] int CompanyId)
        {
            var query = new DesignationGetDataByCompanyIdQuery(CompanyId);
            ErrorOr<IEnumerable<Designation>> response = await _sender.Send(query);
            return response.Match(
               success => Ok(success),
               error =>
               {
                   var firstError = error.First();
                   return Problem(
                       detail: firstError.Description,
                       title: firstError.Code
                   );
               }
            );
        }
    }
}

