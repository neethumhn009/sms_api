using Microsoft.AspNetCore.Mvc;
using SMSystem.Services.Interfaces;
using SMSystem.Entity.ModelDTO.LeaveTeacherDTO;
using SMSystem.Services.Mappers;
using System.Collections.Generic;
using System.Threading.Tasks;
using SMSystem.Services.Service.FileServices;
using SMSystem.Entity.ModelDTO.LeaveDTO;
using SMSystem.Entity.Models;

namespace SMSystem.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class LeaveTeacherController : ControllerBase
    {
        private readonly LeaveTeacherInterface _leaveTeacherService;
        private readonly IFileService _fileService;

        public LeaveTeacherController(LeaveTeacherInterface leaveTeacherService, IFileService fileService)
        {
            _leaveTeacherService = leaveTeacherService;
            _fileService = fileService;
        }

        // GET: api/LeaveTeacher/{teacherId}
        [HttpGet("get-leaveteacher-by/{teacherId}")]
        public async Task<ActionResult<IEnumerable<GetLeaveTeacherDTO>>> GetLeavesByTeacherId(string teacherId)
        {
            var leaves = await _leaveTeacherService.GetLeavesByTeacherIdAsync(teacherId);

            if (leaves == null)
            {
                return NotFound("No leave records found for this teacher.");
            }

            var leaveDTOs = new List<GetLeaveTeacherDTO>();
            foreach (var leave in leaves)
            {
                leaveDTOs.Add(leave.ToGetLeaveTeacherDTO());
            }

            return Ok(leaveDTOs);
        }

        // GET: api/LeaveTeacher/5
        [HttpGet("get-all-leaveteacher/{schoolId:int}")]

        public async Task<IActionResult> GetLeaveTeacher([FromRoute] int schoolId)
        {
            var leaveTeachers = await _leaveTeacherService.GetAllAsync(schoolId);

            if (leaveTeachers == null || !leaveTeachers.Any())
            {
                return NotFound(new { message = "No data found" });
            }

            return Ok(leaveTeachers.Select(lt => lt.ToGetLeaveTeacherDTO()));
        }


        // POST: api/LeaveTeacher
        [HttpPost("Create-LeaveTeacher")]
        public async Task<ActionResult<GetLeaveTeacherDTO>> CreateLeave([FromForm] CreateLeaveTeacherDTO leaveTeacherDTO)
        {
            // Convert DTO to domain model
            var leaveTeacher = leaveTeacherDTO.ToCreateLeaveTeacherDTO();



            // Process and save the document if it exists
            string? docFileName = null;
            if (leaveTeacherDTO.Documents != null)
            {
                string[] documentFileExtensions = { ".pdf", ".doc", ".docx", };
                string docFolderName = $"Documents/{leaveTeacherDTO.LeaveCategory}";
                docFileName = await _fileService.SaveFileAsync(leaveTeacherDTO.Documents, documentFileExtensions, docFolderName);

                // Update the leave record with the document filename
                leaveTeacher.Documents = docFileName;

                // Update the leave record in the service with the document filename

            }
            var NewLeave = await _leaveTeacherService.CreateLeaveTeacherAsync(leaveTeacher);

            if (NewLeave == null)
            {
                return Conflict(new { message = "Failed to Create the leave record with the document." });
            }var response = new
            {
                LeaveTeacherId = NewLeave.LeaveTeacherId,
                SchoolId = NewLeave.SchoolId,
                Leavetype = NewLeave.Leavetype,
                LeaveCategory = NewLeave.LeaveCategory,
                StartDate = NewLeave.StartDate,
                EndDate = NewLeave.EndDate,
                TeacherId = NewLeave.TeacherId,

                Documents = NewLeave.Documents,
                leaveStatus = NewLeave.leaveStatus
            };
            return Ok(response);
        }


        // PUT: api/LeaveTeacher/{id}
        [HttpPut("update-LeaveTeacher/{id}")]
        public async Task<ActionResult<GetLeaveTeacherDTO>> UpdateLeave(int id, [FromForm] CreateLeaveTeacherDTO updateLeaveTeacherDTO)
        {
            var leaveTeacherToUpdate = updateLeaveTeacherDTO.ToCreateLeaveTeacherDTO();
            var updatedLeave = await _leaveTeacherService.UpdateLeaveTeacherAsync(id, leaveTeacherToUpdate);

            if (updatedLeave == null)
            {
                return NotFound("Leave record not found for update.");
            }

            var updatedLeaveDTO = updatedLeave.ToGetLeaveTeacherDTO();
            return Ok(updatedLeaveDTO);
        }

        // DELETE: api/LeaveTeacher/{id}
        [HttpDelete("delete-LeaveTeacher/{id}")]
        public async Task<ActionResult> DeleteLeave(int id)
        {
            var isDeleted = await _leaveTeacherService.DeleteLeaveTeacherAsync(id);

            if (!isDeleted)
            {
                return NotFound("Leave record not found for deletion.");
            }

            return NoContent();
        }

        [HttpPut("accept-leavebyadmin/{leaveTeacherId}")]
        public async Task<ActionResult<LeaveTeacher>> AcceptLeave(int leaveTeacherId, [FromBody] CreateLeaveTeacherstatus leaveTeacherDTO)
        {
            // Map DTO to the LeaveTeacher model
            var leaveTeacher = leaveTeacherDTO.TocreateleaveTeacherstatusDTO();

            // Call the service to accept the leave request
            var updatedLeave = await _leaveTeacherService.AcceptLeaveTeacherAsync(leaveTeacherId, leaveTeacher);

            if (updatedLeave is null) return NoContent();

            // Map the result to a DTO for the response
            return Ok(updatedLeave.ToGetLeaveTeacherDTO());
        }
    }
}
