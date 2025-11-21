//using Microsoft.AspNetCore.Mvc;
//using SMSystem.Entity.ModelDTO.TeacherHomeWorkDTO;
//using SMSystem.Entity.Models;
//using SMSystem.Entity.Models.Shared;
//using SMSystem.Services.Interfaces;
//using SMSystem.Services.Repository;
//using SMSystem.Services.Service.FileServices;

//namespace SMSystem.Controllers
//{
//    [ApiController]
//    [Route("api/[controller]")]
//    public class TeacherHomeworkController: ControllerBase
//    {
//        private readonly ITeacherHomeWorkInterface _repository;
//        private readonly IFileService _fileService;
//        public TeacherHomeworkController(ITeacherHomeWorkInterface repository, IFileService fileService)
//        {
//            _repository = repository;
//            _fileService = fileService;
//        }
//        [HttpPost]
//        public async Task<IActionResult> AssignHomework([FromForm] TeacherHomeWorkDTO dto)
//        {
//            string? fileName = null;
//            string[] allowedExtensions = { ".jpg", ".png", ".pdf", ".docx" };

//            if (dto.AttachFile != null)
//            {
//                fileName = await _fileService.SaveFileAsync(dto.AttachFile, allowedExtensions, "TeacherHomeWork");

//                if (fileName == null)
//                {
//                    return BadRequest("Invalid file format. Allowed: .jpg, .png, .pdf, .docx");
//                }
//            }

//            var homework = new TeacherHomeWork
//            {
//                TeacherId = dto.TeacherId,
//                ClassId = dto.ClassId,
//                DivisionId = dto.DivisionId,
//                Subject = dto.Subject,
//                Description = dto.Description,
//                AttachFile = fileName,
//                DueDate = dto.DueDate
//            };

//            var validationMessage = await _repository.ValidateHomeworkAsync(dto.ClassId, dto.DivisionId);
//            if (validationMessage != null)
//            {
//                return BadRequest(validationMessage);
//            }

//            try
//            {
//                await _repository.AddHomeworkAsync(homework);
//            }
//            catch (Exception ex)
//            {
//                return StatusCode(500, "An error occurred while assigning homework. Please try again later.");
//            }

//            var response = new GetTeacherHomeWorkDTO
//            {
//                Id = homework.Id,
//                TeacherId = homework.TeacherId,
//                ClassId = homework.ClassId,
//                DivisionId = homework.DivisionId,
//                ClassName = homework.Class.Name,
//                DivisionName = homework.Division.Name,
//                Subject = homework.Subject,
//                Description = homework.Description,
//                AttachFile = homework.AttachFile,
//                DueDate = homework.DueDate
//            };

//            return Ok(response);
//        }

//        [HttpGet("teacher/{teacherId}")]
//        public async Task<IActionResult> GetHomeworkByTeacher(string teacherId)
//        {
//            var homeworks = await _repository.GetHomeworkByTeacherAsync(teacherId);

//            if (homeworks == null || !homeworks.Any())
//            {
//                return NotFound("No homework records found for this teacher.");
//            }

//            return Ok(homeworks);
//        }
//        [HttpGet("GetHomeworkStatus/{homeworkId}")]
//        public async Task<IActionResult> GetHomeworkWithStudentStatus(int homeworkId)
//        {
//            var result = await _repository.GetHomeworkWithStudentStatus(homeworkId);
//            if (result == null)
//            {
//                return NotFound($"No homework found with ID {homeworkId}");
//            }
//            return Ok(result);
//        }
//        [HttpPut("update-status")]
//        public async Task<IActionResult> UpdateOrInsertReviewStatus([FromBody] UpdateReviewStatusDTO dto)
//        {
//            var result = await _repository.UpdateOrInsertReviewStatusAsync(dto.HomeworkId, dto.StudentId, dto.TeacherId, dto.ReviewStatus, dto.Remark);

//            if (!result)
//            {
//                return BadRequest("Unable to process the request.");
//            }

//            return Ok("Review status updated successfully.");
//        }
//        [HttpPost("send-notification")]
//        public async Task<IActionResult> SendNotification([FromBody] SendNotificationDTO dto)
//        {
//            if (string.IsNullOrEmpty(dto.NotificationContent))
//            {
//                return BadRequest("Notification content is required.");
//            }

//            var result = await _repository.SendNotificationAsync(dto);
//            if (!result)
//            {
//                return StatusCode(500, "Failed to send notification.");
//            }

//            return Ok("Notification sent successfully.");
//        }
//        [HttpDelete("{homeworkId}")]
//        public async Task<IActionResult> DeleteHomework(int homeworkId)
//        {
//            var isDeleted = await _repository.DeleteHomeworkAsync(homeworkId);
//            if (!isDeleted)
//            {
//                return NotFound("Homework not found.");
//            }
//            return Ok("Homework and related data deleted successfully.");
//        }
//        [HttpGet("AssignedHomeworkfilter")]
//        public async Task<IActionResult> GetFilteredHomeworks(
//    [FromQuery] int? classId,
//    [FromQuery] int? divisionId,
//    [FromQuery] string? subject,
//    [FromQuery] string? description,
//    [FromQuery] DateTime? dueDate)
//        {
//            var homeworks = await _repository.GetFilteredHomeworksAsync(classId, divisionId, subject, description, dueDate);

//            if (!homeworks.Any())
//                return NotFound("No homework found with the given filters.");

//            return Ok(homeworks);
//        }

//        [HttpPut("updateAssignedHomework")]
//        public async Task<IActionResult> UpdateHomework([FromForm] UpdateTeacherHomeworkDTO dto)
//        {
//            var isUpdated = await _repository.UpdateHomeworkAsync(dto);
//            if (!isUpdated)
//                return NotFound("Homework not found or invalid attachment format.");

//            return Ok("Homework updated successfully.");
//        }
//        [HttpGet("search")]
//        public async Task<IActionResult> SearchStudentHomework(
//            [FromQuery] string? studentName,
//            [FromQuery] TeacherHomeworkStatus? status,
//            [FromQuery] TeacherHomeWorkReviewStatus? reviewStatus)
//        {
//            try
//            {
//                var result = await _repository.SearchStudentHomeworkAsync(studentName, status, reviewStatus);

//                if (result == null || result.Count == 0)
//                {
//                    return NotFound("No student homework records found.");
//                }

//                return Ok(result);
//            }
//            catch (Exception ex)
//            {
//                return StatusCode(500, $"Internal server error: {ex.Message}");
//            }
//        }
//        [HttpGet("details")]
//        public async Task<IActionResult> GetStudentHomeworkDetails([FromQuery] int homeworkId, [FromQuery] int studentId)
//        {
//            try
//            {
//                var result = await _repository.GetStudentHomeworkDetailsAsync(homeworkId, studentId);

//                if (result == null)
//                {
//                    return NotFound("No data found for the given Homework ID and Student ID.");
//                }

//                return Ok(result);
//            }
//            catch (Exception ex)
//            {
//                return StatusCode(500, $"Internal server error: {ex.Message}");
//            }
//        }

//    }
//}
