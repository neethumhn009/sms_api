using DocumentFormat.OpenXml.ExtendedProperties;
using DocumentFormat.OpenXml.Wordprocessing;
using Humanizer;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using OfficeOpenXml;
using OfficeOpenXml.Style;
using SMSystem.Entity.DatabaseContext;
using SMSystem.Entity.ModelDTO.ParentDTO;
using SMSystem.Entity.ModelDTO.StudentDTO;
using SMSystem.Entity.Models;
using SMSystem.Entity.Models.Shared;
using SMSystem.Entity.Security;
using SMSystem.Services.Interfaces;
using SMSystem.Services.Mappers;
using SMSystem.Services.Repository;
using SMSystem.Services.Service.FileServices;
using SMSystem.Services.Service.Utility;
using System.Linq;
using static SMSystem.Entity.ModelDTO.StudentDTO.MaximumStudentAgeAttribute;
using System.Drawing;


namespace SMSystem.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class StudentController : ControllerBase
    {
        private readonly ApplicationDbContext _context;
        private readonly StudentInterface _studentInterface;
        private readonly IFileService _fileService;
        private readonly AssignteacherInterface _classTeacher;
        private readonly IParentStudent _parentStudentInterface;
        private readonly ISchool _schoolInterface;
        private readonly IGenerateStudentAdmissionNumber _generateStudentAdmissionNumber;
        public StudentController(ApplicationDbContext context, StudentInterface studentInterface, IFileService fileService, AssignteacherInterface classTeacher, IParentStudent parentStudentInterface, ISchool schoolInterface, IGenerateStudentAdmissionNumber generateStudentAdmissionNumber)
        {
            _context = context;
            _studentInterface = studentInterface;
            _fileService = fileService;
            _classTeacher = classTeacher;
            _parentStudentInterface = parentStudentInterface;
            _schoolInterface = schoolInterface;
            _generateStudentAdmissionNumber = generateStudentAdmissionNumber;
        }



        [HttpPost("create-student-basic-details")]
        public async Task<IActionResult> CreateStudent([FromForm] CreateStudentDTO student)
        {
            if (!ModelState.IsValid)
            {
                // Return only the error messages
                var errors = ModelState
                    .Where(ms => ms.Value!.Errors.Count > 0)
                    .Select(ms => new
                    {
                        Field = ms.Key,
                        Errors = ms.Value!.Errors.Select(e => e.ErrorMessage).ToArray()
                    })
                    .ToArray(); // Materialize the collection into an array

                return BadRequest(new { message = errors });
            }


            try
            {

                if (student.AdmissionDate.HasValue &&
    DateOnly.FromDateTime(student.AdmissionDate.Value) <= student.dob)
                {
                    return BadRequest(new { message = "Admission date cannot be earlier than or equal to the Date of Birth" });
                }

                // 🔹 Handle caste name: find or create
                int? casteId = null;
                // Remove all GetDefaultIdAsync(...) calls and use this pattern instead:
                if (!student.NationalityId.HasValue || student.NationalityId == 0)
                    student.NationalityId = null;

                if (!student.stateId.HasValue || student.stateId == 0)
                    student.stateId = null;

                if (!student.districtId.HasValue || student.districtId == 0)
                    student.districtId = null;

                if (!student.MothertongueId.HasValue || student.MothertongueId == 0)
                    student.MothertongueId = null;

                if (!student.residentstatusId.HasValue || student.residentstatusId == 0)
                    student.residentstatusId = null;

                if (!student.ReligionId.HasValue || student.ReligionId == 0)
                    student.ReligionId = null;

                //if (!student.casteId.HasValue || student.casteId == 0)
                //    student.casteId = null;

                if (!string.IsNullOrWhiteSpace(student.CasteName) && student.ReligionId.HasValue)
                {
                    var existingCaste = await _context.Castes
                        .FirstOrDefaultAsync(c =>
                            c.Name.ToLower() == student.CasteName.ToLower().Trim() &&
                            c.ReligionId == student.ReligionId.Value);

                    if (existingCaste != null)
                    {
                        casteId = existingCaste.Id;
                    }
                    else
                    {
                        var newCaste = new Caste
                        {
                            Name = student.CasteName.Trim(),
                            ReligionId = student.ReligionId.Value
                        };

                        _context.Castes.Add(newCaste);
                        await _context.SaveChangesAsync();
                        casteId = newCaste.Id;
                    }
                }


                var convertedStudent = student.ToCreateStudent(casteId);

                // Profile Image validation

                if (student.ProfileImageFile != null && Request.Form.Files.Count > 0)
                {
                    if (student.ProfileImageFile != null && student.ProfileImageFile?.Length > 2 * 1024 * 1024)
                    {
                        return StatusCode(StatusCodes.Status400BadRequest, new { message = "Profile Image size should not exceed 2 MB" });
                    }

                    string[] allowedFileExtentions = [".jpg", ".jpeg", ".png"];
                    string folderName = $"profile/{student.FirstName}";
                    string createdImageName = await _fileService.SaveFileAsync(student.ProfileImageFile!, allowedFileExtentions, folderName);
                    if (createdImageName == null) return BadRequest(new { message = $"Only {string.Join(", ", allowedFileExtentions)} are allowed for profile image" });
                    convertedStudent.ProfileImageName = $"/Uploads/{folderName}/{createdImageName}";
                    // Check if file saving failed
                }

                // Birth certificate validation
                if (student.BirthCertificate != null && Request.Form.Files.Count > 0)
                {
                    if (student.BirthCertificate != null && student.BirthCertificate?.Length > 2 * 1024 * 1024)
                    {
                        return StatusCode(StatusCodes.Status400BadRequest, new { message = "Birth Certificate size should not exceed 2 MB" });
                    }

                    string[] allowedFileExtentions = [".pdf"];
                    string folderName = $"Birth_Certificate/{student.FirstName + student.LastName}";
                    string createdImageName = await _fileService.SaveFileAsync(student.BirthCertificate!, allowedFileExtentions, folderName);
                    convertedStudent.BirthCertificate = $"/Uploads/{folderName}/{createdImageName}";
                    // Check if file saving failed
                    if (createdImageName == null) return BadRequest(new { message = $"Only {string.Join(", ", allowedFileExtentions)} are allowed for Birth Certificate" });
                }

                // OCI certificate validation
                if (student.OCIcard != null && Request.Form.Files.Count > 0)
                {
                    if (student.OCIcard != null && student.OCIcard?.Length > 2 * 1024 * 1024)
                    {
                        return StatusCode(StatusCodes.Status400BadRequest, new { message = "OCI size should not exceed 2 MB" });
                    }

                    string[] allowedFileExtentions = [".pdf",".jpeg",".jpg"];
                    string folderName = $"OCICard_Certificate/{student.FirstName + student.LastName}";
                    string createdImageName = await _fileService.SaveFileAsync(student.OCIcard!, allowedFileExtentions, folderName);
                    convertedStudent.Ocicard = $"/Uploads/{folderName}/{createdImageName}";
                    // Check if file saving failed
                    if (createdImageName == null) return BadRequest(new { message = $"Only {string.Join(", ", allowedFileExtentions)} are allowed for OCICard " });
                }
                // passport validation
                if (student.passportcopy != null && Request.Form.Files.Count > 0)
                {
                    if (student.passportcopy != null && student.passportcopy?.Length > 2 * 1024 * 1024)
                    {
                        return StatusCode(StatusCodes.Status400BadRequest, new { message = "PassportCopy size should not exceed 2 MB" });
                    }

                    string[] allowedFileExtentions = [".pdf"];
                    string folderName = $"Passport_Certificate/{student.FirstName + student.LastName}";
                    string createdImageName = await _fileService.SaveFileAsync(student.passportcopy!, allowedFileExtentions, folderName);
                    convertedStudent.passportcopy = $"/Uploads/{folderName}/{createdImageName}";
                    // Check if file saving failed
                    if (createdImageName == null) return BadRequest(new { message = $"Only {string.Join(", ", allowedFileExtentions)} are allowed for Passport Copy" });
                }

                var newStudent = await _studentInterface.CreateStudentsAsync(convertedStudent);

                if (newStudent is null) return NotFound("Please check the fields are valid");

                var response = new
                {
                    StudentId = newStudent.StudentId,
                    StudentCodePrefix = newStudent.StudentCodePrefix,
                    StudentCodeNumber = newStudent.StudentCodeNumber,
                    AdmissionPrefix = newStudent.AdmissionPrefix,
                    AdmissionNumber = newStudent.AdmissionNumber,
                    AcademicYearId = newStudent.AcademicYearId,
                    AcademicYear = newStudent.AcademicYear?.StartDate + " - " + newStudent.AcademicYear?.EndDate,
                    FirstName = newStudent.FirstName,
                    MiddelName = newStudent.MiddelName,
                    LastName = newStudent.LastName,
                    dob = newStudent.dob,
                    Gender = newStudent.Gender,
                    Religion = newStudent.Religion,
                    AdmissionDate = newStudent.AdmissionDate,
                    AadhaarCardNumber = newStudent.AadhaarCardNumber,
                    Email = newStudent.Email,
                    Mobile = newStudent.Mobile,
                    ProfileImage = newStudent.ProfileImageName,
                    BirthCertificate = newStudent.BirthCertificate
                };
                return Ok(response);

            }

            // Duplicate validation for aadhaar card

            //catch (DbUpdateException ex) when (ex.InnerException is SqlException sqlEx && (sqlEx.Number == 2601 || sqlEx.Number == 2627))
            //{
            //    return StatusCode(StatusCodes.Status409Conflict, new { message = "Please ensure that the Aadhaar Card Number is correct." });
            //}
            //catch (Exception ex)
            //{

            //    return StatusCode(StatusCodes.Status400BadRequest, new { message = ex.Message });
            //}
            catch (Exception ex)
            {
                Exception inner = ex;
                while (inner.InnerException != null) inner = inner.InnerException;

                return StatusCode(StatusCodes.Status400BadRequest, new
                {
                    message = inner.Message,
                    stackTrace = ex.StackTrace
                });
            }
        }


        [HttpPost("student-parents-info/{studentId:int}/{schoolId:int}")]
        public async Task<IActionResult> StudentParentInfo([FromRoute] int schoolId, [FromRoute] int studentId, [FromBody] AdmissionParentDto admissionParentDto)
        {
            try
            {
                var createdParent = await _studentInterface.AddParentDetailsAsync(schoolId, studentId, admissionParentDto);
                if (createdParent == null) return BadRequest(new { message = "Parent Creation failed, try again" });

                return Ok(createdParent);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status400BadRequest, new { message = ex.Message });
            }
        }
        [HttpPut("update-student-parents-info/{studentId:int}/{schoolId:int}")]
        public async Task<IActionResult> UpdateStudentParentInfo(
    [FromRoute] int studentId,
    [FromRoute] int schoolId,
    [FromBody] UpdateParentRequestDto dto)
        {
            try
            {
                // Call the service method to update parent details
                var updatedParentDto = await _studentInterface.UpdateParentDetailsAsync(schoolId, studentId, dto);

                if (updatedParentDto == null)
                {
                    return BadRequest(new { message = "Parent update failed." });
                }

                return Ok(updatedParentDto);
            }
            catch (Exception ex)
            {
                return BadRequest(new
                {
                    message = ex.Message,
                    inner = ex.InnerException?.Message
                });
            }
        }



            [HttpPut("add-student-contact-details/{StudentId:int}")]
        public async Task<IActionResult> AddContactDeatils([FromRoute] int StudentId, [FromBody] CreateConteactDetailsDTO student)
        {
            var contactModel = student.ToCreateContactDetails();
            var updatedStudent = await _studentInterface.AddContactDetailsAsync(StudentId, contactModel);
            if (updatedStudent is null) return NotFound(new { message = "No data found" });

            var response = new
            {
                StudentId = updatedStudent.StudentId,
                StudentCodePrefix = updatedStudent.StudentCodePrefix,
                StudentCodeNumber = updatedStudent.StudentCodeNumber,
                AdmissionPrefix = updatedStudent.AdmissionPrefix,
                AdmissionNumber = updatedStudent.AdmissionNumber,
                AcademicYear = updatedStudent.AcademicYear?.StartDate + " - " + updatedStudent.AcademicYear?.EndDate,
                FirstName = updatedStudent.FirstName,
                MiddelName = updatedStudent.MiddelName,
                dob = updatedStudent.dob,
                Gender = updatedStudent.Gender,
                Religion = updatedStudent.Religion,
                AdmissionDate = updatedStudent.AdmissionDate,
                AadhaarCardNumber = updatedStudent.AadhaarCardNumber,
                Email = updatedStudent.Email,
                Mobile = updatedStudent.Mobile,
                Address = updatedStudent.Address,
                //State = updatedStudent.State,
                //City = updatedStudent.City,
                Landmark = updatedStudent.Landmark,
                AlternateMobile = updatedStudent.AlternateMobile,

            };
            return Ok(response);
        }

        [HttpGet("get-student-siblings/{parentId}")]
        public async Task<IActionResult> GetStudentSiblings([FromRoute] string parentId)
        {

            var siblings = await _studentInterface.GetSiblingsAsync(parentId);
            if (siblings == null)
            {
                return NotFound(new { message = "No data found" });
            }
           ;


            var response = siblings.Select(s => new
            {
                FirstName = s.FirstName,
                LastName = s.LastName,
                ClassName = s.Class?.Name,
                DivisionName = s.Division?.Name
            });
            return Ok(response);
        }

        [HttpPut("add-academic-details/{studentId:int}")]
        public async Task<IActionResult> AddAcademicDetails([FromRoute] int studentId, [FromForm] CreateAcademicDetailsDto academicDetailsDto)
        {
            if (!ModelState.IsValid)
            {
                // Return only the error messages
                var errors = ModelState
                    .Where(ms => ms.Value!.Errors.Count > 0)
                    .Select(ms => new
                    {
                        Field = ms.Key,
                        Errors = ms.Value!.Errors.Select(e => e.ErrorMessage).ToArray()
                    })
                    .ToArray(); // Materialize the collection into an array

                return BadRequest(new { message = errors });
            }
            Console.WriteLine($"DTO siblings count: {academicDetailsDto.Siblings?.Count}");

            try
            {
                var convertedStudent = academicDetailsDto.ConvertAcademicDetailToStudent();

                Student? student = await _studentInterface.GetStudentByIdAsync(studentId);

                if (student == null) return NotFound(new { message = "Student Details not found" });

                if (student.dob == default)
                {
                    return BadRequest(new { message = "Date of birth is missing for this student. Please update DOB before adding academic details." });
                }

                // Calculate current age
                if (!student.dob.HasValue) throw new InvalidOperationException("DOB missing.");
                var dobDate = student.dob.Value.ToDateTime(TimeOnly.MinValue);
                var today = DateTime.Today;
                int age = today.Year - dobDate.Year;
                if (dobDate.Date > today.AddYears(-age)) age--;

                // Determine minimum required age based on Class
                var className = (await _context.Classes
                    .Where(c => c.ClassId == academicDetailsDto.ClassId)
                    .Select(c => c.Name)
                    .FirstOrDefaultAsync())?.Trim().ToLower();

                if (string.IsNullOrEmpty(className))
                {
                    return BadRequest(new { message = "Invalid class ID or class not found." });
                }

                int requiredAge = 0;

                // Handle +1 and +2 classes first
                if (className.Contains("+1") || className.Contains("11"))
                {
                    requiredAge = 16;
                }
                else if (className.Contains("+2") || className.Contains("12"))
                {
                    requiredAge = 17;
                }
                // Handle numeric classes (1–10)
                else if (int.TryParse(className.Replace("class", "").Trim(), out int numericClass))
                {
                    requiredAge = 5 + numericClass; // class1 => 6, class2 =>7 ...
                }
                else
                {
                    // fallback or ignore for nursery/LKG/UKG etc
                    requiredAge = 0;
                }

                if (requiredAge > 0 && age < requiredAge)
                {
                    return BadRequest(new
                    {
                        message = $"Student age must be at least {requiredAge} years for {className.ToUpper()} class. Current age is {age} years."
                    });
                }
                // Check if TC number provided but file missing
                if (!string.IsNullOrWhiteSpace(academicDetailsDto.Transfercertificateno))
                {
                    if (academicDetailsDto.TransferCertificate == null
       && string.IsNullOrWhiteSpace(academicDetailsDto.certificatepath))
                    {
                        return BadRequest(new { message = "Transfer Certificate file is mandatory when Transfer Certificate Number is provided." });
                    }
                }

                if (academicDetailsDto.TransferCertificate != null)
                {
                    if (academicDetailsDto.TransferCertificate != null && academicDetailsDto.TransferCertificate?.Length > 2 * 1024 * 1024)
                    {
                        return StatusCode(StatusCodes.Status400BadRequest, new { message = "Transfer Certificate  size should not exceed 2 MB" });
                    }

                    string[] allowedFileExtentions = [".pdf"];
                    string folderName = $"TransferCertificate/{student.StudentCodePrefix + student.StudentCodeNumber}/{student.FirstName + student.LastName}";
                    string createdImageName = await _fileService.SaveFileAsync(academicDetailsDto.TransferCertificate!, allowedFileExtentions, folderName);
                    convertedStudent.TransferCerificate = $"/Uploads/{folderName}/{createdImageName}";
                    // Check if file saving failed
                    if (createdImageName == null) return BadRequest(new { message = $"Only {string.Join(", ", allowedFileExtentions)} are allowed for Transfer Cetificate" });
                }
                else if (!string.IsNullOrEmpty(academicDetailsDto.certificatepath))
                {
                    // String path case → preserve existing path
                    convertedStudent.TransferCerificate = academicDetailsDto.certificatepath;
                }


                //if (academicDetailsDto.PreviousSchoolMarklist != null)
                //{
                //    if (academicDetailsDto.PreviousSchoolMarklist.Length > 2 * 1024 * 1024)
                //    {
                //        return StatusCode(StatusCodes.Status400BadRequest, new { message = "Marklist size should not exceed 2 MB" });
                //    }

                //    string[] allowedFileExtensions = [".pdf", ".jpg", ".jpeg", ".png"];
                //    string folderName = $"PreviousSchoolMarklist/{student.StudentCodePrefix + student.StudentCodeNumber}/{student.FirstName + student.LastName}";

                //    // Remove the old marklist file if it exists
                //    if (!string.IsNullOrEmpty(student.Marklist))
                //    {
                //        await _fileService.DeleteFileAsync(student.Marklist); // Ensure the file deletion method is implemented in your file service
                //    }

                //    string createdFileName = await _fileService.SaveFileAsync(academicDetailsDto.PreviousSchoolMarklist, allowedFileExtensions, folderName);

                //    if (createdFileName == null)
                //    {
                //        return BadRequest(new { message = $"Only {string.Join(", ", allowedFileExtensions)} are allowed for the marklist file" });
                //    }

                //    convertedStudent.Marklist = $"/Uploads/{folderName}/{createdFileName}";
                //}
                //else if (!string.IsNullOrEmpty(student.Marklist))
                //{
                //    // Remove the old marklist file if no new file is uploaded
                //    await _fileService.DeleteFileAsync(student.Marklist); // Ensure the file deletion method is implemented in your file service
                //    convertedStudent.Marklist = null; // Clear the marklist field
                //}


                var updatedStudent = await _studentInterface.AddAcademicDetailsAsync(studentId, convertedStudent);

                if (updatedStudent == null) return BadRequest(new
                {
                    message = "failed to add academic deatails, please try again"
                });

                var response = new
                {
                    StudentId = updatedStudent.StudentId,
                    StudentCodePrefix = updatedStudent.StudentCodePrefix,
                    StudentCodeNumber = updatedStudent.StudentCodeNumber,
                    AdmissionPrefix = updatedStudent.AdmissionPrefix,
                    AdmissionNumber = updatedStudent.AdmissionNumber,
                    AcademicYear = updatedStudent.AcademicYear?.StartDate + " - " + updatedStudent.AcademicYear?.EndDate,
                    RollNumber = updatedStudent.RollNo,
                    FirstName = updatedStudent.FirstName,
                    MiddelName = updatedStudent.MiddelName,
                    dob = updatedStudent.dob,
                    Gender = updatedStudent.Gender,
                    Religion = updatedStudent.Religion,
                    AdmissionDate = updatedStudent.AdmissionDate,
                    AadhaarCardNumber = updatedStudent.AadhaarCardNumber,
                    Email = updatedStudent.Email,
                    Mobile = updatedStudent.Mobile,
                    Address = updatedStudent.Address,
                    //State = updatedStudent.State,
                    //City = updatedStudent.City,
                    Landmark = updatedStudent.Landmark,
                    AlternateMobile = updatedStudent.AlternateMobile,
                   classto=updatedStudent.classto,
                   lastclassattende=updatedStudent.lastclassattende,
                   admissionnumber=updatedStudent.AdmissionNumber,
                   yearfrom=updatedStudent.yearfrom,
                   yearto=updatedStudent.yearto,
                   syllabus=updatedStudent.curriculums,
                   firstlanguage=updatedStudent.language,
                   isbusfacilityrequired=updatedStudent.IsBusFacilityEnabled,
                   Requestedpickuppoint=updatedStudent.RequestedPickupPoint,
                   transportmode=updatedStudent.transportmode,
                    Class = new
                    {
                        classId = updatedStudent.ClassId,
                        ClassName = updatedStudent.Class?.Name ?? "No Class Assigned"
                    },

                    Divison = new
                    {
                        DivisionId = updatedStudent.DivisionId,
                        DiviosnName = updatedStudent.Division?.Name ?? "No Division Assigned",
                    },
                    Stream = new
                    {
                        StreamId = updatedStudent.SchoolStreamId,
                        StreamName = updatedStudent.StreamSchool?.streamName ?? "No Stream Assigned"
                    },

                    Acitivities = updatedStudent.AreaOfInteresets?.Select(interest =>
                        new
                        {

                            Id = interest.Id,
                            Areaofinterest = interest.Areaofinterest,
                        }
                    ),
                    sibilings = updatedStudent.Studentsibilings?.Select(sibilings =>
                        new
                        {

                            Id = sibilings.Id,
                            Name = sibilings.sibilingname,
                            Class=sibilings.ClassId,
                            Classname=sibilings.Class?.Name,
                            Division=sibilings.divisionId,
                            divisionname=sibilings.Division?.Name,
                        }
                    ),
                    languageknown=updatedStudent.studentlanguages?.Select(lan=>
                    new
                    {
                        id=lan.Id,
                        Languages=lan.languages,
                    }),
                };

                return Ok(response);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status400BadRequest, new { message = ex.Message });
            }
        }

        // GET: api/Students
        [HttpGet("list-students/{schoolId}/{academicYearId}")]
       
        public async Task<IActionResult> GetAllStudents([FromRoute] int schoolId, [FromRoute] int academicYearId)
        {

            var student = await _studentInterface.GetAllStudentAsync(schoolId, academicYearId);


     //       DateOnly today = DateOnly.FromDateTime(DateTime.Today);

     //       // Get today's attendance logs for this school + academic year in one query
     //       var todayAttendanceLogs = await _context.Attendancelogs
     //           .Where(al => al.Attendancedate == today
     //                     && al.schoolId == schoolId
     //                     && al.academicyearId == academicYearId)
     //           .ToListAsync();

     //       // Collect attendanceLogIds for faster lookup
     //       var todayAttendanceLogIds = todayAttendanceLogs
     //.Select(al => (int?)al.AttendanceLogId)
     //.ToList();

     //       var absentStudents = await _context.attendances
     //           .Where(a => todayAttendanceLogIds.Contains(a.AttendancelogId))
     //           .Select(a => a.studentid)
     //           .ToListAsync();


     //       foreach (var stud in student)
     //       {
     //           // find log for student's class/division
     //           var log = todayAttendanceLogs.FirstOrDefault(al =>
     //               al.ClassId == stud.Class.ClassId &&
     //               al.DivisionId == stud.Division.DivisionId);

     //           if (log == null)
     //           {
     //               stud.AttendanceStatus = "Not Marked";
     //           }
     //           else
     //           {
     //               stud.AttendanceStatus = absentStudents.Contains(stud.StudentId)
     //                   ? "Absent"
     //                   : "Present";
     //           }
     //       }

            //foreach (var stud in studentDto)
            //{
            //    List<GetStudentParentDto> parents = await _parentStudentInterface.GetParents(stud.StudentId);
            //    stud.Parents = parents;
            //}

            return Ok(student);
        }


        [HttpGet("list-students_pagination/{schoolId}/{academicYearId}")]
        public async Task<IActionResult> GetAllStudents(
[FromRoute] int schoolId,
[FromRoute] int academicYearId,
[FromQuery] int pageIndex = 1,
[FromQuery] int pageSize = 10)
        {
            try
            {
                var result = await _studentInterface.GetAllStudentAsyncPagination(schoolId, academicYearId, pageIndex, pageSize);

                var studentDto = result.Items.Select(s => s.ToGetStudent()).ToList();
                DateOnly today = DateOnly.FromDateTime(DateTime.Today);

                // Get today's attendance logs for this school + academic year
                var todayAttendanceLogs = await _context.Attendancelogs
                    .Where(al => al.Attendancedate == today
                              && al.schoolId == schoolId
                              && al.academicyearId == academicYearId)
                    .ToListAsync();

                var todayAttendanceLogIds = todayAttendanceLogs
                    .Select(al => (int?)al.AttendanceLogId)
                    .ToList();

                var absentStudents = await _context.attendances
                    .Where(a => todayAttendanceLogIds.Contains(a.AttendancelogId))
                    .Select(a => a.studentid)
                    .ToListAsync();

                foreach (var stud in studentDto)
                {
                    var log = todayAttendanceLogs.FirstOrDefault(al =>
                        al.ClassId == stud.Class.ClassId &&
                        al.DivisionId == stud.Division.DivisionId);

                    stud.AttendanceStatus = log == null
                        ? "Not Marked"
                        : (absentStudents.Contains(stud.StudentId) ? "Absent" : "Present");
                }

                return Ok(new ApiResponse(true, "Students retrieved successfully", result));
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status400BadRequest, new { message = ex.Message });
            }
        }

        [HttpGet("list-basic-students/{schoolId}/{academicYearId}")]
        public async Task<IActionResult> GetBasicStudents([FromRoute] int schoolId, [FromRoute] int academicYearId)
        {
            var students = await _studentInterface.GetBasicStudentsAsync(schoolId, academicYearId);

            if (students == null || students.Count == 0)
                return NotFound("No students found");

            return Ok(students);
        }


        [HttpGet("get-student/{studentId:int}")]
        public async Task<IActionResult> GetStudents([FromRoute] int studentId)
        {
            var stud = await _studentInterface.GetStudentByIdAsync(studentId);
            if (stud == null)
            {
                return NotFound(new { message = "No data found" });
            }

            Applicationuser classTeacher = await _classTeacher.GetClassTeacher(stud.ClassId,stud.DivisionId);
            List<GetStudentParentDto> parents = await _parentStudentInterface.GetParents(stud.StudentId);

            var studentDTO = stud.ToGetStudent();
            //studentDTO.AcademicStageLevelName = stud.StreamSchool?.AcademicsStage?.levelName;
            //studentDTO.SchoolStreamName = stud.StreamSchool?.streamName;

            if (stud.SchoolStreamId != null && stud.StreamSchool != null)
            {
                studentDTO.AcademicStageLevelName = stud.StreamSchool?.AcademicsStage?.levelName;
                studentDTO.SchoolStreamName = stud.StreamSchool?.streamName;
            }
            else if (stud.ClassId != null)
            {
                // 🔍 Fetch AcademicStage from Academicclass table using ClassId
                var academicStage = await _context.Academicclasses
                    .Include(ac => ac.AcademicsStage)
                    .Where(ac => ac.classId == stud.ClassId)
                    .Select(ac => ac.AcademicsStage.levelName)
                    .FirstOrDefaultAsync();

                studentDTO.AcademicStageLevelName = academicStage ?? "N/A";
                studentDTO.SchoolStreamName = "N/A"; // optional, for clarity
            }

            if (studentDTO.Parents == null)
            {
                studentDTO.Parents = new List<GetStudentParentDto>();
            }

            if (parents != null)
            {
                studentDTO.Parents.AddRange(parents);
            }
            if (classTeacher != null)
            {
                studentDTO.classTeacher = classTeacher.ToGetStudentClassTeacher();
            }
            DateOnly today = DateOnly.FromDateTime(DateTime.Today);

            // Check if attendance has been marked for this student's class & division today
            var todayAttendanceLog = await _context.Attendancelogs
      .FirstOrDefaultAsync(al => al.Attendancedate == today
                               && al.ClassId == stud.ClassId
                               && al.DivisionId == stud.DivisionId
                               && al.schoolId == stud.SchoolId
                               && al.academicyearId == stud.AcademicYearId);

            if (todayAttendanceLog != null)
            {
                // Check if the student is marked as absent (only absents are saved)
                var studentAbsent = await _context.attendances
                    .FirstOrDefaultAsync(a => a.AttendancelogId == todayAttendanceLog.AttendanceLogId
                                           && a.studentid == studentId);

                if (studentAbsent != null)
                {
                    studentDTO.AttendanceStatus = "Absent";  // student was marked absent
                }
                else
                {
                    studentDTO.AttendanceStatus = "Present"; // attendance is marked, student not found → present
                }
            }
            else
            {
                studentDTO.AttendanceStatus = "Not Marked";  // attendance for today was not marked at all
            }

            return Ok(studentDTO);
        }
        [HttpGet("list-students-by-academicyear/{schoolId:int}/{academicYearId:int}")]
        public async Task<IActionResult> ListStudentByAcademicYear([FromRoute] int schoolId, [FromRoute] int academicYearId)
        {
            var students = await _studentInterface.GetStudentsByAcademicYearAsync(schoolId, academicYearId);
            if (students == null) return NotFound(new { message = "No data found" });
            return Ok(students.Select(s => s.ToGetStudent()));
        }

        //[HttpGet("generate-admission-number/{SchoolId}")]
        //public async Task<IActionResult> GenerateAdmissionNumber([FromRoute] int SchoolId)
        //{
        //    try
        //    {
        //        var school = await _schoolInterface.GetSchoolDetails(SchoolId);
        //        if (school == null)
        //        {
        //            return NotFound(new { message = "No data found" });
        //        }

        //        var admissionNumber = await _generateStudentAdmissionNumber.GenerateAdmissionNumberAsync(school);
        //        if (admissionNumber == null)
        //        {
        //            return NotFound(new { message = "Please ensure the school configuration is completed." });
        //        }

        //        string admissionPrefix = !string.IsNullOrEmpty(school.AdmissionNumberPrefix)
        //            ? school.AdmissionNumberPrefix
        //            : "School";

        //        return Ok(new
        //        {
        //            admissionPrefix,
        //            admissionNumber
        //        });
        //    }
        //    catch (DbUpdateConcurrencyException)
        //    {
        //        return StatusCode(StatusCodes.Status400BadRequest, new { message = "Error while generating student admission number, please try again" });
        //    }
        //    catch (Exception ex) { return StatusCode(StatusCodes.Status400BadRequest, new { message = ex.Message }); }
        //}



        [HttpPut("update-student/{studentId:int}")]
        public async Task<IActionResult> UpdateStudent([FromRoute] int studentId, [FromForm] UpdateStudentDto studentDto)
        {
            if (!ModelState.IsValid)
            {
                // Return only the error messages
                var errors = ModelState
                    .Where(ms => ms.Value!.Errors.Count > 0)
                    .Select(ms => new
                    {
                        Field = ms.Key,
                        Errors = ms.Value!.Errors.Select(e => e.ErrorMessage).ToArray()
                    })
                    .ToArray(); // Materialize the collection into an array

                return BadRequest(new { message = errors });
            }

            try
            {
                // 🔹 Handle caste name: find or create
                int? casteId = null;

                if (!string.IsNullOrWhiteSpace(studentDto.CasteName) && studentDto.ReligionId.HasValue)
                {
                    var existingCaste = await _context.Castes
                        .FirstOrDefaultAsync(c =>
                            c.Name.ToLower() == studentDto.CasteName.ToLower().Trim() &&
                            c.ReligionId == studentDto.ReligionId.Value);

                    if (existingCaste != null)
                    {
                        casteId = existingCaste.Id;
                    }
                    else
                    {
                        var newCaste = new Caste
                        {
                            Name = studentDto.CasteName.Trim(),
                            ReligionId = studentDto.ReligionId.Value
                        };

                        _context.Castes.Add(newCaste);
                        await _context.SaveChangesAsync();
                        casteId = newCaste.Id;
                    }
                }
                if (!studentDto.NationalityId.HasValue || studentDto.NationalityId == 0)
                    studentDto.NationalityId = null;

                if (!studentDto.stateId.HasValue || studentDto.stateId == 0)
                    studentDto.stateId = null;

                if (!studentDto.districtId.HasValue || studentDto.districtId == 0)
                    studentDto.districtId = null;

                if (!studentDto.MothertongueId.HasValue || studentDto.MothertongueId == 0)
                    studentDto.MothertongueId = null;

                if (!studentDto.residentstatusId.HasValue || studentDto.residentstatusId == 0)
                    studentDto.residentstatusId = null;

                if (!studentDto.ReligionId.HasValue || studentDto.ReligionId == 0)
                    studentDto.ReligionId = null;

                //if (Request.Form.Files.Count <= 0) return BadRequest("File Not Found");
                var studentModel = studentDto.ToUpdateStudent(casteId);

                if (studentDto.ProfileImageFile != null && Request.Form.Files.Count > 0)
                {
                    if (studentDto.ProfileImageFile != null && studentDto.ProfileImageFile?.Length > 2 * 1024 * 1024)
                    {
                        return StatusCode(StatusCodes.Status400BadRequest, new { message = "File size should not exceed 2 MB" });
                    }


                    string[] allowedFileExtentions = [".jpg", ".jpeg", ".png"];

                    string folderName = $"profile/{studentDto.FirstName}";

                    string createdImageName = await _fileService.SaveFileAsync(studentDto.ProfileImageFile!, allowedFileExtentions, folderName);
                    studentModel.ProfileImageName = $"/Uploads/{folderName}/{createdImageName}";

                }
                else if (!string.IsNullOrEmpty(studentDto.profileimagepath))
                    {
                    // String path case → preserve existing path
                    studentModel.ProfileImageName = studentDto.profileimagepath;
                }

                // Birth certificate validation
                if (studentDto.BirthCertificate != null && Request.Form.Files.Count > 0)
                {
                    if (studentDto.BirthCertificate != null&& studentDto.BirthCertificate?.Length > 2 * 1024 * 1024)
                    {
                        return StatusCode(StatusCodes.Status400BadRequest, new { message = "Birth Certificate size should not exceed 2 MB" });
                    }

                    string[] allowedFileExtentions = [".pdf"];
                    string folderName = $"Birth_Certificate/{studentDto.FirstName + studentDto.LastName}";
                    string createdImageName = await _fileService.SaveFileAsync(studentDto.BirthCertificate!, allowedFileExtentions, folderName);
                    studentModel.BirthCertificate = $"/Uploads/{folderName}/{createdImageName}";
                    // Check if file saving failed
                    if (createdImageName == null) return BadRequest(new { message = $"Only {string.Join(", ", allowedFileExtentions)} are allowed for Birth Certificate" });
                }
                else if (!string.IsNullOrEmpty(studentDto.birthcertificatepath))
                {
                    // String path case → preserve existing path
                    studentModel.BirthCertificate = studentDto.birthcertificatepath;
                }

                // oci card validation
                if (studentDto.OCIcard != null && Request.Form.Files.Count > 0 )
                {
                    if (studentDto.OCIcard != null && studentDto.OCIcard?.Length > 2 * 1024 * 1024)
                    {
                        return StatusCode(StatusCodes.Status400BadRequest, new { message = "OCI Card size should not exceed 2 MB" });
                    }

                    string[] allowedFileExtentions = [".pdf",".jpeg",".jpg",".png"];
                    string folderName = $"OCICard_Certificate/{studentDto.FirstName + studentDto.LastName}";
                    string createdImageName = await _fileService.SaveFileAsync(studentDto.OCIcard!, allowedFileExtentions, folderName);
                    studentModel.Ocicard = $"/Uploads/{folderName}/{createdImageName}";
                    // Check if file saving failed
                    if (createdImageName == null) return BadRequest(new { message = $"Only {string.Join(", ", allowedFileExtentions)} are allowed for OCI Card Certificate" });
                }
                else if (!string.IsNullOrEmpty(studentDto.ocicardpath))
                {
                    // String path case → preserve existing path
                    studentModel.Ocicard = studentDto.ocicardpath;
                }

                // passport validation
                if (studentDto.passportcopy != null )
                {
                    if (studentDto.passportcopy != null && studentDto.passportcopy?.Length > 2 * 1024 * 1024)
                    {
                        return StatusCode(StatusCodes.Status400BadRequest, new { message = "passportcopy size should not exceed 2 MB" });
                    }

                    string[] allowedFileExtentions = [".pdf"];
                    string folderName = $"Passport_Certificate/{studentDto.FirstName + studentDto.LastName}";
                    string createdImageName = await _fileService.SaveFileAsync(studentDto.passportcopy!, allowedFileExtentions, folderName);
                    studentModel.passportcopy = $"/Uploads/{folderName}/{createdImageName}";
                    // Check if file saving failed
                    if (createdImageName == null) return BadRequest(new { message = $"Only {string.Join(", ", allowedFileExtentions)} are allowed for Passport Copy" });
                }
                else if (!string.IsNullOrEmpty(studentDto.passportcopypath))
                {
                    // String path case → preserve existing path
                    studentModel.passportcopy = studentDto.passportcopypath;
                }




                var updatedStudent = await _studentInterface.UpdateStudetAsync(studentId, studentModel);

                if (updatedStudent is null) return NotFound(new { message = "No data found" });

                var response = new
                {
                    StudentId = updatedStudent.StudentId,
                    StudentCodePrefix = updatedStudent.StudentCodePrefix,
                    StudentCodeNumber = updatedStudent.StudentCodeNumber,
                    AdmissionPrefix = updatedStudent.AdmissionPrefix,
                    AdmissionNumber = updatedStudent.AdmissionNumber,
                    AcademicYear = updatedStudent.AcademicYear?.StartDate + " - " + updatedStudent.AcademicYear?.EndDate,
                    FirstName = updatedStudent.FirstName,
                    MiddelName = updatedStudent.MiddelName,
                    LastName = updatedStudent.LastName,
                    dob = updatedStudent.dob,
                    Gender = updatedStudent.Gender,
                    Religion = updatedStudent.Religion,
                    AdmissionDate = updatedStudent.AdmissionDate,
                    AadhaarCardNumber = updatedStudent.AadhaarCardNumber,
                    Email = updatedStudent.Email,
                    Mobile = updatedStudent.Mobile,
                    Address = updatedStudent.Address,
                    //State = updatedStudent.State,
                    //City = updatedStudent.City,
                    Landmark = updatedStudent.Landmark,
                    AlternateMobile = updatedStudent.AlternateMobile,
                    Class = new
                    {
                        classId = updatedStudent.ClassId,
                        ClassName = updatedStudent.Class?.Name ?? "No Class Assigned"
                    },

                    Divison = new
                    {
                        DivisionId = updatedStudent.DivisionId,
                        DiviosnName = updatedStudent.Division?.Name ?? "No Division Assigned",
                    },

                    AreaOfInterest = updatedStudent.AreaOfInteresets?.Select(interest =>
                        new
                        {

                            Id = interest.Id,
                            Areaofinterest = interest.Areaofinterest,
                        }
                    ),
                    Hobbies = updatedStudent.Hobbies?.Select(hobbie =>
                        new
                        {

                            Id = hobbie.Id,
                            Hobbie = hobbie.Hobbie,
                        }
                    ),
                    ProfileImage = updatedStudent.ProfileImageName,
                    BirthCertificate = updatedStudent.BirthCertificate,
                    TransferCertificate = updatedStudent.TransferCerificate
                };

                return Ok(response);
            }
            // Duplicate validation for aadhaar card
            catch (DbUpdateException ex) when (ex.InnerException is SqlException sqlEx && (sqlEx.Number == 2601 || sqlEx.Number == 2627))
            {
                return StatusCode(StatusCodes.Status409Conflict, new { message = "Please ensure that the Aadhaar Card Number is correct." });
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, new
                {
                    message = ex.Message,
                    inner = ex.InnerException?.Message
                });
            }

        }

        [HttpGet("get-studentsclassteacher/{teacherId}")]
        public async Task<IActionResult> GetStudentsbyclassteacher(string teacherId)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            var student = await _studentInterface.GetStudentsByTeacherIdAsync(teacherId);

            var studentDto = student.Select(s => s.ToGetStudent()).ToList();
            return Ok(studentDto);
        }

        [HttpGet("get-studentsby-class-divisions/{classid:int}/{divisionId:int}")]
        public async Task<IActionResult> GetStudentsByClassAndDivision(int classid, int divisionId)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            var student = await _studentInterface.GetStudentsByClassAndDivisionAsync(classid, divisionId);
            return Ok(student);

        }

        [HttpGet("get-studentsby-class-division-year-schools/{classId:int}/{divisionId:int}/{academicYearId:int}/{schoolId:int}")]
        public async Task<IActionResult> GetStudentsByClassDivisionYearSchool(int classId, int divisionId, int academicYearId, int schoolId)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            var students = await _studentInterface.GetStudentsByClassDivisionYearSchoolAsync(classId, divisionId, academicYearId, schoolId);
            return Ok(students);
        }


        [HttpGet("get-student-gender-stats/{schoolId}/{academicYearId}")]
        public async Task<IActionResult> GetStudentGenderStats([FromRoute] int schoolId, [FromRoute] int academicYearId)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var students = await _studentInterface.GetAllStudentAsync(schoolId, academicYearId);

            if (students == null || !students.Any())
            {
                return NotFound(new { message = "No students found for the provided school ID or Academic YearId." });
            }

            int totalStudents = students.Count();
            int totalBoys = students.Count(s => s.Gender == Gender.Male);
            int totalGirls = students.Count(s => s.Gender == Gender.Female);
            int totalOthers = students.Count(s => s.Gender == Gender.Others);

            double percentageBoys = totalStudents > 0 ? (double)totalBoys / totalStudents * 100 : 0;
            double percentageGirls = totalStudents > 0 ? (double)totalGirls / totalStudents * 100 : 0;
            double percentageOthers = totalStudents > 0 ? (double)totalOthers / totalStudents * 100 : 0;

            var result = new StudentGenderStatsDTO
            {
                TotalStudents = totalStudents,
                TotalBoys = totalBoys,
                TotalGirls = totalGirls,
                TotalOthers = totalOthers,
                PercentageBoys = percentageBoys,
                PercentageGirls = percentageGirls,
                PercentageOthers = percentageOthers
            };
            return Ok(result);
        }
        [HttpDelete("delete-student/{StudentId}")]
        public async Task<IActionResult> DeleteStudent([FromRoute] int StudentId)
        {
            try
            {
                var removedStudent = await _studentInterface.DeleteStudentAsync(StudentId);
                if (removedStudent == null) return BadRequest(new { message = "No data found" });
                return Ok(new { message = "student deleted" });
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError,
                    new { message = "Unable to delete student record. Please remove the student's academic history before proceeding with deletion.", Error = ex.Message });
            }

        }


        [HttpGet("get-student-by-parent/{parentId}")]
        public async Task<IActionResult> GetStudentsByParent(string parentId)
        {
            // Retrieve students linked to the parent
            var students = await _studentInterface.GetStudentsByParentId(parentId);

            // Map the students to DTOs
            var studentDetails = ParentstudentdetailMapper.ToParentStudentDetailDTO(students, parentId);

            return Ok(studentDetails);
        }

        [HttpGet("get-student-teachers/{studentId:int}")]
        public async Task<IActionResult> GetStudentTeachers([FromRoute] int studentId)
        {

            var teachers = await _studentInterface.GetStudentTeachersAsync(studentId);
            if (teachers == null) return NotFound(new { message = "No data found" });
            return Ok(teachers);
        }

        [HttpGet("student-filter-by-admissiondate")]
        public async Task<IActionResult> GetFilteredStudents(
        [FromQuery] string filterType = "All",
        [FromQuery] DateTime? admissionDate = null)
        {
            var students = await _studentInterface.GetFilteredStudentsAsync(filterType, admissionDate);

            if (students == null || !students.Any())
            {
                return NotFound(new { message = "No students found for the given criteria." });
            }
            var studentDtos = students.Select(s => s.ToFilterStudent());

            return Ok(studentDtos);
        }

        [HttpGet("student-search-by-name")]
        public async Task<IActionResult> SearchStudents([FromQuery] string? name, [FromQuery] string? admissionNumber, [FromQuery] string? studentCode)
        {
            try
            {
                var students = await _studentInterface.SearchStudentsAsync(name, admissionNumber, studentCode);
                return Ok(students);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "An error occurred while searching for students.", error = ex.Message });
            }
        }

        //[HttpGet("get-student-attendance-summary")]
        //public async Task<IActionResult> GetStudentAttendanceSummary([FromQuery] int? classId, [FromQuery] int? divisionId)
        //{
        //    try
        //    {
        //        // Get today's date as DateOnly
        //        var today = DateOnly.FromDateTime(DateTime.Now);

        //        // Base query for students
        //        var studentQuery = _studentInterface.GetAllStudentsQueryable();

        //        // Apply class filter if provided
        //        if (classId.HasValue)
        //        {
        //            studentQuery = studentQuery.Where(s => s.ClassId == classId);
        //        }

        //        if (divisionId.HasValue)
        //        {
        //            studentQuery = studentQuery.Where(s => s.DivisionId == divisionId);
        //        }

        //        // Get total students
        //        var totalStudents = await studentQuery.CountAsync();

        //        // Query attendance
        //        var attendanceQuery = _context.attendances
        //            .Where(a => a.Attendancedate.Equals(today));

        //        if (classId.HasValue)
        //        {
        //            attendanceQuery = attendanceQuery.Where(a => a.classid == classId);
        //        }

        //        if (divisionId.HasValue)
        //        {
        //            attendanceQuery = attendanceQuery.Where(a => a.divisionid == divisionId);
        //        }

        //        // Get students present today
        //        var studentsPresentToday = await attendanceQuery.CountAsync(a => a.AttendanceStatus == true);

        //        // Calculate absent students
        //        var studentsAbsentToday = totalStudents - studentsPresentToday;

        //        // Calculate attendance percentage
        //        var attendancePercentage = totalStudents > 0
        //            ? (studentsPresentToday / (double)totalStudents) * 100
        //            : 0;

        //        // Create response
        //        var response = new StudentAttendanceSummaryDTO
        //        {
        //            TotalStudents = totalStudents,
        //            StudentsPresentToday = studentsPresentToday,
        //            StudentsAbsentToday = studentsAbsentToday,
        //            AttendancePercentage = Math.Round(attendancePercentage, 2)
        //        };

        //        return Ok(response);
        //    }
        //    catch (Exception ex)
        //    {
        //        return StatusCode(StatusCodes.Status500InternalServerError, new { message = ex.Message });
        //    }
        //}

        //[HttpPost("student-bulk-import/{schoolId:int}/{academicYearId:int}")]
        //public async Task<IActionResult> BulkImportStudents(IFormFile excelFile, [FromRoute] int schoolId, [FromRoute] int academicYearId)
        //{
        //    if (!ModelState.IsValid)
        //        return BadRequest(ModelState);

        //    // Fetch current user
        //    //string userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        //    //var user = await _context.Users
        //    //                         .AsNoTracking()
        //    //                         .FirstOrDefaultAsync(u => u.Id == userId);

        //    //if (user == null)
        //    //    return Unauthorized(new { message = "Access denied" });

        //    if (excelFile == null || excelFile.Length == 0)
        //        return BadRequest(new { message = "No file uploaded" });

        //    // Parse the Excel file
        //    using var package = new ExcelPackage(excelFile.OpenReadStream());
        //    var worksheet = package.Workbook.Worksheets.FirstOrDefault();
        //    if (worksheet == null)
        //        return BadRequest(new { message = "Invalid Excel file." });

        //    var studentData = new List<StudentBulkImportDto>();
        //    var invalidRows = new List<string>();

        //    // Parallelize Excel reading for performance
        //    Parallel.For(2, worksheet.Dimension.End.Row + 1, row =>
        //    {
        //        try
        //        {
        //            var student = new StudentBulkImportDto
        //            {
        //                StudentData = new CreateStudentDTO
        //                {
        //                    FirstName = worksheet.Cells[row, 1].Text.Trim(),
        //                    LastName = worksheet.Cells[row, 2].Text.Trim(),
        //                    Email = worksheet.Cells[row, 3].Text.Trim(),
        //                    //AdmissionDate = DateTime.TryParse(worksheet.Cells[row, 4].Text.Trim(), out var admissionDate)
        //                    //                ? admissionDate
        //                    //                : DateTime.UtcNow,
        //                    dob = DateOnly.TryParse(worksheet.Cells[row, 4].Text.Trim(), out var dob)
        //                           ? dob
        //                           : DateOnly.MinValue,
        //                    IsBusFacilityEnabled = bool.TryParse(worksheet.Cells[row, 5].Text.Trim(), out var isBusEnabled) && isBusEnabled,
        //                    Gender = Enum.TryParse<Gender>(worksheet.Cells[row, 6].Text.Trim(), ignoreCase: true, out var gender) ? gender : Gender.Others

        //                },
        //                PrimaryParent = new CreateParentDTO
        //                {
        //                    FirstName = worksheet.Cells[row, 7].Text.Trim(),
        //                    LastName = worksheet.Cells[row, 8].Text.Trim(),
        //                    PhoneNumber = worksheet.Cells[row, 9].Text.Trim(),
        //                    Email = worksheet.Cells[row, 10].Text.Trim(),
        //                    isParentLoginRequired = bool.TryParse(worksheet.Cells[row, 11].Text.Trim(), out var parentLogin) && parentLogin,
        //                    Relationship = Enum.TryParse<RelationShip>(worksheet.Cells[row, 12].Text.Trim(), ignoreCase: true, out var primaryRelationShip) ? primaryRelationShip : RelationShip.Guardian,

        //                    Profession = worksheet.Cells[row, 13].Text.Trim(),
        //                    Qualification = worksheet.Cells[row, 14].Text.Trim(),

        //                },
        //                SecondaryParent = new CreateParentDTO
        //                {
        //                    FirstName = worksheet.Cells[row, 15].Text.Trim(),
        //                    LastName = worksheet.Cells[row, 16].Text.Trim(),
        //                    PhoneNumber = worksheet.Cells[row, 17].Text.Trim(),
        //                    Email = worksheet.Cells[row, 18].Text.Trim(),
        //                    Relationship = Enum.TryParse<RelationShip>(worksheet.Cells[row, 19].Text.Trim(), ignoreCase: true, out var secondaryRelationShip) ? secondaryRelationShip : RelationShip.Guardian,

        //                    Profession = worksheet.Cells[row, 20].Text.Trim(),
        //                    Qualification = worksheet.Cells[row, 21].Text.Trim(),
        //                }
        //            };

        //            lock (studentData)
        //            {
        //                studentData.Add(student);
        //            }
        //        }
        //        catch
        //        {
        //            lock (invalidRows)
        //            {
        //                invalidRows.Add(row.ToString());
        //            }
        //        }
        //    });

        //    // Handle validation for bulk data
        //    var validStudents = studentData
        //        .Where(student =>
        //            !string.IsNullOrWhiteSpace(student.StudentData.FirstName) &&
        //            !string.IsNullOrWhiteSpace(student.StudentData.LastName) &&
        //            student.StudentData.dob > DateOnly.MinValue)
        //        .ToList();

        //    // Add rows that failed validation
        //    //invalidRows.AddRange(studentData.Except(validStudents).Select(sd => studentData.IndexOf(sd) + 2));

        //    if (invalidRows.Any())
        //    {
        //        return BadRequest(new
        //        {
        //            message = "Validation failed for some rows.",
        //            invalidRows = invalidRows
        //        });
        //    }

        //    Console.WriteLine($"inValid students \n\n {invalidRows}");

        //    // Batch database operations
        //    var result = await _studentInterface.ImportStudentAsync(validStudents, schoolId, academicYearId);
        //    return Ok(result);
        //}
        [HttpGet("Get-Student-Academic-performance/{studentId}")]
        public async Task<IActionResult> GetStudentExams(int studentId, int academicyearId)
        {
            var exams = await _studentInterface.GetStudentExamsAsync(studentId, academicyearId);

            if (exams == null || exams.Count == 0)
                return NotFound("No exams found for the student");

            return Ok(exams);
        }

        [HttpGet("get-students-in-class/{teacherId}/{classId:int}/{divisionId:int}")]
        public async Task<IActionResult> GetStudentsByClass([FromRoute] string teacherId, [FromRoute] int classId, [FromRoute] int divisionId)
        {
            try
            {
                var students = await _studentInterface.GetStudentsInClass(teacherId, classId, divisionId);
                if (students == null || students.Count == 0)
                    return NotFound("No students found for the class");

                return Ok(students);
            }
            catch (Exception ex)
            {
                return Ok(new { message = ex.Message });
            }
        }

        [HttpGet("get-student-teacher/{studentId:int}")]
        public async Task<IActionResult> GetStudentTeacher([FromRoute] int studentId)
        {
            var stud = await _context.Students
                .Where(s => s.StudentId == studentId)
                .Select(s => new { s.ClassId, s.DivisionId, s.StudentId })
                .FirstOrDefaultAsync();

            if (stud == null || stud.ClassId == null)
            {
                return NotFound("Student not found or not assigned to a class.");
            }

            // Get class teacher
            Applicationuser classTeacher = await _classTeacher.GetClassTeacher(stud.ClassId.Value,stud.DivisionId.Value);

            // Get subject teachers
            List<GetStudentTeachersDto> subjectTeachers = await _studentInterface.GetTeachers(stud.StudentId);

            var result = new
            {
                ClassTeacher = classTeacher != null ? new
                {
                    classTeacher.Id,
                    TeacherName = classTeacher.FirstName + " " + classTeacher.LastName
                } : null,
                SubjectTeachers = subjectTeachers
            };

            return Ok(result);
        }
        [HttpGet("download-template")]
        public async Task<IActionResult> DownloadStudentParentTemplate(int schoolId)
        {
            var fileContent = await _studentInterface.GenerateStudentParentExcelTemplateAsync(schoolId);
            var fileName = "Student_Parent_Import_Template.xlsx";
            var contentType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";
            return File(fileContent, contentType, fileName);
        }
        [HttpPost("import-students")]
        public async Task<IActionResult> ImportStudents( IFormFile file, [FromQuery] int schoolId)
        {
            if (file == null || file.Length == 0)
                return BadRequest("Excel file is required.");

            var (success, errors) = await _studentInterface.ImportStudentsFromExcelAsync(file, schoolId);

            if (success)
            {
                return Ok(new { message = "All students imported successfully." });
            }
            else
            {
                return BadRequest(new
                {
                    //message = "Import failed. See errors for details.",
                    errors = errors
                });
            }
        }
        [HttpGet("export-students")]
        public async Task<IActionResult> ExportStudentsToExcel([FromQuery] int schoolId, [FromQuery]int? academicyearId, [FromQuery] int? classId,
    [FromQuery] int? divisionId)
        {
            var stopwatch = new System.Diagnostics.Stopwatch();

            Console.WriteLine($"Start fetching students at: {DateTime.Now:HH:mm:ss.fff}");
            stopwatch.Start();
            var students = await _studentInterface.GetStudentsWithParentAndEmergencyDetailsAsync(schoolId,academicyearId,classId,divisionId);
            stopwatch.Stop();
            Console.WriteLine($"Data fetched at: {DateTime.Now:HH:mm:ss.fff} | Duration: {stopwatch.ElapsedMilliseconds} ms");

            stopwatch.Restart();
            Console.WriteLine($"Start generating Excel at: {DateTime.Now:HH:mm:ss.fff}");
            using var package = new ExcelPackage();
            var worksheet = package.Workbook.Worksheets.Add("Students");

            // 1. Headers
            string[] headers = new string[]
            {
        "S.No", "Academicyear Admission Sought For", "Full Name", "Roll No", "Class", "Division",
        "Date Of Birth", "Admission Date", "Gender", "Aadhaar No", "Nationality", "Resident Status",
        "State", "District","City", "PinCode", "Address", "LandMark", "Religion", "Caste", "Category",
        "MotherTongue", "Blood type", "Transport Mode", "Busfacility Required", "Requested Pickuppoint",
        "Father Name", "Father Mobile", "Father Email", "Father Qualification", "Father Profession",
        "AdharCard No.", "Mother Name", "Mother Mobile", "Mother Email", "Mother Qualification",
        "Mother Profession", "AdharCard No.", "Guardian Name", "Guardian Mobile", "Guardian Email",
        "Guardian Qualification", "Guardian Profession", "AdharCard No.", "Relation", "Login Required",
        "Preferred Email for Communication", "Emergency Contact Name", "Relationship",
        "Emergency Contact Mobile", "Emergency Contact Email", "Previous School Name",
        "Last Class Attende", "Class To", "Year From", "Year To", "Previous AdmissionNumber","Syllabus","Specific Syllabus",
         "Sibiling","Reason For Leaving PreviousSchool",
        "Co-curricular Activities"
            };

            for (int col = 0; col < headers.Length; col++)
                worksheet.Cells[1, col + 1].Value = headers[col];

            using (var range = worksheet.Cells[1, 1, 1, headers.Length])
            {
                range.Style.Font.Bold = true;
                range.Style.Fill.PatternType = OfficeOpenXml.Style.ExcelFillStyle.Solid;
                range.Style.Fill.BackgroundColor.SetColor(System.Drawing.Color.LightGray);
            }

            // 2. Data rows
            for (int i = 0; i < students.Count; i++)
            {
                var student = students[i];
                int row = i + 2;

                worksheet.Cells[row, 1].Value = i + 1; // S.No
                worksheet.Cells[row, 2].Value = student.academicyear; // Admission sought for (string: Start-End)
                worksheet.Cells[row, 3].Value = student.FullName;
                worksheet.Cells[row, 4].Value = student.RollNo == 0 ? "" : student.RollNo.ToString();
                worksheet.Cells[row, 5].Value = student.ClassName;
                worksheet.Cells[row, 6].Value = student.DivisionName;
                worksheet.Cells[row, 7].Value =
                    student.Dob.HasValue ? student.Dob.Value.ToString("dd-MM-yyyy") : "";
                worksheet.Cells[row, 8].Value = student.AdmissionDate != default ? student.AdmissionDate.ToString("dd-MM-yyyy") : "";
                worksheet.Cells[row, 9].Value = student.Gender;
                worksheet.Cells[row, 10].Value = student.Aadhaar?.ToString();
                worksheet.Cells[row, 11].Value = student.nationality;
                worksheet.Cells[row, 12].Value = student.residentstatus;
                worksheet.Cells[row, 13].Value = student.State;
                worksheet.Cells[row, 14].Value = student.District;
                worksheet.Cells[row, 15].Value = student.City;
                worksheet.Cells[row, 16].Value = student.pincode==0?"":student.pincode.ToString();
                worksheet.Cells[row, 17].Value = student.Address;
                worksheet.Cells[row, 18].Value = student.landmark;
                worksheet.Cells[row, 19].Value = student.religion;
                worksheet.Cells[row, 20].Value = student.caste;
                worksheet.Cells[row, 21].Value = student.category;
                
                worksheet.Cells[row, 22].Value = student.mothertongue;
                worksheet.Cells[row, 23].Value = student.bloodtype;
                worksheet.Cells[row, 24].Value = student.transportmode;
                worksheet.Cells[row, 25].Value = student.isbusfacilityrequired ? "Yes" : "No";
                worksheet.Cells[row, 26].Value = student.requestedpickuppoint;

                worksheet.Cells[row, 27].Value = student.FatherName;
                worksheet.Cells[row, 28].Value = student.FatherMobile;
                worksheet.Cells[row, 29].Value = student.FatherEmail;
                worksheet.Cells[row, 30].Value = student.FatherQualification;
                worksheet.Cells[row, 31].Value = student.FatherProfession;
                worksheet.Cells[row, 32].Value = student.Adharcard;

                worksheet.Cells[row, 33].Value = student.MotherName;
                worksheet.Cells[row, 34].Value = student.MotherMobile;
                worksheet.Cells[row, 35].Value = student.MotherEmail;
                worksheet.Cells[row, 36].Value = student.MotherQualification;
                worksheet.Cells[row, 37].Value = student.MotherProfession;
                worksheet.Cells[row, 38].Value = student.Adharcardmother;

                worksheet.Cells[row, 39].Value = student.Name;
                worksheet.Cells[row, 40].Value = student.Mobile;
                worksheet.Cells[row, 41].Value = student.Email;
                worksheet.Cells[row, 42].Value = student.Qualification;
                worksheet.Cells[row, 43].Value = student.Profession;
                worksheet.Cells[row, 44].Value = student.Adharcardguardian;
                worksheet.Cells[row, 45].Value = student.relation;
                worksheet.Cells[row, 46].Value = student.loginrequired ? "Yes" : "No";
                worksheet.Cells[row, 47].Value = student.preferredemail;

                worksheet.Cells[row, 48].Value = student.EmergencyContactName;
                worksheet.Cells[row, 49].Value = student.EmergencyContactRelationship;
                worksheet.Cells[row,50].Value = student.EmergencyContactMobile;
                worksheet.Cells[row, 51].Value = student.EmergencyContactEmail;

                worksheet.Cells[row, 52].Value = student.previousschool;
                worksheet.Cells[row, 53].Value = student.lastclassattende;
                worksheet.Cells[row, 54].Value = student.classto;
                worksheet.Cells[row, 55].Value = student.yearfrom;
                worksheet.Cells[row, 56].Value = student.yearto;
                worksheet.Cells[row, 57].Value = student.previousadmissionnumber;
                worksheet.Cells[row, 58].Value = student.syllabus?.ToString();
                worksheet.Cells[row, 59].Value = student.specificsyllabbus;
                worksheet.Cells[row, 62].Value = student.Siblings;
                worksheet.Cells[row, 63].Value = student.reasonforleavingschool;

                worksheet.Cells[row, 64].Value = student.AreaOfInterest;
            }

            worksheet.Cells[worksheet.Dimension.Address].AutoFitColumns();

            var stream = new MemoryStream();
            package.SaveAs(stream);
            stream.Position = 0;

            return File(stream,
                "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                "StudentExport.xlsx");
        }
        [HttpPut("add-medical-details/{studentId:int}")]
        public async Task<IActionResult> AddmedicalDetails([FromRoute] int studentId, [FromForm] medicaldetailsdto detailsDto)
        {
            if (!ModelState.IsValid)
            {
                var errors = ModelState
                    .Where(ms => ms.Value!.Errors.Count > 0)
                    .Select(ms => new
                    {
                        Field = ms.Key,
                        Errors = ms.Value!.Errors.Select(e => e.ErrorMessage).ToArray()
                    })
                    .ToArray();

                return BadRequest(new { message = errors });
            }

            try
            {
                // Convert DTO into entity
                var medInfo = detailsDto.addmedicaldto();

                // Make sure student exists
                var student = await _studentInterface.GetStudentByIdAsync(studentId);
                if (student == null) return NotFound(new { message = "Student details not found" });

                // Handle medical reports upload
                if (detailsDto.medicalreports != null)
                {
                    if (detailsDto.medicalreports.Length > 2 * 1024 * 1024)
                    {
                        return BadRequest(new { message = "Medical report size should not exceed 2 MB" });
                    }

                    string[] allowedFileExtensions = [".pdf"];
                    string folderName = $"MedicalReports/{student.StudentCodePrefix + student.StudentCodeNumber}/{student.FirstName + student.LastName}";
                    string createdFileName = await _fileService.SaveFileAsync(detailsDto.medicalreports!, allowedFileExtensions, folderName);

                    if (createdFileName == null)
                    {
                        return BadRequest(new { message = $"Only {string.Join(", ", allowedFileExtensions)} are allowed for Medical Reports" });
                    }

                    medInfo.medicaldocuments = $"/Uploads/{folderName}/{createdFileName}";
                }

                // Save medical details
                var updatedMedicalInfo = await _studentInterface.AddmedicalDetailsAsync(studentId, medInfo);

                if (updatedMedicalInfo == null)
                {
                    return BadRequest(new { message = "Failed to add medical details, please try again" });
                }

                // Return only medical info response
                var response = new
                {
                    StudentId = updatedMedicalInfo.studentid,
                    MedicalId = updatedMedicalInfo.Id,
                    updatedMedicalInfo.longtermmedicalcondition,
                    updatedMedicalInfo.Allergies,
                    updatedMedicalInfo.specialneeds,
                    updatedMedicalInfo.medicaldocuments
                };

                return Ok(response);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }
        [HttpGet("Get-nationalities")]
        public async Task<IActionResult> GetNationalities()
        {
            var nationalities = await _studentInterface.GetNationalitiesAsync();

            if (nationalities == null || nationalities.Count == 0)
            {
                return NotFound("No nationalities found.");
            }

            var response = nationalities.Select(n => new
            {
                id = n.NationalityId,
                name = n.Name
            });

            return Ok(response);
        }
        [HttpGet("Get-mothertongue")]
        public async Task<IActionResult> Getmothertongue()
        {
            var motherTongues = await _studentInterface.GetMothertongueAsync();

            if (motherTongues == null || motherTongues.Count == 0)
            {
                return NotFound("No mothertongue found.");
            }

            var response = motherTongues.Select(n => new
            {
                id = n.Id,
                name = n.Name
            });

            return Ok(response);
        }
        [HttpGet("Get-residentalStatus")]
        public async Task<IActionResult> Getresidentstatus()
        {
            var res = await _studentInterface.GetresidentstatusAsync();

            if (res == null || res.Count == 0)
            {
                return NotFound("No residentstatus found.");
            }

            var response = res.Select(n => new
            {
                id = n.ResidentStatusId,
                name = n.Name,
                Description=n.Description,
            });

            return Ok(response);
        }
        [HttpGet("Get-religion")]
        public async Task<IActionResult> Getreligion()
        {
            var religions = await _studentInterface.GetreligionAsync();

            if (religions == null || religions.Count == 0)
            {
                return NotFound("No nationalities found.");
            }

            var response = religions.Select(n => new
            {
                id = n.Id,
                name = n.Name
            });

            return Ok(response);
        }
        [HttpGet("Get-caste")]
        public async Task<IActionResult> Getcaste(int religionId)
        {
            var caste = await _studentInterface.GetcasteAsync(religionId);

            if (caste == null || caste.Count == 0)
            {
                return NotFound("No caste found.");
            }

            var response = caste.Select(n => new
            {
                id = n.Id,
                name = n.Name,
                religionId=n.ReligionId
            });

            return Ok(response);
        }
    
     [HttpGet("Get-state")]
        public async Task<IActionResult> Getstate()
        {
            var nameofstates = await _studentInterface.GetstatesAsync();

            if (nameofstates == null || nameofstates.Count == 0)
            {
                return NotFound("No nstates found.");
            }

            var response = nameofstates.Select(n => new
            {
                id = n.Id,
                name = n.Name
            });

            return Ok(response);
        }
        [HttpGet("Get-district")]
        public async Task<IActionResult> Getdistrict(int stateId)
        {
            var distr = await _studentInterface.GetDistrictsAsync(stateId);

            if (distr == null || distr.Count == 0)
            {
                return NotFound("No caste found.");
            }

            var response = distr.Select(n => new
            {
                id = n.Id,
                name = n.Name,
                stateId = n.StateId,
            });

            return Ok(response);
        }
        [HttpGet("get-student-medical-information/{studentId:int}")]
        public async Task<IActionResult> GetMedicalHistoryAsync([FromRoute] int studentId)
        {
            var medicalHistory = await _studentInterface.GetStudentMedicalinformationAsync(studentId);

            if (medicalHistory == null || !medicalHistory.Any())
            {
                return NotFound(new { message = "No data found" });
            }

            var response = medicalHistory.Select(mh => new
            {
                medicalinformationId = mh.Id,
                longtermmedicalcondition = mh.longtermmedicalcondition,
                allergy = mh.Allergies,
                specialneeds = mh.specialneeds,
                medicaldocuments = mh.medicaldocuments

            });
            return Ok(response);
        }
        private string EmptyIfNa(string? value)
        {
            return string.IsNullOrWhiteSpace(value) || value == "NA" ? "" : value;
        }
        [HttpGet("list-students/v2/{schoolId}/{academicYearId}")]
        public async Task<IActionResult> GetAllStudentsV2Async([FromRoute] int schoolId, [FromRoute] int academicYearId)
        {
            try
            {
                var students = await _studentInterface.GetAllStudentV2Async(schoolId, academicYearId);

                if (students == null || students.Count == 0)
                    return NotFound(new { message = "No students found for the specified school and academic year." });

                return Ok(new
                {
                    message = "Students retrieved successfully using v2",
                    count = students.Count,
                    data = students
                });
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, new { message = ex.Message });
            }
        }

        [HttpGet("students/list/{schoolId:int}/{academicYearId:int}")]
        public async Task<IActionResult> ListMiniStudents(int schoolId, int academicYearId)
        {
            var students = await _studentInterface.GetStudentsListByAcademicYearAsync(schoolId, academicYearId);

            if (students == null || students.Count == 0)
                return NotFound(new { message = "No students found" });

            return Ok(students.Select(s => s.ToStudentListDto()));
        }
        [HttpGet("profile-completion/{studentId:int}")]
        public async Task<IActionResult> GetStudentProfileCompletion(int studentId)
        {
            try


            {
                var result = await _studentInterface.GetStudentProfileCompletionAsync(studentId);
                return Ok(result);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = "Error calculating profile completion: " + ex.Message });
            }
        }
        [HttpPost("update-rollnumbers")]
        public async Task<IActionResult> UpdateRollNumbers([FromBody] UpdateRollNumbersRequest request)
        {
            try
            {
                var result = await _studentInterface.UpdateStudentRollNumbersAsync(request);
                if (result)
                {
                    return Ok(new { message = "Roll numbers updated successfully." });
                }
                return BadRequest(new { message = "Failed to update roll numbers." });
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { message = ex.Message });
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
        [HttpGet("download-student-report")]
        public async Task<IActionResult> DownloadStudentReport(
    int classId, int divisionId, int academicYearId, int schoolId)
        {
            var students = await _studentInterface.GetStudentsByClassDivisionYearSchoolAsync(classId, divisionId, academicYearId, schoolId);

            if (students == null || !students.Any())
                return NotFound(new { message = "No students found for the given filters." });

            var fileBytes = StudentReportTemplateHelper.GenerateStudentReportTemplate(students);
            var fileName = $"Student_Report.xlsx";

            return File(fileBytes, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", fileName);
        }


    }

}
public static class StudentReportTemplateHelper
{
    public static byte[] GenerateStudentReportTemplate(List<GetStudentsClassInSchoolDto> students)
    {
        ExcelPackage.LicenseContext = LicenseContext.NonCommercial;
        using var package = new ExcelPackage();
        var ws = package.Workbook.Worksheets.Add("Student_Report");

        // Headers
        string[] headers = {
            "Roll No.",
            "Name",
            "Parent/Guardian Name",
            "Mobile Number",
            "Medical Status"
        };

        for (int i = 0; i < headers.Length; i++)
        {
            var cell = ws.Cells[1, i + 1];
            cell.Value = headers[i];
            cell.Style.Font.Bold = true;
            cell.Style.Fill.PatternType = ExcelFillStyle.Solid;
            cell.Style.Fill.BackgroundColor.SetColor(System.Drawing.Color.LightGray);
            cell.Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
            ws.Column(i + 1).AutoFit();
        }

        // Rows
        int row = 2;
        foreach (var student in students)
        {
            ws.Cells[row, 1].Value = student.RollNumber;
            ws.Cells[row, 2].Value = $"{student.FirstName} {student.MiddleName} {student.LastName}".Trim();
            ws.Cells[row, 3].Value = $"{student.ParentFirstName} {student.ParentMiddleName} {student.ParentLastName}".Trim();
            ws.Cells[row, 4].Value = student.PhoneNumber;

            // ✅ Color based on medical status
            ws.Cells[row, 5].Value = student.MedicationStatus == "Healthy" ? "Healthy" : "On Medication";
            if (student.MedicationStatus == "Healthy")
                ws.Cells[row, 5].Style.Font.Color.SetColor(System.Drawing.Color.Green);
            else
                ws.Cells[row, 5].Style.Font.Color.SetColor(System.Drawing.Color.Red);

            row++;
        }

        ws.Cells[ws.Dimension.Address].AutoFitColumns();
        return package.GetAsByteArray();
    }
}



