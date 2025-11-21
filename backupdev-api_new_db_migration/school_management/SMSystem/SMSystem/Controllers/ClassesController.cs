using Microsoft.AspNetCore.Mvc;
using NuGet.Protocol.Core.Types;
using Microsoft.EntityFrameworkCore;
using SMSystem.Entity.DatabaseContext;
using SMSystem.Entity.ModelDTO.ClassDTO;
using SMSystem.Mappers;
using SMSystem.Services.Interfaces;
using SMSystem.Entity.Models;
using SMSystem.Entity.Security;
//using SMSystem.Entity.Migrations;

namespace SMSystem.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ClassesController : ControllerBase
    {
        private readonly ApplicationDbContext _context;
        private readonly ClassInterface _classInterface;
        private readonly AssignteacherInterface _classTeacher;
        public ClassesController(ApplicationDbContext context, ClassInterface classInterface, AssignteacherInterface classTeacher)
        {
            _context = context;
            _classInterface = classInterface;
            _classTeacher = classTeacher;


        }

        // GET: api/Classes
        [HttpGet("get-all-class/{schoolId:int}")]
        public async Task<IActionResult> GetClasses([FromRoute] int schoolId)
        {
            var classes = await _classInterface.GetAllAsync(schoolId);
            var classDTO = classes.Select(c => c.ToGetClassWithDivision());

            return Ok(classDTO);
        }

        // GET: api/Classes/5
        [HttpGet("get-class-by-id/{id:int}")]
        public async Task<IActionResult> GetClass(int id)
        {
            /*
             * @ symbol before an identifier is used as an "identifier escape" to allow the use of keywords or other reserved identifiers as variable names, method names, etc.
             * This can be particularly useful when interacting with code or data that uses names that are otherwise reserved in C#
             */
            var @class = await _classInterface.GetClassByIdAsync(id);
            if (@class == null)
            {
                return NotFound(new { message = "No data found" });
            }
            var classDTO = @class.ToGetClassesDTO();

            return Ok(classDTO);
        }

        // POST: api/Classes
        [HttpPost("create-class")]
        public async Task<IActionResult> CreateClass([FromBody] CreateClassDTO classDto)
        {
            // Convering the response data into DTO for overposting or restricting the data for client
            // return type of the ToCreateClassesDTO Mapper is Class(Model)
            if (!ModelState.IsValid) return BadRequest(ModelState);
            try
            {

                var classModel = classDto.ToCreateClassesDTO();

                await _classInterface.CreateClassAsync(classModel); // Passing the converted model into ClassRepository

                return Ok(classModel.ToGetClassesDTO()); //return the Created Object
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { message = ex.Message });
            }
        }
        // PUT: api/Classes/5
        [HttpPut("update-class/{id:int}")]
        public async Task<IActionResult> UpdateClass(int id, CreateClassDTO @class)
        {
            try
            { // for both update and create Using the same body format 
                var clsModel = @class.ToCreateClassesDTO();
                var clas = await _classInterface.UpdateClassAsync(id, clsModel);
                if (clas == null) return NotFound(new { message = "No Data Found" });

                return Ok(clas.ToGetClassesDTO());
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { message = ex.Message });
            }

        }

        // DELETE: api/Classes/5
        [HttpDelete("delete-class-division/{classId:int}/{divisionId:int}")]

        public async Task<IActionResult> DeleteClassDivision(int classId, int divisionId)
        {
            try
            {
                // Load only the specific division (avoid tracking other divisions)
                var divisionToDelete = await _context.Divisions
                    .Include(d => d.Students)
                    .Include(d => d.Assignteachers)
                    .Include(d => d.Textbook)
                    .Include(d => d.Results)
                    .Include(d => d.Attendancelog)
                    .FirstOrDefaultAsync(d => d.ClassId == classId && d.DivisionId == divisionId);

                if (divisionToDelete == null)
                    return NotFound(new { message = "Division not found for the given class." });

                // Check if division has related data (students, attendance, etc.)
                bool hasRelatedData =
                    (divisionToDelete.Students?.Any() == true) ||
                    (divisionToDelete.Assignteachers?.Any() == true) ||
                    (divisionToDelete.Textbook?.Any() == true) ||
                    (divisionToDelete.Results?.Any() == true) ||
                    (divisionToDelete.Attendancelog?.Any() == true);

                if (hasRelatedData)
                {
                    return BadRequest(new
                    {
                        message = "Cannot delete this Class and Division because related data exists (students, teachers, textbooks, results, or attendance)."
                    });
                }

                // Delete only the selected division
                _context.Divisions.Remove(divisionToDelete);
                await _context.SaveChangesAsync();

                // After deleting division, check if class has any divisions left
                bool hasRemainingDivisions = await _context.Divisions
                    .AnyAsync(d => d.ClassId == classId);

                if (!hasRemainingDivisions)
                {
                    // Load class safely
                    var classToDelete = await _context.Classes
                        .Include(c => c.ClassAndSubjects)
                        .Include(c => c.Assignteachers)
                        .Include(c => c.Students)
                        .FirstOrDefaultAsync(c => c.ClassId == classId);

                    // Check for any related data at class level
                    bool hasClassRelatedData =
                        (classToDelete?.ClassAndSubjects?.Any() == true) ||
                        (classToDelete?.Assignteachers?.Any() == true) ||
                        (classToDelete?.Students?.Any() == true);

                    //if (hasClassRelatedData)
                    //{
                    //    return Ok(new
                    //    {
                    //        message = "Division deleted successfully, but class not deleted because related data exists at class level."
                    //    });
                    //}

                    // Delete class if no related data and no divisions left
                    if (classToDelete != null)
                    {
                        _context.Classes.Remove(classToDelete);
                        await _context.SaveChangesAsync();

                        //return Ok(new { message = "Division and parent class deleted successfully." });
                    }
                }

                return Ok(new { message = "Class deleted successfully." });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = "Error deleting class-division: " + ex.Message });
            }
        }

        [HttpPost("add-subject-to-class/{classId:int}")]
        public async Task<IActionResult> AddSubjectToClass([FromRoute] int classId, [FromBody] AddSubjectToClassDto modelDto)
        {
            try
            {
                var result = await _classInterface.AddSubjectToClassAsync(classId, modelDto);
                return Ok(new { message = result });
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status404NotFound, ex.Message);
            }
        }

        [HttpGet("get-subjects-in-class/{classId:int}/{schoolId:int}")]
        public async Task<IActionResult> GetSubjectsInClass([FromRoute] int classId, int schoolId)
        {
            try
            {
                var result = await _classInterface.ListSubjectInClassAsync(classId, schoolId);

                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status404NotFound, new { message = ex.Message });

            }
        }

        [HttpPost("assign-teachers-to-class")]
        public async Task<IActionResult> AssignTeacherToClass([FromBody] AssignTeacherToClass modelDto)
        {

            try
            {
                var result = await _classInterface.AssignTeacherToClass(modelDto);
                if (result == null) return BadRequest(new { message = "assign failed , try again" });
                var response = new
                {
                    Id = result.Id,
                    TeacherId = result.Teacher.Id,
                    TeacherName = result.Teacher.FirstName + " " + result.Teacher.LastName,
                    ClassId = result.ClassId,
                    ClassName = result.Class.Name,
                    Stream = result.Class.Stream,
                    DivisionId = result.DivisionId,
                    DivisionName = result.Division.Name
                };

                return Ok(response);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status400BadRequest, new { message = ex.Message });
            }
        }

        // ======================================== Version Two Class Details =========================================================


        [HttpPost("v2/add-class")]
        public async Task<IActionResult> AddClassVersionTwo([FromBody] AddClassWithDivisionsDto requestDto)
        {

            try
            {
                var result = await _classInterface.AddClassVersionTwoAsync(requestDto);
                if (result == null) return BadRequest(new { message = "class creation failed, try again." });

                var response = new
                {
                    Id = result.ClassId,
                    ClassName = result.Name,
                    
                    Divisions = result.Divisions?.Select(d => new
                    {
                        DivisionId = d.DivisionId,
                        DivisionName = d.Name,
                        Location = d.Location,
                        Capacity = d.Capacity,
                        RoomNumber = d.RoomNumber,
                        ClassTeacher = d.Assignteachers?.Select(a => a.teacher.FirstName + " " + a.teacher.LastName)
                    })
                };

                return Ok(response);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status400BadRequest, new { message = ex.Message });
            }
        }

        [HttpGet("v2/get-all-classes/{schoolId:int}")]
        public async Task<IActionResult> GetAllClassVersionTwo([FromRoute] int schoolId)
        {

            var result = await _classInterface.GetAllClassVersionTwoAsync(schoolId);
            if (result == null) return BadRequest(new { message = "Class details not found." });
            return Ok(result);
        }

        [HttpGet("v2/get-class-details/{classId:int}")]
        public async Task<IActionResult> GetClassDetailsVersionTwo([FromRoute] int classId)
        {

            var result = await _classInterface.GetClassDetailsVersionTwoAsync(classId);
            if (result == null) return BadRequest(new { message = "Class details not found." });

            var response = new
            {
                Id = result.ClassId,
                className = result.Name,
                Stream = result.Stream,
                Divisions = result.Divisions?.Select(ca => new
                {
                    DivisionId = ca.DivisionId,
                    DivisionName = ca.Name,
                    Location = ca.Location,
                    Capacity = ca.Capacity,
                    RoomNumber = ca.RoomNumber,
                    classTecaher = ca.Assignteachers?.Select(at => new
                    {
                        TecaherId = at.teacher.Id,
                        TeacherName = at.teacher.FirstName + " " + at.teacher.LastName
                    }),
                    Accessories = ca.ClassAccessories?.Select(a => new
                    {
                        ClassAccessoryId = a.ClassAccessoryId,
                        Quantity = a.Quantity,
                        AccessoryName = a.Accessory?.AccessoryName,
                        UnitType = a.Accessory?.UnitType
                    })
                })
                // })
            };

            return Ok(response);
        }

        [HttpGet("v2/get-class-division-details/{classId:int}/{divisionId:int}")]
        public async Task<IActionResult> GetClassDivisionDetails([FromRoute] int classId, [FromRoute] int divisionId)
        {
            var result = await _classInterface.GetClassDivisionDetailsAsync(classId, divisionId);
            if (result == null) return BadRequest(new { message = "Class or Division details not found." });

            var division = result.Divisions?.FirstOrDefault(d => d.DivisionId == divisionId);
            if (division == null) return BadRequest(new { message = "Division not found for the given class." });

            var response = new
            {
                Id = result.ClassId,
                className = result.Name,
                Stream = result.Stream,
                Division = new
                {
                    DivisionId = division.DivisionId,
                    DivisionName = division.Name,
                    Location = division.Location,
                    Capacity = division.Capacity,
                    RoomNumber = division.RoomNumber,
                    classTecaher = division.Assignteachers?.Select(at => new
                    {
                        TecaherId = at.teacher.Id,
                        TeacherName = at.teacher.FirstName + " " + at.teacher.LastName
                    }),
                    Accessories = division.ClassAccessories?.Select(a => new
                    {
                        ClassAccessoryId = a.ClassAccessoryId,
                        Quantity = a.Quantity,
                        AccessoryName = a.Accessory?.AccessoryName,
                        UnitType = a.Accessory?.UnitType
                    })
                }
            };

            return Ok(response);
        }

        [HttpPut("v2/update-class/{schoolId:int}")]
        public async Task<IActionResult> UpdateClassVersionTwo([FromRoute] int schoolId, [FromBody] UpdateClassWithDivisionsDto requestDto)
        {

            try
            {
                var result = await _classInterface.UpdateClassVersionTwoAsync(schoolId, requestDto);
                if (result == null) return BadRequest(new { message = "class updation failed, try again." });

                var response = new
                {
                    Id = result.ClassId,
                    ClassName = result.Name,
                    Divisions = result.Divisions?.Select(d => new
                    {
                        DivisionId = d.DivisionId,
                        DivisionName = d.Name,
                        Location = d.Location,
                        Capacity = d.Capacity,
                        RoomNumber = d.RoomNumber,
                        ClassTeacher = d.Assignteachers?.Select(a => a.teacher.FirstName + " " + a.teacher.LastName)
                    })
                };

                return Ok(response);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status400BadRequest, new { message = ex.Message });
            }
        }

        [HttpPost("add-accessories-to-room/{classId:int}/{divisionId:int}")]
        public async Task<IActionResult> AddAccessoriesToRoomAsync([FromRoute] int classId, [FromRoute] int divisionId, [FromBody] AddAccessoryToRoomDto requestDto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);
            
            try
            {
                var result = await _classInterface.AddAccessoriesToRoomAsync(classId, divisionId, requestDto);
                if (result == null) return BadRequest(new { message = "Adding accessories failed, try again." });

                var accessories = result.Select(a => new
                {
                    ClassAccessoryId = a.ClassAccessoryId,
                    Quantity = a.Quantity,
                    AccessoryName = a.Accessory?.AccessoryName,
                    UnitType = a.Accessory?.UnitType
                });

                return Ok(accessories);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status400BadRequest, new { message = ex.Message });
            }
        }

        [HttpGet("get-accessories-in-room/{classId:int}/{divisionId:int}")]
        public async Task<IActionResult> GetAccessoriesInRoomAsync([FromRoute] int classId, [FromRoute] int divisionId)
        {
            try
            {
                var result = await _classInterface.GetAccessoriesInRoomAsync(classId, divisionId);
                if (result == null) return BadRequest(new { message = "No accessories found." });

                var accessories = result.Select(a => new
                {
                    ClassAccessoryId = a.ClassAccessoryId,
                    Quantity = a.Quantity,
                    AccessoryId = a.AccessoryId,
                    AccessoryName = a.Accessory?.AccessoryName,
                    UnitType = a.Accessory?.UnitType
                });

                return Ok(accessories);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status400BadRequest, new { message = ex.Message });
            }
        }

        //[HttpPut("update-accessories-in-room/{Id:int}")]
        //public async Task<IActionResult> UpdateAccessoriesInRoomAsync([FromRoute] int classId, [FromRoute] int divisionId, [FromBody] UpdateAccessoryOfRoomDto requestDto)
        //{
        //    try
        //    {
        //        var result = await _classInterface.UpdateAccessoriesToRoomAsync(classId, divisionId, requestDto);
        //        if (result == null) return BadRequest(new { message = "Updating accessories failed, try again." });

        //        var accessories = result.Select(a => new
        //        {
        //            ClassAccessoryId = a.ClassAccessoryId,
        //            Quantity = a.Quantity,
        //            AccessoryName = a.Accessory?.AccessoryName,
        //            UnitType = a.Accessory?.UnitType
        //        });

        //        return Ok(accessories);
        //    }
        //    catch (Exception ex)
        //    {
        //        return StatusCode(StatusCodes.Status400BadRequest, new { message = ex.Message });
        //    }
        //}

        //[HttpDelete("remove-accessories-from-room/{classId:int}/{divisionId:int}/{accessoryId:int}")]
        //public async Task<IActionResult> RemoveAccessoriesFromRoomAsync([FromRoute] int classId, [FromRoute] int divisionId, [FromRoute] int accessoryId)
        //{
        //    try
        //    {
        //        var result = await _classInterface.RemoveAccessoriesFromRoomAsync(classId, divisionId, accessoryId);
        //        if (result is null) return BadRequest(new { message = "Removing accessory failed, accesssory not found." });

        //        return Ok(new { message = "Accessory removed successfully." });
        //    }
        //    catch (Exception ex)
        //    {
        //        return StatusCode(StatusCodes.Status400BadRequest, new { message = ex.Message });
        //    }
        //}

        [HttpGet("accessorygetbyId/{Id:int}")]
        public async Task<IActionResult> Getaccessoriesdetails([FromRoute] int Id)
        {

            var result = await _classInterface.GetAccessoriesbyId(Id);
            if (result == null) return BadRequest(new { message = "object details not found." });

            var response = new
            {
                Id = result.AccessoryId,
                AccessoryName = result.AccessoryName,
                ClassAccessories = result.ClassAccessories.Select(ca => new
                {
                    ClassAccessoryId = ca.ClassAccessoryId,
                    ClassId = ca.ClassId,
                    className = ca.Class.Name,
                    DivisionId = ca.DivisionId,
                    DivisionName = ca.Division.Name,
                    Quantity = ca.Quantity
                })
            };


            return Ok(response);
        }
        [HttpPut("update-accessorybyId")]
        public async Task<IActionResult> UpdateAccessory([FromBody] UpdateAccessoryDTO dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);
                
            var updatedAccessory = await _classInterface.UpdateAccessoryDetailsAsync(dto.AccessoryId, dto.AccessoryName, dto.Quantity);

            if (updatedAccessory == null)
                return NotFound("Accessory not found!");

            var response = new
            {
                AccessoryId = updatedAccessory.AccessoryId,
                AccessoryName = updatedAccessory.AccessoryName,
                ClassAccessories = updatedAccessory.ClassAccessories.Select(ca => new
                {
                    ClassAccessoryId = ca.ClassAccessoryId,
                    ClassId = ca.ClassId,
                    DivisionId = ca.DivisionId,
                    Quantity = ca.Quantity
                }).ToList()
            };

            return Ok(response);
        }
        [HttpDelete("deleteaccessory/{accessoryId}")]
        public async Task<IActionResult> DeleteAccessory(int accessoryId)
        {
            try
            {
                var result = await _classInterface.DeleteAccessoryAsync(accessoryId);

                if (!result)
                    return NotFound("Accessory not found!");

                return Ok(new { message = "Accessory removed successfully." });
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status400BadRequest, new { message = ex.Message });
            }
        }

        [HttpGet("get-subjects-by-student/{studentId:int}")]
        public async Task<IActionResult> GetSubjectsByStudent(int studentId)
        {
            // 1. Get the student's ClassId and DivisionId
            var student = await _context.Students
                .Where(s => s.StudentId == studentId)
                .Select(s => new { s.ClassId, s.DivisionId })
                .FirstOrDefaultAsync();

            if (student == null || student.ClassId == null || student.DivisionId == null)
            {
                return NotFound("Student not found or not assigned to a class.");
            }

            // 2. Get teacher allocations for this class and division
            var allocations = await _context.TeacherAllocations
                .Where(a => a.ClassId == student.ClassId && a.DivisionId == student.DivisionId)
                .Include(a => a.Subject)
                .Include(a => a.Teacher)
                .ToListAsync();

            // 3. Get the class teacher (assumed service method)
            Applicationuser classTeacher = await _classTeacher.GetClassTeacher(student.ClassId.Value, student.DivisionId.Value);

            // 4. Group by subject and collect teachers per subject
            var teacherSubjects = allocations
                .GroupBy(a => new { a.SubjectId, a.Subject.Name, a.Subject.SubjectType })
                .Select(g => new
                {
                    SubjectId = g.Key.SubjectId,
                    SubjectName = g.Key.Name,
                    SubjectTypeName=g.Key.SubjectType.ToString(),
                    Teachers = g.Select(a => new
                    {
                        a.Teacher.Id,
                        TeacherName = a.Teacher.FirstName +
                            (string.IsNullOrWhiteSpace(a.Teacher.MiddleName) ? " " : " " + a.Teacher.MiddleName + " ") +
                            a.Teacher.LastName,
                        ProfileImage = string.IsNullOrWhiteSpace(a.Teacher.ProfileImageName)
                    ? null
                    : $"/Uploads/profile/{a.Teacher.ProfileImageName}",
                        //ProfileImage = a.Teacher.ProfileImageName,
                        Mobilenumber = a.Teacher.Mobile,
                        PhoneNumber = a.Teacher.PhoneNumber,
                        AlternatePhoneNumber = a.Teacher.AlternatePhoneNumber
                    })
                    .Distinct()
                    .ToList()
                })
                .ToList();

            // 5. Build the final response
            var result = new
            {
                ClassTeacher = classTeacher != null ? new
                {
                    classTeacher.Id,
                    TeacherName = classTeacher.FirstName +
                        (string.IsNullOrWhiteSpace(classTeacher.MiddleName) ? " " : " " + classTeacher.MiddleName + " ") +
                        classTeacher.LastName,
                    // ProfileImage = classTeacher.ProfileImageName,
                    ProfileImage = string.IsNullOrWhiteSpace(classTeacher.ProfileImageName)
                ? null
                : $"/Uploads/profile/{classTeacher.ProfileImageName}",
                    Mobilenumber = classTeacher.Mobile,
                    TeacherPhone = classTeacher.PhoneNumber,
                    AlternatePhoneNumber = classTeacher.AlternatePhoneNumber
                } : null,

                TeacherSubjects = teacherSubjects
            };

            return Ok(result);
        }

        [HttpGet("GetClasses/{teacherId}")]
        public async Task<IActionResult> GetClassesAndDivisions(string teacherId)
        {
            var result = await _classInterface.GetClassesAndDivisionsByTeacherIdAsync(teacherId);
            if (result == null || result.Count == 0)
            {
                return NotFound("No classes or divisions found for the provided teacher ID.");
            }

            return Ok(result);
        }
        [HttpGet("GetDivisions/{teacherId}/{classId}")]
        public async Task<IActionResult> GetDivisionsForTeacherInClass(string teacherId, int classId)
        {
            var result = await _classInterface.GetDivisionsByTeacherAndClassAsync(teacherId, classId);

            if (result == null || result.Count == 0)
            {
                return NotFound("No divisions found for the specified teacher and class.");
            }

            return Ok(result);
        }




        [HttpGet("GetSubjects/{teacherId}/{classId}/{divisionId}")]
        public async Task<IActionResult> GetSubjectsForTeacherClassDivision(string teacherId, int classId, int divisionId)
        {
            var result = await _classInterface.GetSubjectsByTeacherClassAndDivisionAsync(teacherId, classId, divisionId);

            if (result == null || result.Count == 0)
            {
                return NotFound("No subjects found for the specified teacher, class, and division.");
            }

            return Ok(result);
        }


        [HttpGet("get-division-by-class/{classId}")]
        public async Task<IActionResult> GetDivisionsByClassId(int classId)
        {
            var divisions = await _context.Divisions
                .Where(d => d.ClassId == classId)
                .Select(d => new
                {
                    DivisionId = d.DivisionId,
                    DivisionName = d.Name
                })
                .ToListAsync();

            if (divisions == null || !divisions.Any())
            {
                return NotFound($"No divisions found for class ID {classId}.");
            }

            return Ok(divisions);
        }

        [HttpGet("get-classes-by-stage/{stageId:int}")]
        public async Task<IActionResult> GetClassesByStage(int stageId)
        {
            var classes = await _classInterface.GetClassesByStageAsync(stageId);

            if (classes == null || !classes.Any())
                return NotFound(new { Message = "No classes found for this Academic Stage." });

            return Ok(classes);
        }

        [HttpGet("download-class-division-template")]
        public async Task<IActionResult> DownloadClassDivisionTemplate(int schoolId)
        {
            var fileContent = await _classInterface.GenerateClassDivisionExcelTemplateAsync(schoolId);
            var fileName = "Class_Division_Import_Template.xlsx";
            var contentType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";
            return File(fileContent, contentType, fileName);
        }

        [HttpGet("download-class-division-report-v2")]
        public async Task<IActionResult> DownloadClassDivisionReportV2(int schoolId)
        {
            var fileContent = await _classInterface.DownloadClassDivisionReportV2Async(schoolId);
            var fileName = "Class_Division_Report.xlsx";
            var contentType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";
            return File(fileContent, contentType, fileName);
        }

        [HttpPost("v2/upload-class-division-template")]
        public async Task<IActionResult> UploadClassDivisionTemplate(IFormFile file, [FromQuery] int schoolId)
        {
            if (file == null || file.Length == 0)
                return BadRequest(new { message = "No file uploaded or file is empty." });

            try
            {
                var result = await _classInterface.UploadClassDivisionTemplateAsync(file, schoolId);

                if (result.SuccessCount > 0)
                {
                    return Ok(new
                    {
                        message = "Class & Division data imported successfully.",
                        successCount = result.SuccessCount,
                        failedCount = result.FailedCount,
                        errors = result.Errors
                    });
                }
                else
                {
                    return BadRequest(new
                    {
                        message = "Import failed. No records were added.",
                        successCount = result.SuccessCount,
                        failedCount = result.FailedCount,
                        errors = result.Errors
                    });
                }
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, new { message = ex.Message });
            }
        }


    }

}

