using DocumentFormat.OpenXml.ExtendedProperties;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using SMSystem.Entity.DatabaseContext;
using SMSystem.Entity.ModelDTO.NoticeDTO;
using SMSystem.Entity.Models;
using SMSystem.Entity.Security;
using SMSystem.Services.Interfaces;
using SMSystem.Services.Mappers;
using SMSystem.Services.Repository;
using SMSystem.Services.Service.FileServices;
using SMSystem.Services.Service.pushnotificationservices;

namespace SMSystem.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class NoticeController : ControllerBase
    {
        private readonly UserManager<Applicationuser> _userManager;
        private readonly ApplicationDbContext _context;
        private readonly IFileService _fileService;
        private readonly SignInManager<Applicationuser> _signInManager;
        private readonly NoticeInterface _NoticeInterface;
        private readonly RoleManager<IdentityRole> _roleManager;
       

        public NoticeController(UserManager<Applicationuser> userManager, ApplicationDbContext context, IFileService fileService, SignInManager<Applicationuser> signInManager, NoticeInterface noticeInterface, RoleManager<IdentityRole> roleManager)
        {
            _userManager = userManager;
            _fileService = fileService;
            _context = context;
            _signInManager = signInManager;
            _NoticeInterface = noticeInterface;
            _roleManager = roleManager;
          
        }


        [HttpPost("create-notice")]
        public async Task<IActionResult> CreateNotice([FromBody] CreateNoticeDTO noticeDto)
        {
            if (!ModelState.IsValid)
            {
                // Return only the error messages
                var errors = ModelState
                    .Where(ms => ms.Value.Errors.Count > 0)
                    .Select(ms => new
                    {
                        Field = ms.Key,
                        Errors = ms.Value.Errors.Select(e => e.ErrorMessage).ToArray()
                    })
                    .ToArray(); // Materialize the collection into an array

                return BadRequest(new { message = errors });
            }

            noticeDto.Title = noticeDto.Title?.Trim();

            if (noticeDto.AcademicYearId <= 0)
                return BadRequest(new { message = "AcademicYearId is required." });

            try
            {
                Notice? notice = await _NoticeInterface.CreateNoticeAsync(noticeDto);
                if (notice == null) return Ok(new { message = "Notice creation failed " });

                return Ok(notice.ToGetNotice());
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status400BadRequest, new { message = ex.Message });
            }
        }

        [HttpPut("publish-notice/{noticeId:int}/{schoolId:int}")]
        public async Task<IActionResult> PublishNotice([FromRoute] int noticeId, [FromRoute] int schoolId, [FromForm] bool status)
        {
            string? result = await _NoticeInterface.PublishNoticeAsync(noticeId, schoolId, status);

            if (result == null) return NotFound(new { message = "Notice not found " });

            return Ok(new { message = result });
        }


        [HttpGet("get-all-notice/{schoolId:int}")]
        public async Task<IActionResult> GetNotices([FromRoute] int schoolId, [FromQuery] int? academicYearId)
        {
            try
            {
                var notices = await _NoticeInterface.GetAllAsync(schoolId, academicYearId);

                if (notices == null || !notices.Any())
                    return NotFound(new { message = "No Notice found" });

                var response = notices.Select(n => n.ToGetNotice()).ToList();

                return Ok(response);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status400BadRequest, new { message = ex.Message });
            }
        }

        [HttpGet("get-all-addednotice/{schoolId:int}")]
        public async Task<IActionResult> GetNoticesadded([FromRoute] int schoolId, [FromQuery] string createdbyId,[FromQuery] int? academicYearId)
        {
            try
            {
                var notices = await _NoticeInterface.GetAllAsyncadded(schoolId,createdbyId, academicYearId);

                if (notices == null || !notices.Any())
                    return NotFound(new { message = "No Notice found" });

                var response = notices.Select(n => n.ToGetNotice()).ToList();

                return Ok(response);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status400BadRequest, new { message = ex.Message });
            }
        }




        [HttpGet("get-notice-by-id/{id}")]
        public async Task<IActionResult> GetNotice([FromRoute] int id)
        {
            try
            {
                var notice = await _NoticeInterface.GetNoticeByIdAsync(id);
                if (notice == null)
                {
                    return NotFound(new { message = "Notice not found" });
                }

                var noticeModel = notice.ToGetNotice();
                return Ok(noticeModel);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status400BadRequest, new { message = ex.Message });

            }
        }

        // return teacher notices 
        [HttpGet("get-teacher-notice/{teacherId}/{roleId}")]
        public async Task<IActionResult> GetTeacherNotice([FromRoute] string teacherId, [FromRoute] string roleId)
        {
            try
            {
                var teacherNotices = await _NoticeInterface.GetNoticeForTeacherAsync(teacherId, roleId);

                if (teacherNotices == null) return NotFound(new { message = "No data found" });
                
                List<GetNoticeDTO> notices = teacherNotices
                                            .Select(tn => tn.ToGetNotice())
                                            .ToList();
                return Ok(notices);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status400BadRequest, new { message = ex.Message });

            }
        }

        //return parent notices
        [HttpGet("get-parent-notice/{studentId}/{parentId}")]
        public async Task<IActionResult> GetParentNotice(
        [FromRoute] string studentId,
        [FromRoute] string parentId,
        [FromQuery] DateOnly? startDate = null,
        [FromQuery] DateOnly? endDate = null)
        {
            try
            {
                var parentNotice = await _NoticeInterface.GetNoticeForParentAsync(studentId, parentId, startDate, endDate);

                if (parentNotice == null || !parentNotice.Any())
                    return NotFound(new { message = "No data found" });

                List<GetNoticeDTO> notices = parentNotice
                                             .Select(pn => pn.ToGetNotice())
                                             .ToList();
                return Ok(notices);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status400BadRequest, new { message = ex.Message });
            }
        }



        [HttpPut("update-notice/{Id:int}")]
        public async Task<IActionResult> UpdateNotice([FromRoute] int Id, [FromBody] UpdateNoticeDto noticeDto)
        {
            //var notice = @textbookDto.ToCreateNotice();
            if (!ModelState.IsValid)
            {
                // Return only the error messages
                var errors = ModelState
                    .Where(ms => ms.Value.Errors.Count > 0)
                    .Select(ms => new
                    {
                        Field = ms.Key,
                        Errors = ms.Value.Errors.Select(e => e.ErrorMessage).ToArray()
                    })
                    .ToArray(); // Materialize the collection into an array

                return BadRequest(new { message = errors });
            }
            try
            {
                var notice = await _NoticeInterface.UpdateNoticeAsync(Id, noticeDto);
                if (notice is null) return NotFound(new { message = "Notice Updation failed." });

                return Ok(notice.ToGetNotice());
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status400BadRequest, new { message = ex.Message });
            }
        }


        // DELETE: api/teacher/5
        [HttpDelete("delete-notice/{id:int}")]
        public async Task<IActionResult> DeleteGradebook(int id)
        {
            var cls = await _NoticeInterface.DeleteNoticeAsync(id);
            if (cls is null) return NotFound(new { message = "No data found" });
            return Ok(new { message = "notice Deleted" });
        }
        [HttpGet("get-notice-teacher")]
        public async Task<IActionResult> GetNoticesByTeacher([FromQuery] string teacherId, [FromQuery] int academicYearId)
        {
            if (string.IsNullOrWhiteSpace(teacherId) || academicYearId == 0)
                return BadRequest("Invalid parameters.");

            var notices = await _NoticeInterface.GetNoticesByTeacherAsync(teacherId, academicYearId);

            if (notices == null || !notices.Any())
                return NotFound("No notices found for the given teacher and academic year.");

            return Ok(notices);
        }
        [HttpGet("teacher-notices")]
        public async Task<IActionResult> GetTeacherNotices([FromQuery] string teacherId, [FromQuery] int academicYearId)
        {
            var result = await _NoticeInterface.GetNoticesForTeacherAsync(teacherId, academicYearId);
            if (result == null || !result.Any())
                return NotFound("No notices found for the given teacher and academic year.");
            return Ok(result);
        }

        [HttpGet("get-notice-homework-count")]
        public async Task<IActionResult> GetNoticeAndHomeworkCount([FromQuery] int studentId,
    [FromQuery] string parentId)
        {
            try
            {
                var result = await _NoticeInterface.GetNoticeAndHomeworkCountAsync(studentId, parentId);
                if (result == null)
                    return NotFound(new { message = "No data found" });

                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status400BadRequest, new { message = ex.Message });
            }
        }

    }
}
