using Microsoft.AspNetCore.Mvc;
using SMSystem.Services.Interfaces;
using SMSystem.Services.Mappers;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace SMSystem.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BirthdayController : ControllerBase
    {
        private readonly BirthdayInterface _birthdayInterface;

        public BirthdayController(BirthdayInterface birthdayInterface)
        {
            _birthdayInterface = birthdayInterface;
        }

        [HttpGet("by-date-of-birth/{schoolId:int}")]
        public async Task<IActionResult> GetStudentsByDateOfBirth(int schoolId, DateTime dateOfBirth)
        {
            if (schoolId <= 0)
                return BadRequest("Invalid school ID.");

            if (dateOfBirth == default)
                return BadRequest("Invalid date of birth.");

            var students = await _birthdayInterface.GetStudentsBydobAsync(schoolId, dateOfBirth);

            if (!students.Any())
                return NotFound("No students found with the specified criteria.");

            return Ok(students.Select(s => s.ToGetBirthdayDto()));
        }

        [HttpGet("by-teacher-class/{classId:int}")]
        public async Task<IActionResult> GetStudentsByTeacherClassId(int classId, DateTime dateOfBirth)
        {
            if (classId <= 0)
                return BadRequest("Invalid class ID.");

            if (dateOfBirth == default)
                return BadRequest("Invalid date of birth.");

            var students = await _birthdayInterface.GetStudentsdobByTeacherClassIdAsync(classId, dateOfBirth);

            if (!students.Any())
                return NotFound("No students found with the specified criteria.");

            return Ok(students.Select(s => s.ToGetBirthdayDto()));
        }

        [HttpGet("by-parent/{parentId}")]
        public async Task<IActionResult> GetStudentsByParentId(string parentId, DateTime dateOfBirth)
        {
            if (string.IsNullOrWhiteSpace(parentId))
                return BadRequest("Parent ID cannot be null or empty.");

            if (dateOfBirth == default)
                return BadRequest("Invalid date of birth.");

            var students = await _birthdayInterface.GetStudentsdobByParentIdAsync(parentId, dateOfBirth);

            if (!students.Any())
                return NotFound("No students found with the specified criteria.");

            return Ok(students.Select(s => s.ToGetBirthdayDto()));
        }

        [HttpGet("birthday-messages/{schoolId:int}")]
        public async Task<IActionResult> GetBirthdayMessages(int schoolId)
        {
            if (schoolId <= 0)
                return BadRequest("Invalid school ID.");

            var students = await _birthdayInterface.GetTodaysBirthdaysAsync(schoolId);

            if (!students.Any())
                return NotFound("No birthdays found for today.");

            var messages = students.Select(s => s.ToBirthdayMessageDto());
            return Ok(messages);
        }

    }
}
