using HRM.Domain.Models.Entity.EmployeeModule;
using ErrorOr;
using HRM.Application;
using HRM.Contracts.Users;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;

namespace HRM.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserController : ControllerBase
    {
        private readonly ISender _sender;
        public UserController(ISender sender)
        {
            _sender = sender;
        }

        [HttpPost("AddUser")]
        public async Task<IActionResult> AddUserAsync([FromForm] UserAddEditDto request)
        {
            var userDeserial = JsonConvert.DeserializeObject<Users>(request.JsonData);

            var user = new AddUserCommand(userDeserial, request.Image, request.Signature);

            ErrorOr<Users> response = await _sender.Send(user);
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

        [Authorize]
        [HttpPut("UpdateUser")]
        public async Task<IActionResult> UpdateUserAsync([FromForm] UserAddEditDto request)
        {
            var user = JsonConvert.DeserializeObject<Users>(request.JsonData);

            ErrorOr<Users> response = await _sender.Send(new UpdateUserCommand(user, request.Image, request.Signature));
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

        [Authorize]
        [HttpDelete("DeleteUserById/{UserId}")]
        public async Task<IActionResult> DeleteDoctorByIdAsync([FromRoute] int UserId)
        {
            ErrorOr<bool> response = await _sender.Send(new DeleteUserCommand(UserId));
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

        [HttpGet("GetAllUser")]
        public async Task<IActionResult> GetAllUserAsync()
        {
            ErrorOr<IEnumerable<QueryUserDto>> response = await _sender.Send(new UserGetAllDataQuery());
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

        [Authorize]
        [HttpGet("GetUserId/{UserId}")]
        public async Task<IActionResult> GetUserByIdAsync([FromRoute] int UserId)
        {
            ErrorOr<QueryUserDto> response = await _sender.Send(new UserGetDataQuery(UserId));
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

        [Authorize]
        [HttpGet("GetDataByCompanyId/{CompanyId}")]
        public async Task<IActionResult> GetUserDataByCompanyID([FromRoute] int CompanyId)
        {
            ErrorOr<IEnumerable<QueryUserDto>> response = await _sender.Send(new UserGetDataByCompanyIdQuery(CompanyId));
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

