using DocumentFormat.OpenXml.InkML;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SMSystem.Entity.DatabaseContext;
using SMSystem.Entity.ModelDTO.Homwork;
using SMSystem.Entity.Models;
using SMSystem.Entity.Models.Shared;
using SMSystem.Services.Interfaces;
using SMSystem.Services.Mappers;
using SMSystem.Services.Repository;
using SMSystem.Services.Service.FileServices;
using System.Net;
using System.Security.Claims;

namespace SMSystem.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class HomeworkController : ControllerBase
    {
        private readonly IHomework _repository;
        private readonly IFileService _fileService;
        private readonly ApplicationDbContext _context;
        public HomeworkController(IHomework repository, IFileService fileService, ApplicationDbContext context)
        {

            _repository = repository;
            this._fileService = fileService;
            _context = context;
        }
        [HttpGet("getAll-Homework")]

        public async Task<IActionResult> GetAllHomework(int schoolId, int academicyearId)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var homeworks = await _repository.GetAllAsync(schoolId, academicyearId);
            return Ok(homeworks);
        }
        [HttpGet("getAll-Homework-by/{teacherId}/{classId:int}/{divisionId:int}/{academicyearId:int}")]
        public async Task<IActionResult> GetAllHomeworkByTeacherId(string teacherId, int classId, int divisionId, int academicyearId)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var homeworks = await _repository.GetAllAsyncByTeacherId(teacherId, classId, divisionId, academicyearId);
            if (homeworks == null || !homeworks.Any())
            {
                return NotFound(new { message = "No homework found for the specified teacher." });
            }

            return Ok(homeworks);
        }

        [HttpGet("getAll-Active-Homeworks/{teacherId}/{classId:int}/{divisionId:int}/{subjectId:int}")]
        public async Task<IActionResult> GetAllActiveHomeworkByTeacherId(string teacherId, int classId, int divisionId, int subjectId)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var homeworks = await _repository.GetAllActiveHomeworksAsyncByTeacherId(teacherId, classId, divisionId, subjectId);
            if (homeworks == null || !homeworks.Any())
            {
                return NotFound(new { message = "No homework found for the specified teacher." });
            }

            return Ok(homeworks);
        }

        [HttpGet("getAll-Not-Active-Homeworks/{teacherId}/{classId:int}/{divisionId:int}/{subjectId:int}/{academicyearId:int}")]
        public async Task<IActionResult> GetAlNotAvtiveueHomeworksAsyncByTeacherId(string teacherId, int classId, int divisionId, int subjectId, int academicyearId)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var homeworks = await _repository.GetAllOverdueHomeworksAsyncByTeacherId(teacherId, classId, divisionId, subjectId, academicyearId);
            if (homeworks == null || !homeworks.Any())
            {
                return NotFound(new { message = "No homework found for the specified teacher." });
            }

            return Ok(homeworks);
        }

        [HttpGet("get-Homework-by-TeacherId/{teacherId}/{classId:int}/{divisionId:int}/{homeworkId:int}")]
        public async Task<IActionResult> GetAllHomeworkByTeacherIdandHomeworkId(string teacherId, int classId, int divisionId, int homeworkId)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var homeworks = await _repository.GetHomeworkAsyncByTeacherIdByHomeworkId(teacherId, classId, divisionId, homeworkId);
            if (homeworks == null || !homeworks.Any())
            {
                return NotFound(new { message = "No homework found for the specified teacher." });
            }

            return Ok(homeworks);
        }

        //[HttpGet("get-homework-by-parent/{studentId:int}/{academicyearId:int}")]
        //public async Task<IActionResult> GetHomeworkByParent([FromRoute] int studentId,int academicyearId)
        //{
        //    var homeworks = await _repository.GetStudentHomeworksForParentAsync(studentId,academicyearId);
        //    if (homeworks == null || !homeworks.Any())
        //    {
        //        return NotFound(new { message = "No homework found for the student." });
        //    }
        //    return Ok(homeworks);
        //}


        [HttpGet("getAll-students-List-by-TeacherId/{teacherId}/{classId:int}/{divisionId:int}/{homeworkId:int}")]
        public async Task<IActionResult> GetAllStudentHomeworkAsyncByTeacherIdByHomeworkId(string teacherId, int classId, int divisionId, int homeworkId)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var homeworks = await _repository.GetAllStudentsHomeworkByTeacherIdByHomeworkIdAsync(teacherId, classId, divisionId, homeworkId);
            if (homeworks == null || !homeworks.Any())
            {
                return NotFound(new { message = "No homework found for the specified teacher." });
            }

            return Ok(homeworks);
        }

        [HttpGet("get-homework-by-id/{HomeworkId:int}")]
        public async Task<IActionResult> GetHomeworkById([FromRoute] int HomeworkId)
        {
            var homework = await _repository.GetHomeworkByIdAsync(HomeworkId);
            if (homework == null) return NotFound(new { message = "No data found" });
            var homeworkDTO = homework.ToGetHomework();
            return Ok(homeworkDTO);
        }

        [HttpPost("Add-Homework/")]
        public async Task<IActionResult> CreateHomework([FromForm] CreateHomeworkDTO homeworkDto)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }

                if (homeworkDto.DueDate < DateOnly.FromDateTime(DateTime.UtcNow))
                {
                    return BadRequest(new { message = "Due Date cannot be in the past." });
                }

                if (homeworkDto.DueDate > DateOnly.FromDateTime(DateTime.UtcNow.AddYears(1)))
                {
                    return BadRequest(new { message = "Due Date cannot be more than 1 year in the future." });
                }

                string[] allowedFileExtensions = { ".pdf", ".doc", ".docx", ".txt", ".jpg", ".jpeg", ".png" };
                string descriptionFolderName = $"Homework/";

                // Attempt to save the file
                string createdFileName = null;
                if (homeworkDto.DescriptionFile != null) // ✅ Check if file exists before saving
                {
                    createdFileName = await _fileService.SaveFileAsync(homeworkDto.DescriptionFile, allowedFileExtensions, descriptionFolderName);
                    if (string.IsNullOrEmpty(createdFileName))
                    {
                        return BadRequest(new { message = "File upload failed." });
                    }
                }

                var newHomework = homeworkDto.ToCreateHomework();
                if (!string.IsNullOrEmpty(createdFileName)) //  Only set file path if file is uploaded
                {
                    newHomework.DescriptionFileName = $"Uploads/{descriptionFolderName}/{createdFileName}";
                }

                string teacherId = homeworkDto.TeacherId;

                if (string.IsNullOrEmpty(teacherId))
                {
                    return BadRequest(new { message = "Teacher ID could not be found." });
                }

                var createdHomework = await _repository.CreateHomeworkAsync(newHomework, teacherId);
                if (createdHomework is null)
                {
                    return NotFound(new { message = "Please check that the fields are valid." });
                }

                return Ok(createdHomework.ToGetHomework());
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, new { message = ex.Message });
            }
        }


        [HttpGet("GetHomeworkofTeacher")]
        public async Task<IActionResult> GetHomeworkByTeacher(string teacherId, int academicYearId)
        {
            var homeworkDetails = await _context.Homework
                .Where(h => h.TeacherId == teacherId && h.academicyearId == academicYearId)
                .Include(h => h.Subject)
                .Include(h => h.Class)
                .Include(h => h.Division)
                .Select(h => new
                {
                    h.HomeworkId,
                    h.DescriptionText,
                    h.DueDate,
                    ClassName = h.Class != null ? h.Class.Name : "Unknown",
                    DivisionName = h.Division != null ? h.Division.Name : "Unknown",
                    SubjectName = h.Subject != null ? h.Subject.Name : "Unknown",
                    SubjectTypeName = h.Subject != null ? h.Subject.SubjectType.ToString() : "Unknown"
                })
                .ToListAsync();

            if (!homeworkDetails.Any())
            {
                return NotFound("No homework found for the given TeacherId and AcademicYearId.");
            }

            return Ok(homeworkDetails);
        }

        [HttpPut("update-Homework/{HomeworkId:int}")]
        public async Task<IActionResult> UpdateHomework([FromRoute] int HomeworkId, [FromForm] CreateHomeworkDTO homeworkDto)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }

                // ✅ Validate Due Date
                if (homeworkDto.DueDate < DateOnly.FromDateTime(DateTime.UtcNow))
                {
                    return BadRequest(new { message = "Due Date cannot be in the past." });
                }

                if (homeworkDto.DueDate > DateOnly.FromDateTime(DateTime.UtcNow.AddYears(1)))
                {
                    return BadRequest(new { message = "Due Date cannot be more than 1 year in the future." });
                }

                string[] allowedFileExtensions = { ".pdf", ".doc", ".docx", ".txt", ".jpg", ".jpeg", ".png" };
                string descriptionFolderName = $"Homework/";
                string? createdFileName = null;

                // ✅ Save new file if provided
                if (homeworkDto.DescriptionFile != null)
                {
                    createdFileName = await _fileService.SaveFileAsync(homeworkDto.DescriptionFile, allowedFileExtensions, descriptionFolderName);
                }

                var updatedHomework = homeworkDto.ToCreateHomework();

                // ✅ Use the new file if uploaded, otherwise keep the old one
                updatedHomework.DescriptionFileName = createdFileName != null
                    ? $"Uploads/{descriptionFolderName}/{createdFileName}"
                    : null; // null means keep the old file

                var homework = await _repository.UpdateHomeworkAsync(HomeworkId, updatedHomework);

                if (homework == null)
                {
                    return NotFound(new { message = "Homework not found." });
                }

                return Ok(homework.ToGetHomework());
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
            }
        }

        [HttpDelete("delete-homework/{HomeworkId:int}")]
        public async Task<IActionResult> DeleteHomework([FromRoute] int HomeworkId)
        {
            try
            {
                var homeworkData = await _repository.DeleteHomeworkAsync(HomeworkId);
                if (homeworkData == null)
                    return NotFound(new { message = "No data found for the given ID." });

                return Ok(new { message = "Homework deleted successfully." });
            }
            catch (DbUpdateException ex) when (
                ex.InnerException?.Message.Contains("FK_HomeworkCorrections_Homework_HomeworkId") == true)
            {
                return BadRequest(new
                {
                    message = "Cannot delete homework because a student has already submitted it."
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    message = "An unexpected error occurred.",
                    error = ex.InnerException?.Message ?? ex.Message
                });
            }
        }


        //Homework Correction controller CRUD


        [HttpGet("GetAllHomeworkCorrection")]
        public async Task<IActionResult> GetAllHomeworkCorrections(int schoolId, int academicyearId)
        {
            var homeworkCorrections = await _repository.GetAllHomeworkCorrectionsAsync(schoolId, academicyearId);
            return Ok(homeworkCorrections);
        }
        [HttpGet("get-HomeworkCorrection-by-id/{CorrectionId}")]
        public async Task<IActionResult> GetHomeworkCorrectionById([FromRoute] int CorrectionId)
        {
            var homeworkCorrection = await _repository.GetHomeworkCorrectionByIdAsync(CorrectionId); ;
            if (homeworkCorrection == null) return NotFound(new { message = "No data found" });
            var homeworkCorrectionDTO = homeworkCorrection.ToGetHomeworkCorrection();
            return Ok(homeworkCorrectionDTO);
        }


        [HttpGet("get-All-Uploaded-Homework-by-teacher-id/{TeacherId}/{ClassId:int}/{DivisionId:int}/{HomeworkId:int}")]
        public async Task<IActionResult> GetUploadHomeworkByTeacherId([FromRoute] string TeacherId, [FromRoute] int ClassId, [FromRoute] int DivisionId, int HomeworkId)



        {
            try
            {
                var corrections = await _repository.GetAllUploadHomeworksByTeacherIdAsync(TeacherId, ClassId, DivisionId, HomeworkId);
                return Ok(corrections);
            }
            catch (Exception ex)
            {

                return StatusCode(500, ex.Message);
            }
        }


        [HttpGet("Get-Uploaded-homework-Not-Corrected-By-TeacherId-by-HomeworkId/{teacherId}/{classId}/{divisionId}/{homeworkId}")]
        public async Task<IActionResult> GetUploadHomeworksByTeacherId(
           string teacherId, int classId, int divisionId, int homeworkId)
        {
            try
            {
                var corrections = await _repository.GetUploadHomeworksByStudentByTeacherIdAsync(teacherId, classId, divisionId, homeworkId);
                return Ok(corrections);
            }
            catch (Exception ex)
            {

                return StatusCode(500, ex.Message);
            }
        }



        [HttpGet("Get-Uploaded-homework-Corrected-By-TeacherId-by-HomeworkId/{teacherId}/{classId}/{divisionId}/{homeworkId}")]
        public async Task<IActionResult> GetUploadHomeworksCorrectedByTeacherIdAsync(
           string teacherId, int classId, int divisionId, int homeworkId)
        {
            try
            {
                var corrections = await _repository.GetUploadHomeworksCorrectedByTeacherIdAsync(teacherId, classId, divisionId, homeworkId);
                return Ok(corrections);
            }
            catch (Exception ex)
            {

                return StatusCode(500, ex.Message);
            }
        }

        [HttpGet("get-Not-Submitting-Students-by-teacher-id/{TeacherId}/{ClassId:int}/{DivisionId:int}/{HomeworkId:int}")]
        public async Task<IActionResult> GetNotSubmittingByTeacherId([FromRoute] string TeacherId, [FromRoute] int ClassId, [FromRoute] int DivisionId, [FromRoute] int HomeworkId)
        {
            var studentsNotSubmitting = await _repository.GetStudentsNotSubmittingHomeworkAsync(TeacherId, ClassId, DivisionId, HomeworkId);

            if (studentsNotSubmitting == null || !studentsNotSubmitting.Any())
            {
                return Ok(new { message = "All students have submitted their homework for the specified teacher." });
            }

            // Return the DTOs directly since they are already in the correct format.
            return Ok(studentsNotSubmitting);
        }


        [HttpPut("update-HomeworkCorrection-TeacherId")]
        public async Task<IActionResult> UpdateHomeworkCorrection([FromForm] CreateUpdateHomeworkcorrectionDTO correctionDto)
        {


            var newHomeworkCorrection = correctionDto.ToUpdateHomeworkCorrection();

            var homeworkCorrection = await _repository.UpdateHomeworkCorrectionAsync(newHomeworkCorrection);
            if (homeworkCorrection == null) return NotFound(new { message = "Homework Correction not found." });


            return Ok(homeworkCorrection.ToGetHomeworkCorrectionUpdate());
        }
        [HttpGet("GetStudentHomeworkCorrection")]
        public async Task<IActionResult> GetStudentHomeworkCorrection(int studentId, int homeworkId)
        {
            // Fetch student details
            var student = await _context.Students
                .Where(s => s.StudentId == studentId)
                .Select(s => new
                {
                    s.StudentId,
                    StudentName = $"{s.FirstName} {s.MiddelName} {s.LastName}".Trim()
                })
                .FirstOrDefaultAsync();

            if (student == null)
                return NotFound("Student not found");

            // Fetch homework correction details
            var correction = await _context.HomeworkCorrections
                .Where(hc => hc.StudentId == studentId && hc.HomeworkId == homeworkId)
                .Select(hc => new
                {
                    hc.HWCorectionId,
                    Status = hc.Status.ToString(), // Convert Enum to String
                    ReviewStatus = hc.Reviewstatus.ToString(), // Convert Enum to String
                    hc.Remarks
                })
                .FirstOrDefaultAsync();

            if (correction == null)
            {
                return Ok(new
                {
                    student.StudentId,
                    student.StudentName,
                    Status = "Pending",
                    ReviewStatus = "",
                    Remarks = ""
                });
            }

            // Response with student and correction details
            var response = new
            {
                student.StudentId,
                student.StudentName,
                correction.HWCorectionId,
                correction.Status,
                correction.ReviewStatus,
                correction.Remarks
            };

            return Ok(response);
        }


        [HttpGet("Homework-Correction-status-Update-View/{teacherId}/{homeworkCorrectionId:int}")]
        public async Task<IActionResult> GettHomeworksStatusUpdate([FromRoute] string teacherId, [FromRoute] int homeworkCorrectionId)
        {
            try
            {
                // Call the repository method using the correct parameter types
                var studentHomeworks = await _repository.GetHomeworkCorrectionStatusUpdateAsync(teacherId, homeworkCorrectionId);


                // Handle the case when no homeworks are found
                if (studentHomeworks == null)
                {
                    return NotFound("No homeworks found for the specified student.");
                }

                // Return 200 OK with the homework status
                return Ok(studentHomeworks);
            }
            catch (Exception ex)
            {
                // Handle unexpected errors
                return StatusCode(500, "Internal server error: " + ex.Message);
            }
        }


        [HttpDelete("Delete-HomeworkCorrection/{CorrectionId}")]
        public async Task<IActionResult> DeleteHomeworkCorrection([FromRoute] int CorrectionId)
        {
            var existingHomeworkCorrection = await _repository.GetHomeworkCorrectionByIdAsync(CorrectionId);
            if (existingHomeworkCorrection == null)
            {
                return NotFound(new { message = $"Homework Correction with ID {CorrectionId} not found." });
            }
            var result = await _repository.DeleteHomeworkCorrectionAsync(CorrectionId);
            if (!result)
            {
                return BadRequest(new { message = "Could not delete homework correction." });
            }
            return Ok(new { message = $"Homework Correction with ID {CorrectionId} deleted successfully." });
        }

        //*****************************************************STUDENT SIDE*******************************************************//




        //1-GETTING-HOMEWORK- BY STUDENT//

        [HttpGet("Get-Homeworks-by-StudentId/{studentId:int}")]
        public async Task<IActionResult> GetStudentHomeworks([FromRoute] int studentId, [FromQuery] DateOnly? startDate = null, [FromQuery] DateOnly? endDate = null)
        {
            try
            {
                var studentHomeworks = await _repository.GetStudentHomeworksAsync(studentId, startDate, endDate);

                if (studentHomeworks == null || !studentHomeworks.Any())
                {
                    return NotFound("No homeworks found for the specified student.");
                }

                return Ok(studentHomeworks);
            }
            catch (Exception ex)
            {
                return StatusCode(500, "Internal server error: " + ex.Message);
            }
        }


        [HttpGet("Get-All-Homeworks-by-StudentId-SubjectId/{studentId:int}/{subjectId:int}/{academicyearId:int}")]
        public async Task<IActionResult> GetStudentHomeworksBySubjectId([FromRoute] int studentId, [FromRoute] int subjectId, [FromRoute] int academicyearId)
        {
            try
            {
                var studentHomeworks = await _repository.GetStudentHomeworksBySubjectIdAsync(studentId, subjectId, academicyearId);
                if (studentHomeworks == null || !studentHomeworks.Any())
                {
                    return NotFound("No homeworks found for the specified student.");
                }

                return Ok(studentHomeworks);
            }
            catch (Exception ex)
            {

                return StatusCode(500, "Internal server error: " + ex.Message);
            }
        }

        [HttpGet("Get-All-Not-Submitting-Homeworks-by-StudentId-SubjectId/{studentId:int}/{subjectId:int}/{academicyearId:int}")]
        public async Task<IActionResult> GetNotSubmittingStudentHomeworksBySubjectId([FromRoute] int studentId, [FromRoute] int subjectId, [FromRoute] int academicyearId)
        {
            try
            {
                var studentHomeworks = await _repository.GetNotSubmittingStudentHomeworksBySubjectIdAsync(studentId, subjectId, academicyearId);
                if (studentHomeworks == null || !studentHomeworks.Any())
                {
                    return NotFound("No homeworks found for the specified student.");
                }

                return Ok(studentHomeworks);
            }
            catch (Exception ex)
            {

                return StatusCode(500, "Internal server error: " + ex.Message);
            }
        }

        //2-HOMEWORK UPLOAD BY STUDENT//
        [HttpPost("Homework-Upload-by-Student")]
        public async Task<IActionResult> CreateHomeworkCorrection([FromForm] CreateHomeworkCorrectionDTO homeworkCorrectionDTO)
        {
            string[] allowedFileExtensions = { ".pdf", ".doc", ".docx", ".txt", ".jpeg", ".jpg" };
            string descriptionFolderName = "HomeworkCorrections/";
            string? savedFilePath = null;

            try
            {
                if (homeworkCorrectionDTO.SubmittedFile != null && homeworkCorrectionDTO.SubmittedFile.Length > 0)
                {
                    savedFilePath = await _fileService.SaveFileAsync(
                        homeworkCorrectionDTO.SubmittedFile,
                        allowedFileExtensions,
                        descriptionFolderName
                    );
                }

                var newHomework = homeworkCorrectionDTO.ToCreateHomeworkCorrection();

                if (!string.IsNullOrEmpty(savedFilePath))
                {
                    newHomework.SubmittedFileName = $"/Uploads/{descriptionFolderName}/{savedFilePath}";
                }

                var createdHomework = await _repository.CreateHomeworkUploadAsync(newHomework);

                if (createdHomework == null)
                {
                    return NotFound(new { message = "Homework correction could not be created." });
                }

                return Ok(createdHomework.ToGetHomeworkCorrection());
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    message = ex.GetBaseException().Message,
                    stackTrace = ex.GetBaseException().StackTrace
                });
            }

        }



        [HttpGet("Homework-Correction-status-of-Student{studentId:int}/")]
        public async Task<IActionResult> GetStudentHomeworksStatus([FromRoute] int studentId)
        {
            try
            {
                var studentHomeworks = await _repository.GetAllHomeworkCorrectionsStatusOfStudentAsync(studentId);
                if (studentHomeworks == null || !studentHomeworks.Any())
                {
                    return NotFound("No homeworks found for the specified student.");
                }

                return Ok(studentHomeworks); // Return 200 OK with the list of homeworks
            }
            catch (Exception ex)
            {

                return StatusCode(500, "Internal server error: " + ex.Message);
            }
        }

        [HttpGet("Homework-Correction-status-of-Student-By-SubjectId{studentId:int}/{subjectId:int}")]
        public async Task<IActionResult> GetStudentHomeworksStatusBySubjectId([FromRoute] int studentId, [FromRoute] int subjectId)
        {
            try
            {
                var studentHomeworks = await _repository.GetAllHomeworkCorrectionsStatusOfStudentBySubjectIdAsync(studentId, subjectId);
                if (studentHomeworks == null || !studentHomeworks.Any())
                {
                    return NotFound("No homeworks found for the specified student.");
                }

                return Ok(studentHomeworks);
            }
            catch (Exception ex)
            {

                return StatusCode(500, "Internal server error: " + ex.Message);
            }
        }
        [HttpGet("Search-by-TeacherId")]
        public async Task<IActionResult> SearchHomeworks(
            [FromQuery] string teacherId,
            [FromQuery] int classId,
            [FromQuery] int divisionId,
            [FromQuery] int subjectId,
            [FromQuery] DateOnly dueDate,
            [FromQuery] string text = null,
            [FromQuery] string searchTerm = null,
            [FromQuery] string sortBy = "DueDate",
            [FromQuery] bool ascending = true)
        {
            // Call the service method to search homeworks
            var homeworks = await _repository.SearchHomeworksAsyncByTeacherId(
                teacherId,
                classId,
                divisionId,
                subjectId,
                dueDate,
                text,
                searchTerm,
                sortBy,
                ascending);

            // Return the result as a JSON response
            return Ok(homeworks);
        }
        [HttpGet("GetHomeworkDetails")]
        public async Task<IActionResult> GetHomeworkDetails(int homeworkId)
        {
            // Fetch homework details along with related entities
            var homework = await _context.Homework
                .Include(h => h.Subject)
                .Include(h => h.Class)
                .Include(h => h.Division)
                .Include(h => h.Teacher)
                .FirstOrDefaultAsync(h => h.HomeworkId == homeworkId);

            if (homework == null)
                return NotFound("Homework not found");

            // Get classId and divisionId from homework
            int classId = homework.classId;
            int divisionId = homework.DivisionId;

            // Get students from the class and division
            var studentsWithCorrections = await _context.Students
                .Where(s => s.ClassId == classId && s.DivisionId == divisionId && !s.IsDeleted)
                .Select(student => new
                {
                    student.StudentId,
                    StudentName = $"{student.FirstName} {student.MiddelName} {student.LastName}".Trim(),
                    student.RollNo,
                    ClassName = student.Class.Name,
                    DivisionName = student.Division.Name,
                    DueDate = homework.DueDate, //  Include Due Date in Student Details
                    Correction = _context.HomeworkCorrections
                        .Where(hc => hc.HomeworkId == homeworkId && hc.StudentId == student.StudentId)
                        .Select(hc => new
                        {
                            hc.HWCorectionId,
                            Status = hc.Status.ToString(), // Convert Enum to String
                            ReviewStatus = hc.Reviewstatus.ToString(), // Convert Enum to String
                            hc.Remarks,
                           submitmode= hc.submitmode.ToString()
                        })
                        .FirstOrDefault()
                })
                .ToListAsync();

            // Create response
            var response = new
            {
                HomeworkDetails = new
                {
                    homework.HomeworkId,
                    homework.DueDate, // Include Due Date
                    ClassName = homework.Class?.Name ?? "Unknown",
                    DivisionName = homework.Division?.Name ?? "Unknown",
                    SubjectName = homework.Subject?.Name ?? "Unknown",
                    TeacherName = homework.Teacher != null ? $"{homework.Teacher.FirstName} {homework.Teacher.MiddleName} {homework.Teacher.LastName}".Trim() : "Unknown"
                },
                Students = studentsWithCorrections.Select(s => new
                {
                    s.StudentId,
                    s.StudentName,
                    s.RollNo,
                    s.ClassName,
                    s.DivisionName,
                    s.DueDate,
                    HWCorrectionId = s.Correction?.HWCorectionId, // Correction ID (if present)
                    Status = s.Correction?.Status ?? "Pending", // Default "Not Submitted" if no correction found
                    ReviewStatus = s.Correction?.ReviewStatus, // Default "Not Reviewed" if no correction found
                    Remarks = s.Correction?.Remarks ?? "",
                    submitmode=s.Correction?.submitmode,

                }).ToList()
            };

            return Ok(response);
        }
        [HttpGet("GetStudentHomeworkDetails")]
        public async Task<IActionResult> GetStudentHomeworkDetails(int studentId, int homeworkId)
        {
            // Fetch student details along with class and division
            var student = await _context.Students
                .Include(s => s.Class)
                .Include(s => s.Division)
                .FirstOrDefaultAsync(s => s.StudentId == studentId);

            if (student == null)
                return NotFound("Student not found");

            // Fetch homework details from Homework table
            var homework = await _context.Homework
                .Where(h => h.HomeworkId == homeworkId)
                .Select(h => new
                {
                    h.HomeworkId,
                    h.DueDate,
                    AssignedDate = h.CreatedDate, // Assuming CreatedAt is the assigned date
                    h.DescriptionText,
                    h.DescriptionFileName,
                    SubjectName = h.Subject.Name,
                    SubjectTypeName = h.Subject.SubjectType.ToString(),
                })
                .FirstOrDefaultAsync();

            if (homework == null)
                return NotFound("Homework not found");

            // Check if correction record exists
            var correctionExists = await _context.HomeworkCorrections
                .AnyAsync(hc => hc.HomeworkId == homeworkId && hc.StudentId == studentId);

            // Fetch homework correction details
            var correction = await _context.HomeworkCorrections
                .Where(hc => hc.HomeworkId == homeworkId && hc.StudentId == studentId)
                .Select(hc => new
                {
                    hc.SubmittedAt,
                    hc.SubmittedFileName,
                    Status = hc.Status.ToString(), // Convert Enum to String
                    ReviewStatus = hc.Reviewstatus.ToString(), // Convert Enum to String
                    hc.Remarks
                })
                .FirstOrDefaultAsync();

            // Log correction details for debugging
            Console.WriteLine($"Correction Exists: {correctionExists}");
            Console.WriteLine($"Correction: {correction}");

            var response = new
            {
                StudentDetails = new
                {
                    student.StudentId,
                    StudentName = $"{student.FirstName} {student.MiddelName} {student.LastName}".Trim(),
                    student.RollNo,
                    AdmissionNo = $"{student.AdmissionPrefix}{student.AdmissionNumber}",

                    DateOfBirth = student.dob,
                    ClassName = student.Class?.Name ?? "Unknown",
                    DivisionName = student.Division?.Name ?? "Unknown",
                    Address = student.Address,
                    Phone = student.Mobile,
                    Email = student.Email ?? "N/A",
                    image = student.ProfileImageName,
                },
                HomeworkDetails = new
                {
                    homework.HomeworkId,
                    homework.SubjectName,
                    homework.SubjectTypeName,
                    homework.DueDate,
                    homework.AssignedDate,
                    homework.DescriptionText,
                    homework.DescriptionFileName,
                    SubmittedDate = correction?.SubmittedAt,
                    SubmittedFileName = correction?.SubmittedFileName,
                    Status = correction?.Status ?? "Pending",
                    ReviewStatus = correction?.ReviewStatus,
                    Remarks = correction?.Remarks ?? ""
                }
            };

            return Ok(response);
        }


        [HttpGet("filter-homework")]
        public async Task<IActionResult> FilterHomework(
            [FromQuery] string teacherId,
            [FromQuery] int? classId,
            [FromQuery] int? divisionId,
            [FromQuery] int? subjectId,
            [FromQuery] string? descriptionKeyword,
            [FromQuery] DateOnly? dueDate,
            [FromQuery] int pageIndex = 1,
            [FromQuery] int pageSize = 10)
        {
            var result = await _repository.FilterHomeworkAsync(
                teacherId, classId, divisionId, subjectId, descriptionKeyword, dueDate, pageIndex, pageSize);

            return Ok(result);
        }
        [HttpPost("send-homework-notification")]
        public async Task<IActionResult> SendHomeworkNotification([FromBody] CreateNotificationDTO dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var success = await _repository.SendHomeworkNotificationAsync(dto);

            if (!success)
                return NotFound("Either the homework or student does not exist.");
            return Ok(new { message = "Notification sent successfully." });

        }
        [HttpGet("homework-summary-of-teacher")]
        public async Task<IActionResult> GetHomeworkSummary(string teacherId, int classId, int divisionId)
        {
            var result = await _repository.GetHomeworkStatsSummaryAsync(teacherId, classId, divisionId);
            return Ok(result);
        }

        [HttpGet("homework-details-of-teacher")]
        public async Task<IActionResult> Gethomeworkdetails(int homeworkId)
        {
            var result = await _repository.GetHomeworkDetailsAsync(homeworkId);
            return Ok(result);
        }

        [HttpGet("get-student-homework-count/{studentId:int}")]
        public async Task<IActionResult> GetStudentHomeworkCount([FromRoute] int studentId)
        {
            try
            {
                var result = await _repository.GetStudentHomeworkCountAsync(studentId);
                if (result == null || !result.Any())
                    return NotFound(new { message = "No homework records found for this student." });

                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, new { message = ex.Message });
            }
        }

    }
}




