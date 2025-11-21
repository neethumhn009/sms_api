using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using NuGet.Protocol.Core.Types;
using SMSystem.Entity.DatabaseContext;
using SMSystem.Entity.ModelDTO.AssignTeacherDTO;
using SMSystem.Entity.Models;
using SMSystem.Entity.Security;
using SMSystem.Repository;
using SMSystem.Services.Interfaces;
using SMSystem.Services.Mappers;
using SMSystem.Services.Repository;
using System.Collections.Generic;
using System.Threading.Tasks;
using static SMSystem.Controllers.AssignTeacherController;

namespace SMSystem.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AssignTeacherController : ControllerBase
    {
        private readonly ApplicationDbContext _context;
        private readonly AssignteacherInterface _assignteacherInterface;

        public AssignTeacherController(ApplicationDbContext context, AssignteacherInterface assignteacherInterface)
        {
            _context = context;
            _assignteacherInterface = assignteacherInterface;
        }

        [HttpPost("create-assignteacher")]
        public async Task<IActionResult> CreateAssignTeacher([FromBody] CreateAssignDTO assignDTO)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            try
            {
                // Process assignments
                var newAssignments = await _assignteacherInterface.CreateAssignTeacherAsync(assignDTO);

                // Group and format the response
                var response = newAssignments.ToGetAssignTeacherResponse();

                return Ok(response);
            }
            catch (Exception ex)
            {
                return Conflict(new { message = ex.Message });
            }
        }
        [HttpGet("GetGroupedAssignedClassTeachersBySchool/{schoolId}")]
        public async Task<IActionResult> GetGroupedAssignedClassTeachersBySchool(int schoolId)
        {
            var assignedTeachers = await _assignteacherInterface.GetAssignedClassTeachersBySchoolAsync(schoolId);
            if (assignedTeachers == null || !assignedTeachers.Any())
                return NotFound($"No assigned class teachers found for school with ID {schoolId}.");

            return Ok(assignedTeachers);
        }
        [HttpGet("{assignTeacherId}")]
        public async Task<IActionResult> GetAssignTeacherByAssignTeacherId(int assignTeacherId)
        {
            var result = await _assignteacherInterface.GetAssignTeacherByAssignTeacherIdAsync(assignTeacherId);
            if (result == null) return NotFound();

            return Ok(result);
        }

        //[HttpGet("get-assignteacher/{id}")]
        //public async Task<IActionResult> GetAssignTeacherById(int id)
        //{
        //    try
        //    {
        //        var assignTeacher = await _assignteacherInterface.GetAssignteacherByIdAsync(id);

        //        return Ok(assignTeacher.ToGetassignedDTO());
        //    }
        //    catch (Exception ex)
        //    {
        //        // Return a specific error message based on the exception thrown
        //        return Conflict(new { message = ex.Message });
        //    }
        //    if (!ModelState.IsValid)
        //    {
        //        return BadRequest(ModelState);
        //    }

        //       }

        //[HttpPut("update-assignteacher/{id}")]
        //public async Task<IActionResult> UpdateAssignTeacher(int id, [FromBody] CreateAssignDTO assignteacherDTO)
        //{
        //    if (!ModelState.IsValid)
        //    {
        //        return BadRequest(ModelState);
        //    }

        //    try
        //    {
        //        var assignTeacherToUpdate = assignteacherDTO.ToAssignTeacherList();
        //        var updatedAssignTeacher = await _assignteacherInterface.UpdateAssignteacherAsync(id, assignTeacherToUpdate);

        //        return Ok(updatedAssignTeacher.ToGetassignedDTO());
        //    }
        //    catch (Exception ex)
        //    {
        //        // Return a specific error message based on the exception thrown
        //        return Conflict(new { message = ex.Message });
        //    }
        //}

        [HttpDelete("delete-assignteacher/{id}")]
        public async Task<IActionResult> DeleteAssignTeacher(int id)
        {
            var deletedAssignTeacher = await _assignteacherInterface.DeleteAssignteacherAsync(id);
            if (deletedAssignTeacher == null)
            {
                return NotFound(new { message = "AssignTeacher not found" });
            }

            return Ok(new { message = "AssignClassTeacher Deleted for the class" });
        }
        [HttpGet("get-class-divisions/{schoolId}")]
        public async Task<IActionResult> GetClassDivisions(int schoolId)
        {
            try
            {
                var classes = await _assignteacherInterface.GetClassesWithDivisionsBySchoolIdAsync(schoolId);

                if (!classes.Any())
                {
                    return NotFound(new { message = "No classes or divisions found for the provided school ID." });
                }

                var result = classes.ToClassDivisionDTOs();
                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = ex.Message });
            }
        }
        [HttpGet("GetAssignedClasses/{teacherId}/{academicyearId}")]
        public async Task<IActionResult> GetAssignedClassesByTeacher(string teacherId,int academicyearId)
        {
            if (string.IsNullOrEmpty(teacherId))
                return BadRequest("Teacher ID is required.");

            var assignedClasses = await _assignteacherInterface.GetAssignedClassesByTeacherAsync(teacherId,academicyearId);

            if (assignedClasses == null || !assignedClasses.Any())
                return NotFound("No classes assigned to this teacher.");

            return Ok(assignedClasses);
        }

        [HttpPut("update-assignteacher")]
        public async Task<IActionResult> UpdateAssignTeacher([FromBody] UpdateAssignDTO assignDTO)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            try
            {
                // Process updates
                var updatedAssignments = await _assignteacherInterface.UpdateAssignTeacherAsync(assignDTO);

                // Group and format the response if needed
                var response = updatedAssignments.ToGetAssignTeacherResponse();

                return Ok(response);
            }
            catch (Exception ex)
            {
                return Conflict(new { message = ex.Message });
            }
        }

    }

}
