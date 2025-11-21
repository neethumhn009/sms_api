using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SMSystem.Entity.ModelDTO;
using SMSystem.Entity.ModelDTO.LiveMeetingDTO;
using SMSystem.Entity.Models;
using SMSystem.Services.Interfaces;
using SMSystem.Services.Mappers;
using SMSystem.Services.Repository;

namespace SMSystem.Controllers
{
    [Route("api/[controller]")]
    [ApiController]

    public class LiveMeetingController : ControllerBase
    {
        private readonly ILiveMeetingInterface _repository;


        public LiveMeetingController(ILiveMeetingInterface repository)
        {
            _repository = repository;

        }

        [HttpGet("get-all-meetings/{schoolId}")]
        public async Task<IActionResult> GetMeetingsBySchoolId(int schoolId, [FromQuery] int? academicYearId)
        {
            var meetings = await _repository.GetAllLiveMeetingsAsync(schoolId, academicYearId);
            return Ok(meetings);
        }

        [HttpGet("get-live-meeting-by-teacher-id/{teacherId}")]
        public async Task<IActionResult> GetLiveMeetingByTeacherId(string teacherId, [FromQuery] int? academicYearId)
        {
            var meetings = await _repository.GetLiveMeetingsByTeacherIdAsync(teacherId, academicYearId);

            if (meetings == null || !meetings.Any())
                return NotFound();

            return Ok(meetings);
        }

        [HttpGet("get-live-meeting-by-parent-id/{parentId}")]
        public async Task<IActionResult> GetLiveMeetingByParentId(string parentId, [FromQuery] int? academicYearId)
        {
            var meetings = await _repository.GetLiveMeetingsByParentIdAsync(parentId, academicYearId);

            if (meetings == null || !meetings.Any())
                return NotFound();

            return Ok(meetings);
        }



        [HttpGet("get-live-meeting-by-id/{meetingId}")]
        public async Task<IActionResult> GetLiveMeetingById(int meetingId)
        {
            var meeting = await _repository.GetLiveMeetingByIdAsync(meetingId);
            if (meeting == null)
                return NotFound();

            return Ok(meeting);
        }

        [HttpPost("add-live-Meeting")]
        public async Task<IActionResult> CreateLiveMeeting([FromBody] CreateLiveMeetingDTO meetingDTO)
        {
            try
            {
                if (meetingDTO.StartTime == meetingDTO.EndTime)
                {
                    return BadRequest("StartTime and EndTime cannot be the same.");
                }

                var createdMeeting = await _repository.CreateLiveMeetingAsync(meetingDTO);
                return CreatedAtAction(nameof(GetLiveMeetingById), new { meetingId = createdMeeting.MeetingId }, createdMeeting);
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { Message = ex.Message });
            }
        }

    [HttpPut("update-live-meeting/{meetingId}")]
    public async Task<IActionResult> UpdateLiveMeeting(int meetingId, [FromBody] UpdateLiveMeetingDTO meetingDTO)
            {
            if (meetingDTO == null)
            {
                return BadRequest(new { Message = "Meeting data must be provided." });
            }

            if (meetingDTO.MeetingId != meetingId)
            {
                return BadRequest(new { Message = "Meeting ID mismatch." });
            }

            if (meetingDTO.StartTime == meetingDTO.EndTime)
            {
                return BadRequest(new { Message = "StartTime and EndTime cannot be the same." });
            }

            // ✅ FIXED: Validate participant selection
            if (!meetingDTO.IncludeTeachers && !meetingDTO.IncludeParents)
            {
                return BadRequest(new { Message = "At least one participant type (Teachers or Parents) must be selected." });
            }

            try
            {
                var result = await _repository.UpdateLiveMeetingAsync(meetingDTO);

                if (result == null)
                {
                    return NotFound(new { Message = "Meeting not found." });
                }

                return Ok(new { Message = "Meeting updated successfully.", Data = result });
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { Message = ex.Message });
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { Message = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { Message = "An error occurred while updating the meeting.", Error = ex.Message });
            }
        }



        [HttpDelete("delete-live-meeting/{meetingId}")]
        public async Task<IActionResult> DeleteLiveMeeting(int meetingId)
        {
            var result = await _repository.DeleteLiveMeetingAsync(meetingId);
            if (!result)
            {
                return NotFound(new { Message = "Meeting not found." });
            }

            return Ok(new { Message = "Meeting deleted successfully." });
        }


        [HttpGet("search-by-Admin")]
        public async Task<IActionResult> SearchMeetingsByAdmin(
      int schoolId,
      int? academicYearId = null,
      string title = null,
      TimeOnly? startTime = null,
      TimeOnly? endTime = null,
      int? classId = null,
      DateTime? date = null,
      string status = null,
      string generalsearch = null, // Rename to match the standard naming convention
      string orderBy = null, // New parameter for ordering
      bool ascending = true) // New parameter for order direction
        {
            var meetings = await _repository.SearchLiveMeetingsAsyncByAdmin(
                schoolId,
                academicYearId,
                title,
                startTime,
                endTime,
                classId,
                date,
                status,
                generalsearch,
                orderBy,
                ascending
                );

            return Ok(meetings);
        }

        [HttpGet("teacher-meetings")]
        public async Task<IActionResult> GetMeetingsForTeacher([FromQuery] string teacherId, [FromQuery] int academicYearId)
        {
            

            var meetings = await _repository.GetLiveMeetingsForTeacherAsync(teacherId, academicYearId);

            if (meetings == null || !meetings.Any())
            {
                return NotFound("No meetings found for this teacher in the given academic year.");
            }

            return Ok(meetings);
        }

    }



}

