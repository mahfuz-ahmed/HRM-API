using HRM.Domain.Models.Entity.CompanyModule;
using ErrorOr;
using HRM.Application;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HRM.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class DepartmentController : ControllerBase
    {
        private readonly ISender _sender;

        public DepartmentController(ISender sender)
        {
            _sender = sender;
        }

        [HttpPost("AddDepartment")]
        public async Task<IActionResult> AddDepartmentAsync([FromBody] Department department)
        {
            var command  = new AddDepartmentCommand(department);

            ErrorOr<Department> response = await _sender.Send(command);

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

        [HttpPut("UpdateDepartment/{DepartmentId}")]
        public async Task<IActionResult> UpdateDepartmentAsync([FromRoute] int DepartmentId, [FromBody] Department department)
        {

            var command = new UpdateDepartmentCommand(DepartmentId, department);

            ErrorOr<Department> response  = await _sender.Send(command);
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

        [HttpDelete("DeleteDepartmentById/{DepartmentId}")]
        public async Task<IActionResult> DeleteDepartmentByIdAsync([FromRoute] int DepartmentId)
        {
            var response = await _sender.Send(new DeleteDepartmentCommand(DepartmentId));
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

        [HttpGet("GetAllDepartment")]
        public async Task<IActionResult> GetAllEmployeeAsync()
        {
            var response= await _sender.Send(new DepartmentGetAllDataQuery());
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

        [HttpGet("GetDataByCompanyId/{CompanyId}")]
        public async Task<IActionResult> GetDepartmentByCompanyIdAsync([FromRoute] int CompanyId)
        {
            var query = new DepartmentGetDataByCompanyIdQuery(CompanyId);
            ErrorOr<IEnumerable<Department>> response = await _sender.Send(query);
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

        [HttpGet("GetDataById/{DepartmentId}")]
        public async Task<IActionResult> GetDepartmentByIdAsync([FromRoute] int DepartmentId)
        {
            var query = new DepartmentGetDataQuery(DepartmentId);
            ErrorOr<Department> response = await _sender.Send(query);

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

