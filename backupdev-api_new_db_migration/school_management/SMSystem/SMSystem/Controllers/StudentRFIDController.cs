using Microsoft.AspNetCore.Mvc;
using SMSystem.Entity.DatabaseContext;
using SMSystem.Entity.ModelDTO.StudentRFIDDTO;
using SMSystem.Services.Interfaces;
using SMSystem.Entity.Models.TransportationModels;
using SMSystem.Mappers;
using SMSystem.Services.Mappers;
using SMSystem.Entity.Models;
using SMSystem.Entity.Models.Shared;

namespace SMSystem.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class StudentRFIDController : ControllerBase
    {
        private readonly ApplicationDbContext _context;
        private readonly StudentRFIDInterface _StudentRFIDInterface;
        public StudentRFIDController(ApplicationDbContext context, StudentRFIDInterface StudentRFIDInterface)
        {
            _context = context;
            _StudentRFIDInterface = StudentRFIDInterface;

        }

        // GET: api/StudentRFIDes
        [HttpGet("get-all-StudentRFID/{schoolId:int}")]
        public async Task<IActionResult> GetStudentRFIDes([FromRoute] int schoolId)
        {
            var StudentRFIDes = await _StudentRFIDInterface.GetAllAsync(schoolId);
            var StudentRFIDDTO = StudentRFIDes.Select(c => c.ToGetStudentRFIDDTO());

            return Ok(StudentRFIDDTO);
        }

        // GET: api/StudentRFIDes/5
        [HttpGet("get-StudentRFID-by-id/{id:int}")]
        public async Task<IActionResult> GetStudentRFID(int id)
        {
            
            var @StudentRFID = await _StudentRFIDInterface.GetStudentRFIDByIdAsync(id);
            if (@StudentRFID == null)
            {
                return NotFound(new { message = "No data found" });
            }
            var StudentRFIDDTO = @StudentRFID.ToGetStudentRFIDDTO();

            return Ok(StudentRFIDDTO);
        }

        // POST: api/StudentRFIDes
        [HttpPost("create-StudentRFID")]
        public async Task<IActionResult> CreateStudentRFID([FromBody] CreateStudentRFIDDTO StudentRFIDDto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            try
            {
                // Check if the student exists and if IsBusFacilityEnabled is true
                var student = await _context.Students.FindAsync(StudentRFIDDto.StudentId);
                if (student == null)
                {
                    return NotFound(new { message = "Student not found." });
                }

                if (!student.IsBusFacilityEnabled)
                {
                    return BadRequest(new { message = "Bus facility is not enabled for this student." });
                }

                // Convert the DTO to the model
                var StudentRFIDModel = StudentRFIDDto.ToCreateStudentRFIDDTO();

                // Create the StudentRFID record
                await _StudentRFIDInterface.CreateStudentRFIDAsync(StudentRFIDModel);

                return Ok(StudentRFIDModel.ToGetStudentRFIDDTO());
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, new { message = ex.Message });
            }
        }

        // PUT: api/StudentRFIDes/5
        [HttpPut("update-StudentRFID/{id:int}")]
        public async Task<IActionResult> UpdateStudentRFID(int id, CreateStudentRFIDDTO @StudentRFID)
        {
            try
            { // for both update and create Using the same body format 
                var clsModel = @StudentRFID.ToCreateStudentRFIDDTO();
                var clas = await _StudentRFIDInterface.UpdateStudentRFIDAsync(id, clsModel);
                if (clas == null) return NotFound(new { message = "No Data Found" });

                return Ok(clas.ToGetStudentRFIDDTO());
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { message = ex.Message });
            }

        }
        // DELETE: api/StudentRFIDes/5
        [HttpDelete("delete-StudentRFID/{id:int}")]
        public async Task<IActionResult> DeleteStudentRFID(int id)
        {
            var cls = await _StudentRFIDInterface.DeleteStudentRFIDAsync(id);
            if (cls is null) return NotFound(new { message = "No Data Found" });
            return Ok(new { message = cls });
        }

        [HttpGet("get-StudentRFID-by-student-id/{studentId:int}")]
        public async Task<IActionResult> GetStudentRFIDByStudentId([FromRoute] int studentId)
        {
            var studentRFID = await _StudentRFIDInterface.GetByStudentIdAsync(studentId);

            if (studentRFID == null)
            {
                return NotFound(new { message = "No data found for the given Student ID" });
            }

            var student = studentRFID.Student;
            var parentStudents = student?.ParentStudents;
            var father = parentStudents?.FirstOrDefault(p => p.Parent.Relationship == RelationShip.Father)?.Parent;
            var mother = parentStudents?.FirstOrDefault(p => p.Parent.Relationship == RelationShip.Mother)?.Parent;

            var fatherAddress = father?.Address;
            var motherAddress = mother?.Address;

            // Log these values
            Console.WriteLine($"Father Address: {fatherAddress}");
            Console.WriteLine($"Mother Address: {motherAddress}");

            var parentAddress = father?.Address ?? mother?.Address;
            var school = student?.School;
            var schoolName = school?.SchoolName;
            var schoolAddress = school?.Address;
            var schoolPincode = school?.PinCode;

            var fatherPhone = father?.PhoneNumber;
            var motherPhone = mother?.PhoneNumber;
            string? studentAddress = student?.Address; 
            // Select phone number based on conditions
            string? phoneNumber = fatherPhone ?? motherPhone;

            var studentRFIDDTO = new
            {
                SchoolName = schoolName,
                SchoolAddress = schoolAddress,
                SchoolPincode = schoolPincode,
                RFIDNumber = studentRFID.StudentRFIDNumber,
                StudentId = studentRFID.StudentId,
                FirstName = student?.FirstName,
                MiddleName = student?.MiddelName,
                LastName = student?.LastName,
                RegisterNumber = student?.AdmissionPrefix+""+ student?.AdmissionNumber,
                DateOfBirth = student?.dob,
                BloodGroup = student?.BloodType,
                Address = studentAddress,
                PhoneNumber = phoneNumber,
                ProfileImage = student?.ProfileImageName,
                Class = student?.Class?.Name,
                Division = student?.Division?.Name,
                FatherName = father?.FirstName + " " + father?.LastName,
                MotherName = mother?.FirstName + " " + mother?.LastName
            };

            return Ok(studentRFIDDTO);
        }


    }
}
