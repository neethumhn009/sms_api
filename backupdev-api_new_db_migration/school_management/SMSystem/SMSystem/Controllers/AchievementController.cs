using Microsoft.AspNetCore.Mvc;
using SMSystem.Services.Service.FileServices;
using SMSystem.Entity.DatabaseContext;

using SMSystem.Entity.ModelDTO.AchievementDTO;
using SMSystem.Entity.Models;
using SMSystem.Mappers;
using SMSystem.Services.Interfaces;
using SMSystem.Services.Mappers;
using SMSystem.Services.Repository;

using System.Linq;
using Microsoft.EntityFrameworkCore;



namespace SMSystem.Controllers
{
    [Route("api/[controller]")]
    [ApiController]

    public class AchievementController : ControllerBase
    {
        private readonly IFileService _fileService;
        private readonly ApplicationDbContext _context;
        private readonly AchievementInterface _achievementinterface;

        public AchievementController(IFileService fileService, ApplicationDbContext context, AchievementInterface achievementinterface)
        {
            _fileService = fileService;
            _context = context;
            _achievementinterface = achievementinterface;
        }
        [HttpPost("create-achievements")]
        public async Task<IActionResult> createachievements([FromForm] CreateachievementDTO achieveDTO)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            try
            {
                var convertedachieve = achieveDTO.ToCreateachievementDTO();
                // Validate file presence and size
                if (achieveDTO.acheivementcertificates != null && Request.Form.Files.Count > 0)
                {
                    if (achieveDTO.acheivementcertificates != null && achieveDTO.acheivementcertificates?.Length > 2 * 1024 * 1024)
                    {
                        return StatusCode(StatusCodes.Status400BadRequest, new { message = "Birth Certificate size should not exceed 2 MB" });
                    }

                    string[] allowedFileExtentions = [".pdf",".jpeg",".png",".doc",".jpg"];
                    string folderName = $"Achievement_Certificate/{achieveDTO.achievementName}";
                    string createdImageName = await _fileService.SaveFileAsync(achieveDTO.acheivementcertificates!, allowedFileExtentions, folderName);
                    convertedachieve.AchievementCertificates = $"/Uploads/{folderName}/{createdImageName}";
                    // Check if file saving failed
                    if (createdImageName == null) return BadRequest(new { message = $"Only {string.Join(", ", allowedFileExtentions)} are allowed for Achievement Certificate" });
                }

                var newachieve = await _achievementinterface.Createachievementasync(convertedachieve);
                if (newachieve == null)
                {
                    // Return Conflict status if the assignment already exists
                    return Conflict(new { message = "Please check the field" });
                }

                return Ok(newachieve.ToGetachievementDTO());

            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { Message = ex.Message });
            }
        }
        private bool IsValidFileExtension(string fileName, string[] allowedExtensions)
        {
            var extension = Path.GetExtension(fileName).ToLowerInvariant();
            return allowedExtensions.Contains(extension);
        }

        [HttpGet("get-acheivements-of-student/{studentId}/{schoolId}/{academicyearId}")]
        public async Task<IActionResult> GetAchievements(int studentId, int schoolId, int academicyearId)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            try
            {
                var studentacheives = await _achievementinterface.GetStudentsWithAchievementsByIdAsync(studentId, schoolId, academicyearId);

                if (studentacheives == null || !studentacheives.Any())
                {
                    return NotFound("No achievements found for the given criteria.");
                }

                var achievementDto = studentacheives.ToStudentAchievementsDTO();
                return Ok(achievementDto);
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { Message = ex.Message });
            }
        }

        [HttpPut("update-acheivement/{acheivementId:int}")]
        public async Task<IActionResult> UpdateAchievement([FromRoute] int acheivementId, [FromForm] CreateachievementDTO modelDto)
        {

            if (!ModelState.IsValid)
            {
                return BadRequest(new { message = ModelState });
            }
            try
            {
                var convertedAchievement = modelDto.ToCreateachievementDTO();
                if (modelDto.acheivementcertificates != null && Request.Form.Files.Count > 0)
                {
                    if (modelDto.acheivementcertificates != null && modelDto.acheivementcertificates?.Length > 2 * 1024 * 1024)
                    {
                        return StatusCode(StatusCodes.Status400BadRequest, new { message = "Achievement Certificate size should not exceed 2 MB" });
                    }

                    string[] allowedFileExtentions = [".pdf",".jpeg", ".png", ".doc",".jpg"];
                    string folderName = $"Achievement_Certificate/{modelDto.achievementName}";
                    string createdImageName = await _fileService.SaveFileAsync(modelDto.acheivementcertificates!, allowedFileExtentions, folderName);
                    convertedAchievement.AchievementCertificates = $"/Uploads/{folderName}/{createdImageName}";
                    // Check if file saving failed
                    if (createdImageName == null) return BadRequest(new { message = $"Only {string.Join(", ", allowedFileExtentions)} are allowed for Achievement Certificate" });
                }

                var updatedAchievement = await _achievementinterface.UpdateAchievement(acheivementId, convertedAchievement);
                if (updatedAchievement == null)
                {
                    return NotFound(new { message = "Achievement data is not found" });
                }
                return Ok(updatedAchievement.ToGetachievementDTO());
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status400BadRequest, new { message = ex.Message });
            }
        }

        [HttpDelete("delete-achievement/{acheivementId:int}")]
        public async Task<IActionResult> deleteachievements(int acheivementId)
        {

            try
            {
                var result = await _achievementinterface.DeleteAchievement(acheivementId);
                if (result == null)
                {
                    return NotFound(new { message = "Data not found" });
                }

                return Ok(new { message = result });
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status400BadRequest, new { message = ex.Message });
            }

        }

        [HttpGet("get-achievements-of-students-of-classteacher/{teacherId}")]
        public async Task<IActionResult> GetStudentsachievementsbyclassteacher(string teacherId)
        {
            var achievements = await _achievementinterface.GetStudentsByTeachersIdAsync(teacherId);

            if (achievements == null || !achievements.Any())
            {
                return NotFound(new { message = "No achievements found for this teacher's students." });
            }

            return Ok(achievements);
        }
        [HttpGet("Get-Achievement-By-Class-Division")]
        public async Task<IActionResult> GetAchievementsbyclass(int classId, int divisionId, int schoolId)
        {
            var achievements = await _achievementinterface.GetStudentAchievementsAsync(classId, divisionId, schoolId);

            if (achievements == null || !achievements.Any())
                return NotFound("No achievements found.");

            // Use the correct method reference
            var achievementDTOs = achievements.Select(sa => sa.ToFilterAchievementDTO()).ToList();

            return Ok(achievementDTOs);
        }
        [HttpGet("Get-achievement-By-Class-Division-AcademicYear")]
        public async Task<IActionResult> GetAchievementsByAcademicYear(int classId, int divisionId, int academicYearId, int schoolId)
        {
            var achievements = await _achievementinterface.GetStudentAchievementsByAcademicYearAsync(classId, divisionId, academicYearId, schoolId);

            if (achievements == null || !achievements.Any())
                return NotFound("No achievements found for the given criteria.");

            // Convert entities to DTOs
            var achievementDTOs = achievements.Select(sa => sa.ToFilterAchievementDTO()).ToList();

            return Ok(achievementDTOs);
        }
        [HttpGet("GetStudentAchievements")]
        public async Task<IActionResult> GetStudentAchievements(int studentId, int academicYearId, int schoolId)
        {
            try
            {
                var student = await _context.Students.FirstOrDefaultAsync(s => s.StudentId == studentId);
                if (student == null)
                    return NotFound("StudentId is not found.");

                var school = await _context.Schools.FirstOrDefaultAsync(s => s.Id == schoolId);
                if (school == null)
                    return NotFound("SchoolId is not found.");

                var academicYear = await _context.AcademicYear.FirstOrDefaultAsync(a => a.AcademicYearId == academicYearId);
                if (academicYear == null)
                    return NotFound("AcademicYearId is not found.");

                var achievements = await _context.studentachievement
                    .Where(a => a.students_id == studentId && a.academicyearId == academicYearId && a.schoolId == schoolId)
                    .Select(a => new
                    {
                        a.achievement_Id,
                        a.achievementName,
                        a.achievementdetails,
                        a.achievementdate,
                        a.AchievementCertificates
                    })
                    .ToListAsync();

                if (achievements == null || achievements.Count == 0)
                    return NotFound("No achievements found for the given criteria.");

                return Ok(achievements);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal Server Error: {ex.Message}");
            }
        }
        [HttpGet("Getstudentsofclassteacher/{teacherId}")]
        public async Task<IActionResult> Getstudentsbyteacher(string teacherId)
        {
            try
            {
                var studentsclassteacher = await _achievementinterface.GetStudentsByTeacherIdAsync(teacherId);
                if (studentsclassteacher == null)
                {
                    return NotFound("No students found for teacher");

                }
                return Ok(studentsclassteacher);

            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, new { message = ex.Message });
            }

        }
        [HttpGet("GetstudentIdclassbystudentname")]
        public async Task<IActionResult> getstudentdetailbyname(string studentname)
        { try
            {
                var students = await _achievementinterface.GetstudentIdclass(studentname);
                if (students == null)
                {
                    return NotFound("details for student not found");
                }
                return Ok(students);
            }
            catch (Exception ex)  {return StatusCode(StatusCodes.Status500InternalServerError, new { message = ex.Message });
            }
        }

    }
}
