using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NuGet.Protocol.Core.Types;
using SMSystem.Entity.DatabaseContext;
using SMSystem.Entity.ModelDTO.LiveClassTeacherDTO;
using SMSystem.Entity.Models;
using SMSystem.Services.Interfaces;
using SMSystem.Services.Mappers;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace SMSystem.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class LiveClassTeacherController : ControllerBase
    {
        private readonly ApplicationDbContext _context;
        private readonly LiveClassTeacherInterface _liveClassTeacherService;

        public LiveClassTeacherController(ApplicationDbContext context, LiveClassTeacherInterface liveClassTeacherService)
        {
            _context = context;
            _liveClassTeacherService = liveClassTeacherService;
        }

        // GET: api/LiveClassTeacher
        [HttpGet("get-LiveClassTeacher-all/{TeacherId}")]
        public async Task<IActionResult> GetAllLiveClassTeachers([FromRoute] string TeacherId)
        {
            var liveClassTeachers = await _liveClassTeacherService.GetAllAsync(TeacherId);
            var liveClassTeacherDTOs = liveClassTeachers.Select(lct => lct.ToGetLiveClassTeacher());
            return Ok(liveClassTeacherDTOs);
        }

        // GET: api/LiveClassTeacher/5
        [HttpGet("get-LiveClassTeacher-by-id/{id}")]
        public async Task<IActionResult> GetLiveClassTeacher(int id)
        {
            var liveClassTeacher = await _liveClassTeacherService.GetLiveClassTeacherByIdAsync(id);

            if (liveClassTeacher == null)
            {
                return NotFound(new { message = "No data found" });
            }

            return Ok(liveClassTeacher.ToGetLiveClassTeacher());
        }

        // POST: api/LiveClassTeacher
        [HttpPost("add-LiveClassTeacher")]
        public async Task<IActionResult> CreateLiveClassTeacher([FromBody] CreateLiveClassTeacherDTO createLiveClassTeacherDTO)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            try
            {
                var meeting = await _liveClassTeacherService.AddLiveClassTeacherAsync(createLiveClassTeacherDTO);

                if (meeting == null)
                {
                    return BadRequest(new { message = "Unable to create exam timetable due to missing or invalid class, division, or subject information." });
                }

                var result = meeting.ToGetLiveClassTeacher(); // Map single object
                return Ok(result);
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { Message = ex.Message });
            }
        }
        [HttpGet("get-liveclass-of-teacher-by-class-academicyear")]
        public async Task<IActionResult> GetteacherMeetingsbyclassacademicyear([FromQuery] string teacherId, [FromQuery] int? classId, [FromQuery] int? divisionId, [FromQuery] int? academicYearId)
        {
            List<LiveClassTeacher> meetings = await _liveClassTeacherService.GetFilteredMeetingsAsync(teacherId, classId, divisionId,academicYearId);

            if (meetings == null || meetings.Count == 0)
                return NotFound("No meetings found .");

            var firstMeeting = meetings.FirstOrDefault();

            var response = new
            {
                teacherId = teacherId,
                teacherName = firstMeeting?.Teacher != null
            ? $"{firstMeeting.Teacher.FirstName} {(!string.IsNullOrEmpty(firstMeeting.Teacher.MiddleName) ? firstMeeting.Teacher.MiddleName + " " : "")}{firstMeeting.Teacher.LastName}"
            : "Unknown Teacher",
                academicYearName = firstMeeting?.academicYear != null
        ? $"{firstMeeting.academicYear.StartDate.Year}-{firstMeeting.academicYear.EndDate.Year}"
        : "Unknown Academic Year",

                classId = firstMeeting?.ClassId ?? 0,
                className = firstMeeting?.Class?.Name ?? "Unknown Class",
                divisionId = firstMeeting?.DivisionId ?? 0,
                divisionName = firstMeeting?.Division?.Name ?? "Unknown Division",
                meetings = meetings.Select(LiveClassTeacherMapper.ToLiveClassTeacherDTO).ToList()
            };

            return Ok(response);
        }

        // PUT: api/LiveClassTeacher/5
        [HttpPut("update-LiveClassTeacher/{id}")]
        public async Task<IActionResult> UpdateLiveClassTeacher(int id, CreateLiveClassTeacherDTO updateLiveClassTeacherDTO)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            try
            {
                // Pass the `exam` object directly to the UpdateExamTimetableAsync method
                var meeting = await _liveClassTeacherService.UpdateLiveClassTeacherAsync(id, updateLiveClassTeacherDTO);

                if (meeting == null)
                {
                    return BadRequest(new { message = "Unable to update exam timetable due to missing id" });
                }

                // Map to List<GetExamDTO> if necessary using your mapping logic
                var result = LiveClassTeacherMapper.ToGetLiveClassTeacher(meeting);
                return Ok(result);
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { Message = ex.Message });
            }
        }
        [HttpGet("GetStudentliveclass")]
        public async Task<IActionResult> GetStudentMeetings(int studentId, int academicYearId)
        {
            var student = await _context.Students
                .Where(s => s.StudentId == studentId)
                .Select(s => new { s.StudentId, StudentName = s.FirstName + " " + s.LastName })
                .FirstOrDefaultAsync();

            if (student == null)
            {
                return NotFound("Student not found.");
            }

            var meetings = await _context.LiveClassTeacher
                .Where(lc => lc.academicyearId == academicYearId &&
                             lc.LiveClassparticipants.Any(lp => lp.studentid == studentId))
                .Select(lc => new LiveClassDetailsDTO
                {
                    LiveClassTeacherId = lc.LiveClassTeacherId,
                    TeacherId = lc.TeacherId,
                    TeacherName = lc.Teacher.FirstName + " " + lc.Teacher.LastName,
                    SubjectName = lc.Subject.Name,
                    MeetingDate = lc.MeetingDate,
                    MeetTime = lc.MeetTime,
                    MeetingTitle = lc.MeetingTitle,
                    MeetingLink = lc.MeetingLink,
                    MeetingPlatform = lc.MeetingPlatform,
                    //Duration = lc.duration,
                    Status = lc.LiveClassStatus
                })
                .ToListAsync();

            var response = new StudentLiveClassDTO
            {
                StudentId = student.StudentId,
                StudentName = student.StudentName,
                Meetings = meetings
            };

            return Ok(response);
        }


       
        [HttpDelete("delete-LiveClassTeacher/{id}")]
        public async Task<IActionResult> DeleteLiveClassTeacher(int id)
        {
            var liveClassTeacher = await _liveClassTeacherService.DeleteLiveClassTeacherAsync(id);

            if (liveClassTeacher == null)
            {
                return NotFound(new { message = "No data found" });
            }

            return Ok(new { message = "Date deleted" });
        }
        [HttpPut("UpdateLiveClassStatus")]
        public async Task<IActionResult> UpdateLiveClassStatus([FromBody] UpdateLiveClassStatusDTO request)
        {
            var liveClass = await _context.LiveClassTeacher
                .FirstOrDefaultAsync(lc => lc.LiveClassTeacherId == request.LiveClassTeacherId);

            if (liveClass == null)
            {
                return NotFound("Live class not found.");
            }

            liveClass.LiveClassStatus = request.Status;
            _context.LiveClassTeacher.Update(liveClass);
            await _context.SaveChangesAsync();

            return Ok(new
            {
                Message = "Live class status updated successfully.",
                LiveClassTeacherId = liveClass.LiveClassTeacherId,
                
                UpdatedStatus = liveClass.LiveClassStatus
            });
        }

    }
}
