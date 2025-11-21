
using Microsoft.AspNetCore.Mvc;
using SMSystem.Entity.DatabaseContext;
using SMSystem.Entity.ModelDTO.ClasstimetableDTO;
using SMSystem.Services.Interfaces;
using SMSystem.Services.Service.FileServices;
using SMSystem.Services.Mappers;
using SMSystem.Entity.ModelDTO.ExamTimeTableDTO;
using SMSystem.Entity.Models;
using SMSystem.Services.Repository;
namespace SMSystem.Controllers
{
    [Route("api/[controller]")]
    [ApiController]

    public class ClassTimetableController : ControllerBase
    {
        private readonly ApplicationDbContext _context;
        private readonly ClasstimetableInterface _timetableInterface;

        public ClassTimetableController(ApplicationDbContext context, ClasstimetableInterface timetableInterface)
        {
            _context = context;
            _timetableInterface = timetableInterface;
        }
        [HttpPost("create-classtimetable")]
        public async Task<IActionResult> createclasstimetables([FromBody] CreatetimetableDTO tables)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            try
            {
                var convertedTables = tables.ToCreatetimetableDTO();
                var newTables = await _timetableInterface.CreateTimetablesAsync(convertedTables);
                return Ok(newTables.ToGettimetableDTO());
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { errormessage = ex.Message });
            }
            catch (InvalidOperationException ex)
            {
                return Conflict(new { errormessage = ex.Message });
            }
        }
        [HttpGet("get-all-timetables")]
        public async Task<IActionResult> GetTables()
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var tables = await _timetableInterface.GetAllTimetablesAsync();

            var tablesDto = TimetableMapper.ToGroupedTimetableDTOs(tables);
            return Ok(tablesDto);
        }
        [HttpGet("get-all-classtimetables/{ClassId:int}/{DivisionId:int}/{academicYearId:int}/{schoolId:int}")]
        public async Task<IActionResult> Gettimetables(int ClassId, int DivisionId, int schoolId, int academicYearId)
        {
            try
            {
                var table = await _timetableInterface.GetTimetablesAsync(ClassId, DivisionId,schoolId,academicYearId);
                if (table is null) return NotFound(new { message = "No data found" });

                // Passing data as with custom response
                var tableModel = dailytimeMapper.ToTimetableResponseDTO(table);
                return Ok(tableModel);
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { errormessage = ex.Message });
            }

        }
        //[HttpPut("update-classtimetable/{id:int}")]
        //public async Task<IActionResult> Updatetable(int id, CreatetimetableDTO tables)
        //{
        //    var tableModel = tables.ToCreatetimetableDTO();
        //    var ex = await _timetableInterface.UpdateTimetableAsync(id, tableModel);
        //    if (ex is null) return NotFound("No Data Found");


        //    return Ok(ex.ToGettimetableDTO());
        //}
        [HttpPut("update-classtimetable/{id:int}")]
        public async Task<IActionResult> Updatetable(int id, CreatetimetableDTO tables)
        {
            try
            {
                var tableModel = tables.ToCreatetimetableDTO();
                var ex = await _timetableInterface.UpdateTimetableAsync(id, tableModel);
                return Ok(ex.ToGettimetableDTO());
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { errormessage = ex.Message });
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { errormessage = ex.Message });
            }
            catch (FormatException ex)
            {
                return BadRequest(new { errormessage =  ex.Message});
            }
        }

        [HttpGet("all-classtimetables-of-teachers/{teacherId}")]
        public async Task<IActionResult> GetTimetablesByTeacherId(string teacherId)
        {
            try
            {
                var timetables = await _timetableInterface.GetAllTimetablesByTeacherIdAsync(teacherId);

                if (timetables == null || !timetables.Any())
                {
                    return NotFound(new { message = "No timetables found for the given teacher." });
                }

                var groupedByDay = ClasstimetableMapper.ToDayTimetableDTOs(timetables);

                return Ok(groupedByDay);
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { errormessage = ex.Message });
            }

        }
    
        [HttpGet("classtimetables-ofteacher-byclassdivision/{teacherId}/{classId}/{divisionId}")]
        public async Task<IActionResult> GetTimetablesByTeacherClassDivision(string teacherId, int classId, int divisionId)
        {
            try
            {

                var timetables = await _timetableInterface.GetTimetablesByTeacherClassDivisionAsync(teacherId, classId, divisionId);

                if (timetables == null || !timetables.Any())
                {
                    return NotFound(new { errormessage = "No timetables found for the given teacher, class, and division." });
                }

                var groupedByDayClassDivision = ClasstimetableMapper.ToDayClassDivisionTimetableDTOs(timetables);

                return Ok(groupedByDayClassDivision);
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { errormessage = ex.Message });
            }

        }
        //[HttpGet("all-teachers-of-a-subject/{subjectId}")]
        //public async Task<IActionResult> GetTeachersBySubject(int subjectId)
        //{
        //    var teachers = await _timetableInterface.GetTeachersBySubjectIdAsync(subjectId);

        //    if (teachers == null || !teachers.Any())
        //    {
        //        return NotFound("No teachersfound for the given subject.");
        //    }



        //    return Ok(teachers);
        //}
        [HttpGet("GetTeachersBySubject/{subjectId}")]
        public async Task<IActionResult> GetTeachersBySubject(int subjectId)
        {
            try
            {
                // Retrieve the teachers associated with the specified subject
                var teachers = await _timetableInterface.GetTeachersBySubjectIdAsync(subjectId);

                // Check if any teachers were found
                if (teachers == null || !teachers.Any())
                {
                    return NotFound(new { message = "No teachers found for this subject." });
                }
                var subjectWithTeachersDTO = teachersubjectclasstimetableMapper.Tosubjectsofteachers(teachers);

                return Ok(subjectWithTeachersDTO);
            }
            catch (KeyNotFoundException ex) { 
                return Conflict(new { message = ex.Message });
            }

        }
        [HttpGet("GetTimetables-for-students/{studentId}")]
        public async Task<IActionResult> GetTimetablesForStudent(int studentId)
        {
            try
            {
                var classTimetables = await _timetableInterface.GetTimetablesByStudentIdAsync(studentId);

                if (classTimetables == null || !classTimetables.Any())
                {
                    return NotFound(new { message = "No timetables found for this student." });
                }

                // Use the mapper to transform the data
                var dailyTimetableDTOs = studentclasstimetableMapper.ToDailyTimetableDTO(classTimetables);

                return Ok(dailyTimetableDTOs);
            }
            catch (KeyNotFoundException ex)
            {
                return Conflict(new {message=ex.Message});
            }
        }
        [HttpDelete("delete-classtimetables/{id:int}")]
        public async Task<IActionResult> DeleteClasstimetables(int id)
        {
            var timetable = await _timetableInterface.ClasstimetabledeleteAsync(id);
            if (timetable is null) return NotFound(new { message = "No Data Found" });
            return Ok(new { message = "Classtimetable Deleted" });
        }
        [HttpGet("get-classtimetimetable/{id}")]
        public async Task<IActionResult> GetTimetablesById(int id)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var timetable = await _timetableInterface.GetTimetableByIdAsync(id);

            if (timetable == null)
            {
                return NotFound(new { message = "classtimetable with the id not found" });
            }

            var timetableDto = ClasstimetableMapper.ToGettimetableDTO(timetable);
            return Ok(timetableDto);
        }
    }
}
