
using HRM.Domain.Models.Entity.AttendanceModule;
using HRM.Application;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HRM.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]

    public class AttendanceStatusController : ControllerBase
    {
        private readonly ISender _sender;

        public AttendanceStatusController(ISender sender)
        {
            _sender = sender;
        }

        [HttpPost("AddAttendanceStatus")]
        public async Task<IActionResult> AddAttendanceStatusAsync([FromBody] AttendanceStatus attendanceStatus)
        {
            AddAttendanceStatusCommand command = new AddAttendanceStatusCommand(attendanceStatus);

            var result = await _sender.Send(new AddAttendanceStatusCommand(attendanceStatus));

            return Ok(result);
        }

        [HttpPut("UpdateAttendanceStatus/{AttendanceStatusId}")]
        public async Task<IActionResult> UpdateDepartmentAsync([FromRoute] int AttendanceStatusId, [FromBody] AttendanceStatus attendanceStatus)
        {
            var result = await _sender.Send(new UpdateAttendanceStatusCommand(AttendanceStatusId, attendanceStatus));
            return Ok(result);
        }

        [HttpDelete("DeleteAttendanceStatusById/{AttendanceStatusId}")]
        public async Task<IActionResult> DeleteAttendanceStatusByIdAsync([FromRoute] int AttendanceStatusId)
        {
            var result = await _sender.Send(new DeleteAttendanceStatusCommand(AttendanceStatusId));
            return Ok(result);
        }

        [HttpGet("GetAllAttendanceStatus")]
        public async Task<IActionResult> GetAllAttendanceStatusAsync()
        {
            var result = await _sender.Send(new AttendanceStatusGetAllDataQuery());
            return Ok(result);
        }

        [HttpGet("GetAttendanceStatusById/{AttendanceStatusId}")]
        public async Task<IActionResult> GetAttendanceStatusByIdAsync([FromRoute] int AttendanceStatusId)
        {
            var result = await _sender.Send(new AttendanceStatusGetDataQuery(AttendanceStatusId));
            return Ok(result);
        }
    }
}

