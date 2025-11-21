using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using SMSystem.Entity.DatabaseContext;
using SMSystem.Entity.ModelDTO.LeaveRequest;
using SMSystem.Entity.Models;
using SMSystem.Entity.Models.Shared;
using SMSystem.Entity.Security;
using SMSystem.Services.Interfaces;
using SMSystem.Services.Repository;
using SMSystem.Services.Service.FileServices;
using Microsoft.EntityFrameworkCore;
using SMSystem.Services.Mappers;
using SMSystem.Services.Service.pushnotificationservices;


namespace SMSystem.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class LeaveRequestController : ControllerBase
    {
        private readonly ILeaveRequestInterface _repository;
        private readonly UserManager<Applicationuser> _userManager;
        private readonly IFileService _fileService;
        private readonly ApplicationDbContext _context;

        public LeaveRequestController(ApplicationDbContext context, ILeaveRequestInterface repository, UserManager<Applicationuser> userManager, IFileService fileService)
        {
            _repository = repository;
            _userManager = userManager;
            _fileService = fileService;
            _fileService = fileService;
            _context = context;
            
        }

        [HttpPost]
        public async Task<IActionResult> CreateLeaveRequest([FromForm] CreateLeaveRequestDto createDto)
        {
            if (createDto.FromDate > createDto.ToDate)
                return BadRequest("FromDate cannot be greater than ToDate");

            if (createDto.FromDate.Date < DateTime.UtcNow.Date)
                return BadRequest("Leave cannot be applied for past dates");

            var parent_assign = await _userManager.FindByIdAsync(createDto.ParentId) as Parent;
            if (parent_assign is null)
                return NotFound("Parent Id not found");
            var parentverify = await _context.ParentStudents.AnyAsync(ps => ps.ParentId == createDto.ParentId && ps.StudentId == createDto.StudentId);
            if (!parentverify)
                return BadRequest("The specified parent is not linked to the given student.");

            var teacher_assign = await _userManager.FindByIdAsync(createDto.TeacherId) ;
            if (teacher_assign is null)
                return NotFound("Teacher Id not found");
            
            //  Fetch student to get class_id and div_id
            var student = await _context.Students
                .Where(s => s.StudentId == createDto.StudentId)
                .Select(s => new { s.ClassId, s.DivisionId })
                .FirstOrDefaultAsync();

            if (student == null)
                return NotFound("Student not found");
            var academicyear = await _context.AcademicYear
                .Where(a => a.AcademicYearId == createDto.academicyearId).FirstOrDefaultAsync();
            if (academicyear == null)
                return NotFound("academicyearId not found");

            //  Check if the provided teacher is assigned to the student's class/div
            var isClassTeacherAssigned = await _context.Assignteachers
                .AnyAsync(at =>
                    at.teacher_id == createDto.TeacherId &&
                    at.class_id == student.ClassId &&
                    at.div_id == student.DivisionId);

            if (!isClassTeacherAssigned)
                return BadRequest("The selected teacher is not assigned as the class teacher for the student's class and division.");
            //  Check for overlapping leave requests for the same student
            var isExactDuplicate = await _context.LeaveRequests
      .AnyAsync(lr =>
          lr.StudentId == createDto.StudentId &&
          lr.Status != LeaveRequestStatus.Rejected &&
          lr.FromDate.Date == createDto.FromDate.Date &&
          lr.ToDate.Date == createDto.ToDate.Date);

       
            if (isExactDuplicate)
                return BadRequest("A leave request has already been submitted for the exact same date range.");

            var hasOverlappingLeave = await _context.LeaveRequests.AnyAsync(lr =>
     lr.StudentId == createDto.StudentId &&
     lr.Status != LeaveRequestStatus.Rejected && // Skip rejected ones
     (
         (createDto.FromDate >= lr.FromDate && createDto.FromDate <= lr.ToDate) || // new starts inside existing
         (createDto.ToDate >= lr.FromDate && createDto.ToDate <= lr.ToDate) ||     // new ends inside existing
         (createDto.FromDate <= lr.FromDate && createDto.ToDate >= lr.ToDate)      // new fully covers existing
     )
 );

            if (hasOverlappingLeave)
            {
                return BadRequest("A leave request already exists for the selected date range.");
            }


            string submittedFileName = string.Empty;
            string folderName = string.Empty; // Declare outside the if-block

            if (createDto.SubmittedFile != null && createDto.SubmittedFile.Length > 0)
            {
                // Allowed file extensions
                string[] allowedFileExtensions = [".jpg", ".jpeg", ".png", ".pdf"];

                // Get file extension
                string fileExtension = Path.GetExtension(createDto.SubmittedFile.FileName).ToLower();

                // Validate file type
                if (!allowedFileExtensions.Contains(fileExtension))
                    return BadRequest($"Only {string.Join(", ", allowedFileExtensions)} files are allowed");

                // Define folder path
                folderName = $"leave-requests/{parent_assign.FirstName}"; // Assign value here
                submittedFileName = await _fileService.SaveFileAsync(createDto.SubmittedFile, allowedFileExtensions, folderName);

                if (submittedFileName == null)
                    return BadRequest("File upload failed");
            }

            var leaveRequest = new LeaveRequest
            {
                ParentId = createDto.ParentId,
                StudentId = createDto.StudentId,
                TeacherId = createDto.TeacherId,
                CategoryLeave = createDto.CategoryLeave,
                SchoolId = createDto.SchoolId,
                FromDate = createDto.FromDate.Date,
                ToDate = createDto.ToDate.Date,
                Reason = createDto.Reason,
                DaysCount = (createDto.ToDate - createDto.FromDate).Days,
                Status = LeaveRequestStatus.Applied,
                SubmittedFileName = !string.IsNullOrEmpty(submittedFileName) ? $"/Uploads/{folderName}/{submittedFileName}" : null,
                AcademicyearId=createDto.academicyearId,
            
            };

            var createdLeaveRequest = await _repository.CreateLeaveRequestAsync(leaveRequest);

            var response = new GetLeaveRequestDto
            {
                Id = createdLeaveRequest.Id,
                ParentId = createdLeaveRequest.ParentId,
                StudentId = createdLeaveRequest.StudentId,
                TeacherId = createdLeaveRequest.TeacherId,
                //CategoryLeave = createdLeaveRequest.CategoryLeave,
                SchoolId = createdLeaveRequest.SchoolId,
                FromDate = createdLeaveRequest.FromDate.ToString("yyyy-MM-dd"),
                ToDate = createdLeaveRequest.ToDate.ToString("yyyy-MM-dd"),
                Reason = createdLeaveRequest.Reason,
                DaysCount = createdLeaveRequest.DaysCount,
                Status = createdLeaveRequest.Status.ToString(),
                SubmittedFileName = createdLeaveRequest.SubmittedFileName,
                academicyearId=createdLeaveRequest.AcademicyearId
            };

            return CreatedAtAction(nameof(GetLeaveRequest), new { id = response.Id }, response);
        }



        [HttpGet]
        public async Task<IActionResult> GetAllLeaveRequests()
        {
            var leaveRequests = await _repository.GetAllLeaveRequestsAsync();

            var response = leaveRequests.Select(lr => new GetLeaveRequestDto
            {
                Id = lr.Id,
                ParentId = lr.ParentId,
                StudentId = lr.StudentId,
                TeacherId = lr.TeacherId,
                //CategoryLeave = lr.CategoryLeave,
                SchoolId= lr.SchoolId,
                FromDate = lr.FromDate.ToString("yyyy-MM-dd"),
                ToDate = lr.ToDate.ToString("yyyy-MM-dd"),
                Reason = lr.Reason,
                DaysCount = lr.DaysCount,
                SubmittedFileName = lr.SubmittedFileName,
                Status = lr.Status.ToString(),
                StudentName = lr.Student != null ? lr.Student.FirstName + " " + lr.Student.LastName : string.Empty,
                ClassName = lr.Class != null ? lr.Class.Name : string.Empty,
                DivisionName = lr.Divisions != null ? lr.Divisions.Name : string.Empty
            });

            return Ok(response);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetLeaveRequest(int id)
        {
            var leaveRequest = await _repository.GetLeaveRequestByIdAsync(id);
            if (leaveRequest == null)
                return NotFound();

            var response = new GetLeaveRequestDto
            {
                Id = leaveRequest.Id,
                ParentId = leaveRequest.ParentId,
                StudentId = leaveRequest.StudentId,
                TeacherId = leaveRequest.TeacherId,
                //CategoryLeave = leaveRequest.CategoryLeave,
                SchoolId = leaveRequest.SchoolId,
                FromDate = leaveRequest.FromDate.ToString("yyyy-MM-dd"),
                ToDate = leaveRequest.ToDate.ToString("yyyy-MM-dd"),
                Reason = leaveRequest.Reason,
                DaysCount = leaveRequest.DaysCount,
                SubmittedFileName = leaveRequest.SubmittedFileName,
                Status = leaveRequest.Status.ToString()
            };

            return Ok(response);
        }

        [HttpGet("school/{schoolId}")]
        public async Task<IActionResult> GetLeaveRequestsBySchool(int schoolId)
        {
            var leaveRequests = await _repository.GetLeaveRequestsBySchoolIdAsync(schoolId);

            if (leaveRequests == null || !leaveRequests.Any())
                return NotFound("No leave requests found for this School Id");

            var response = leaveRequests.Select(lr => new GetLeaveRequestDto
            {
                Id = lr.Id,
                ParentId = lr.ParentId,
                StudentId = lr.StudentId,
                TeacherId = lr.TeacherId,
                //CategoryLeave = lr.CategoryLeave,
                SchoolId = lr.SchoolId,
                FromDate = lr.FromDate.ToString("yyyy-MM-dd"),
                ToDate = lr.ToDate.ToString("yyyy-MM-dd"),
                Reason = lr.Reason,
                DaysCount = lr.DaysCount,
                SubmittedFileName = lr.SubmittedFileName,
                Status = lr.Status.ToString()
            });

            return Ok(response);
        }

        [HttpGet("parent/{parentId}/student/{studentId}/academicyear/{academicyearId}")]
        public async Task<IActionResult> GetLeaveRequestsByParent(string parentId, int studentId,int academicyearId)
        {
            var leaveRequests = await _repository.GetLeaveRequestsByParentIdAsync(parentId,studentId,academicyearId);

            if (leaveRequests == null || !leaveRequests.Any())
                return NotFound("No leave requests found for this Parent Id");

            var response = leaveRequests.Select(lr => new GetLeaveRequestDto
            {
                Id = lr.Id,
                ParentId = lr.ParentId,
                StudentId = lr.StudentId,
                //CategoryLeave = lr.CategoryLeave,
                TeacherId = lr.TeacherId,
                SchoolId = lr.SchoolId,
                FromDate = lr.FromDate.ToString("yyyy-MM-dd"),
                ToDate = lr.ToDate.ToString("yyyy-MM-dd"),
                Reason = lr.Reason,
                SubmittedFileName = lr.SubmittedFileName,
                DaysCount = lr.DaysCount,
                Status = lr.Status.ToString(),
                academicyearId=lr.AcademicyearId
            });

            return Ok(response);
        }

        [HttpGet("teacher/{teacherId}")]
        public async Task<IActionResult> GetLeaveRequestsByTeacher(string teacherId, int academicyearId)
        {
            var leaveRequests = await _repository.GetLeaveRequestsByTeacherIdAsync(teacherId,academicyearId);

            if (leaveRequests == null || !leaveRequests.Any())
                return NotFound("No leave requests found for this Teacher Id");

            var response = leaveRequests.Select(lr => new GetTeacherLeaveRequestDto
            {
                Id = lr.Id,
                ParentId = lr.ParentId,
                StudentId = lr.StudentId,
                RollNumber=lr.Student.RollNo,
                TeacherId = lr.TeacherId,
                CategoryLeave = lr.CategoryLeave,
                SchoolId = lr.SchoolId,
                FromDate = lr.FromDate.ToString("yyyy-MM-dd"),
                ToDate = lr.ToDate.ToString("yyyy-MM-dd"),
                Reason = lr.Reason,
                DaysCount = lr.DaysCount,
                SubmittedFileName = lr.SubmittedFileName,
                Status = lr.Status, //.ToString(),
                academicyearId=lr.AcademicyearId,
                AppliedOn=lr.CreatedDate,

                // Null checks
                StudentName = lr.Student != null
        ? string.Join(" ", new[] { lr.Student.FirstName, lr.Student.MiddelName, lr.Student.LastName }.Where(n => !string.IsNullOrWhiteSpace(n)))
        : string.Empty,
                ClassName = lr.Student?.Class?.Name ?? string.Empty,
                DivisionName = lr.Student?.Division?.Name ?? string.Empty
            }).ToList();


            return Ok(response);
        }
        [HttpGet("filter")]
        public async Task<IActionResult> GetFilteredLeaveRequests(
    [FromQuery] string parentId,
    [FromQuery] int studentId,
    [FromQuery] DateTime? fromDate,
    [FromQuery] DateTime? toDate,
    [FromQuery] LeaveRequestStatus? status)

        {

            var leaveRequests = await _repository.GetFilteredLeaveRequestsAsync(parentId,studentId, fromDate, toDate, status);

            if (!leaveRequests.Any())
            {
                return NotFound(new { message = "No leave requests found for the given filters." });
            }

            var response = leaveRequests.Select(lr => new GetLeaveRequestDto
            {
                Id = lr.Id,
                ParentId = lr.ParentId,
                StudentId = lr.StudentId,
                CategoryLeave = lr.CategoryLeave,
                TeacherId = lr.TeacherId,
                SchoolId = lr.SchoolId,
                SubmittedFileName = lr.SubmittedFileName,
                FromDate = lr.FromDate.ToString("yyyy-MM-dd"),
                ToDate = lr.ToDate.ToString("yyyy-MM-dd"),
                Reason = lr.Reason,
                DaysCount = lr.DaysCount,
                Status = lr.Status.ToString() // Convert Enum to String
            });

            return Ok(response);
        }
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteLeaveRequest(int id)
        {
            var isDeleted = await _repository.DeleteLeaveRequestAsync(id);

            if (!isDeleted)
            {
                return NotFound(new { message = "Leave request not found" });
            }

            return Ok(new { message = "Leave request deleted successfully" });
        }

        [HttpPut("update-status/{id}")]
        public async Task<IActionResult> UpdateLeaveRequestStatus(int id, [FromBody] UpdateLeaveStatusDto updateDto)
        {
            var isUpdated = await _repository.UpdateLeaveRequestStatusAsync(id, updateDto.Status);

            if (!isUpdated)
            {
                return NotFound(new { message = "Leave request not found" });
            }

            return Ok(new { message = "Leave request status updated successfully" });
        }
        [HttpGet("leaves-of-student")]
        public async Task<IActionResult> GetStudentsWithLeaveFlag(int classId, int divisionId,int academicyearId)
        {
            var result = await _repository.GetStudentsWithLeaveFlagAsync(classId, divisionId,academicyearId);
            return Ok(result);
        }
        [HttpGet("leaves/filter")]
        public async Task<IActionResult> GetFilteredLeaves(string teacherId, string date, int? classId = null, int? divisionId = null)
        {
            if (!DateOnly.TryParse(date, out var parsedDate))
                return BadRequest("Invalid date format. Use yyyy-MM-dd.");

            var leaves = await _repository.GetLeavesByTeacherAndOptionalFiltersAsync(teacherId, parsedDate, classId, divisionId);

            if (leaves == null || !leaves.Any())
                return NotFound("No leave requests found.");

            var dtos = leaves.Select(leavestudentMapper.ToDto).ToList();
            return Ok(dtos);
        }


    }

}
