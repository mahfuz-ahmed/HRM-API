using HRM.Domain.Models.Entity.AttendanceModule;
using ErrorOr;
using HRM.Application;
using HRM.Application.DTO;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HRM.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class UserAttendanceController : Controller
    {
        private readonly ISender _sender;

        public UserAttendanceController(ISender sender)
        {
            _sender = sender;
        }

        [HttpPost("AddUserAttendance")]
        public async Task<IActionResult> AddUserAttendanceAsync([FromBody] UserAttendance userAttendance)
        {
            AddUserAttendanceCommand command = new AddUserAttendanceCommand(userAttendance);

            ErrorOr<UserAttendance> response = await _sender.Send(new AddUserAttendanceCommand(userAttendance));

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

        [HttpPut("UpdateUserAttendance/{userAttendanceId}")]
        public async Task<IActionResult> UpdateUserAttendanceAsync([FromRoute] int userAttendanceId, [FromBody] UserAttendance userAttendance)
        {
            ErrorOr<UserAttendance> response = await _sender.Send(new UpdateUserAttendanceCommand(userAttendanceId, userAttendance));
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

        [HttpDelete("DeleteUserAttendanceById/{userAttendanceId}")]
        public async Task<IActionResult> DeleteUserAttendanceByIdAsync([FromRoute] int userAttendanceId)
        {
            ErrorOr<bool> response = await _sender.Send(new DeleteUserAttendanceCommand(userAttendanceId));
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

        [HttpGet("GetAllUserAttendance")]
        public async Task<IActionResult> GetAllUserAttendanceAsync()
        {
            ErrorOr<IEnumerable<UserAttendance>> response = await _sender.Send(new UserAttendanceGetAllDataQuery());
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

        [HttpGet("GetUserAttendanceById/{userAttendanceId}")]
        public async Task<IActionResult> GetUserAttendanceByIdAsync([FromRoute] int userAttendanceId)
        {
            ErrorOr<UserAttendance> response = await _sender.Send(new UserAttendanceGetDataQuery(userAttendanceId));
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
        public async Task<IActionResult> GetUserAttendanceByCompanyIdAsync([FromRoute] int CompanyId)
        {
            var query = new UserAttendanceGetDataByCompanyIdQuery(CompanyId);
            ErrorOr<IEnumerable<UserAttendance>> response = await _sender.Send(query);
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

        [HttpGet("GetDataByDate/{CompanyId}")]
        public async Task<IActionResult> GetUserAttendanceByDateAsync([FromRoute] int CompanyId,[FromQuery] string? startDate = null,[FromQuery] string? endDate = null)
        {
            var query = new UserAttendanceGetDataByDateQuery(CompanyId,startDate,endDate);
            ErrorOr<IEnumerable<AttendanceDto>> response = await _sender.Send(query);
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

        [HttpGet("GetUserAttendanceSummary/{CompanyId}")]
        public async Task<IActionResult> GetUserAttendanceSummaryAsync([FromRoute] int CompanyId, [FromQuery] string? startDate = null, [FromQuery] string? endDate = null)
        {
            var query = new UserAttendanceSummaryQuery(CompanyId, startDate, endDate);
            ErrorOr<AttendanceSummaryDto> response = await _sender.Send(query);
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

