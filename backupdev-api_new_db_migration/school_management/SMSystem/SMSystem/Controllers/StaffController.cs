using DocumentFormat.OpenXml.InkML;
using DocumentFormat.OpenXml.Office2016.Excel;
using DocumentFormat.OpenXml.Spreadsheet;
using Humanizer;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NuGet.DependencyResolver;
using NuGet.Protocol.Core.Types;
using OfficeOpenXml;
using SMSystem.Entity.DatabaseContext;
using SMSystem.Entity.ModelDTO.StaffDTO;
using SMSystem.Entity.Models;
using SMSystem.Entity.Security;
using SMSystem.Services.Interfaces;
using SMSystem.Services.Mappers;
using SMSystem.Services.Repository;
using SMSystem.Services.Service.FileServices;
using System.Globalization;

namespace SMSystem.Controllers
{
    [Route("api/[controller]")]
    [ApiController]

    public class StaffController : ControllerBase
    {

        private readonly StaffInterface _staffinterface;
        private readonly IFileService _fileService;
        private readonly UserManager<Applicationuser> _userManager;
        private readonly DesignationInterface _designationInterface;
        private readonly ApplicationDbContext _context;
        private readonly StudentInterface _repo;
        public StaffController(ApplicationDbContext context, StaffInterface staffinterface, IFileService fileService, UserManager<Applicationuser> userManager, DesignationInterface designationInterface,StudentInterface repo)
        {
            _staffinterface = staffinterface;
            _fileService = fileService;
            _userManager = userManager;
            _designationInterface = designationInterface;
            _context = context;
            _repo = repo;

        }

        [HttpGet("get-all-staffs/{schoolId}")]
        public async Task<IActionResult> GetAllStaff([FromRoute] int schoolId)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var staffList = await _staffinterface.GetAllStaffsAsync(schoolId);

            // Fetch and assign designation, work experience, and certificates for each staff member
            var staffDtoList = new List<GetStaffDTO>();
            foreach (var staff in staffList)
            {
                // Fetch Designation
                var designation = await _designationInterface.GetDesignationByIdAsync(staff.StaffDesignationId);
                if (designation != null)
                {
                    staff.StaffDesignation = designation;
                }

                // Fetch Work Experiences
                List<GetStaffWorkExperienceDTO> workExperiences = await _context.StaffWorkexperiences
                    .Where(t => t.UserId == staff.Id)
                    .Select(f => new GetStaffWorkExperienceDTO
                    {
                        ExperienceId = f.Id,
                        Institute = f.Institute,
                        StartDate = f.StartDate,
                        EndDate = f.EndDate,
                        ExperienceDocumentString = f.ExperienceFilePath,
                    })
                    .ToListAsync();

                // Fetch Certificates
                //List<string> certificates = await _context.StaffCertificates
                //    .Where(t => t.StaffId == staff.Id && t.FilePath != null)
                //    .Select(f => f.FilePath)
                //    .ToListAsync();

                // Map Staff to DTO
                var staffDTO = staff.ToGetStaff();
                //staffDTO.QualificationCertificates = certificates;
                staffDTO.ExperienceCertificates = workExperiences;

                staffDtoList.Add(staffDTO);
            }

            return Ok(staffDtoList);
        }


        [HttpGet("get-staff-details/{staffId}")]
        public async Task<IActionResult> GetStaffById(int staffId)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            var staff = await _context.Staffs
                .Where(t => t.Id == staffId)
                .FirstOrDefaultAsync();
            if (staff == null)
            {
                return NotFound(new { message = "No data found" });
            }

            var sta = await _staffinterface.GetStaffByIdAsync(staffId);
            if (sta == null)
            {
                return NotFound(new { message = "data not found" });
            }

            var designation = await _designationInterface.GetDesignationByIdAsync(sta.StaffDesignationId);
            if (designation != null)
            {
                sta.StaffDesignation = designation;
            }
            List<GetStaffWorkExperienceDTO> experienceCertificate = await _context.StaffWorkexperiences
                       .Where(t => t.UserId == staff.Id)
                       .Select(f => new GetStaffWorkExperienceDTO
                       {
                           ExperienceId = f.Id,
                           Institute = f.Institute,
                           StartDate = f.StartDate,
                           EndDate = f.EndDate,
                           ExperienceDocumentString = f.ExperienceFilePath,
                       })
                       .ToListAsync();
            //List<string> certificate = await _context.StaffCertificates
            //           .Where(t => t.StaffId == sta.Id && t.FilePath != null)
            //           .Select(f => f.FilePath)
            //           .ToListAsync();


            var staffDTO = sta.ToGetStaff();
            //DateOnly today = DateOnly.FromDateTime(DateTime.Today);
            //DateOnly startOfMonth = new DateOnly(today.Year, today.Month, 1);

            //// Get attendance records from DB (just once)
            //var attendanceRecords = await _context.attendancesstaffs
            //    .Where(a => a.staffid == staffId &&
            //                a.attendancestafflog.Attendancedate >= startOfMonth &&
            //                a.attendancestafflog.Attendancedate <= today)
            //    .Select(a => new
            //    {
            //        a.attendancestafflog.Attendancedate,
            //        a.AttendanceStatus
            //    })
            //    .ToListAsync();

            //// Create a dictionary for quick lookup
            //var attendanceDict = attendanceRecords.ToDictionary(x => x.Attendancedate, x => x.AttendanceStatus);

            //// Build full list of dates
            //List<AttendanceDTO> attendanceList = new List<AttendanceDTO>();

            //for (DateOnly date = today; date >= startOfMonth; date = date.AddDays(-1))
            //{
            //    attendanceList.Add(new AttendanceDTO
            //    {
            //        AttendanceDate = date,
            //        AttendanceStatus = attendanceDict.ContainsKey(date) ? attendanceDict[date] : false
            //    });
            //}

            //// Assign to DTO
            //staffDTO.AttendanceDetails = attendanceList;

            //staffDTO.QualificationCertificates = certificate;
            staffDTO.ExperienceCertificates = experienceCertificate;
            return Ok(staffDTO);
        }
        [HttpPost("create-staff")]
        public async Task<IActionResult> CreateStaff([FromForm] CreateStaffDTO staff)
        {
            // Validate the model
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            // Validate Resume
            if (staff.Resume == null)
            {
                return BadRequest(new { message = "Please provide Resume File" });
            }

            // Validate Designation
            var designation = await _designationInterface.GetDesignationByIdAsync(staff.designationId);
            if (designation == null)
            {
                return BadRequest(new { message = "Designation Required" });
            }

            // Validate Certificates
            //if (staff.QualificationCertificates == null)
            //{
            //    return BadRequest(new { message = "Please provide at least one certificate file." });
            //}

            // File type restrictions
            string[] allowedCertificateExtensions = { ".pdf", ".doc", ".docx", ".jpg", ".jpeg", ".png" };
            string[] allowedProfileImageExtensions = { ".jpg", ".jpeg", ".png" };
            string[] allowedResumeExtensions = { ".pdf", ".doc", ".docx", ".txt", ".rtf" };

            // Define folders
            string certificateFolderName = $"Certificates/{staff.FirstName}";
            string profileImageFolderName = $"profile/{staff.FirstName}";
            string resumeFolderName = $"Resume/{staff.FirstName}";

            // Initialize storage for successfully saved certificates
            var savedCertificateNames = new List<string>();

            // Start a transaction for atomicity
            using (var transaction = await _context.Database.BeginTransactionAsync())
            {
                try
                {
                    // Convert DTO to entity
                    var convertedStaff = staff.ToCreateStaff();

                    // Save profile image if provided
                    if (staff.ProfileImage != null)
                    {
                        var profileImageName = await _fileService.SaveFileAsync(staff.ProfileImage, allowedProfileImageExtensions, profileImageFolderName);
                        if (string.IsNullOrEmpty(profileImageName))
                        {
                            throw new Exception("Failed to save profile image.");
                        }
                        convertedStaff.ProfileImageName = $"Uploads/{profileImageFolderName}/{profileImageName}";
                    }

                    //if (staff.QualificationCertificates != null)
                    //{
                    //    var certificateName = await _fileService.SaveFileAsync(staff.QualificationCertificates, allowedCertificateExtensions, certificateFolderName);
                    //    if (string.IsNullOrEmpty(certificateName))
                    //    {
                    //        throw new Exception("Invalid file type for QualificationCertificates. Please upload a supported file format.");
                    //    }
                    //    convertedStaff.QualificationCertificates = $"{certificateFolderName}/{certificateName}";
                    //}

                    // Save resume
                    var resumeFileName = await _fileService.SaveFileAsync(staff.Resume, allowedResumeExtensions, resumeFolderName);
                    if (string.IsNullOrEmpty(resumeFileName))
                    {
                        throw new Exception("Failed to save resume file.");
                    }
                    convertedStaff.ResumeFileName = $"Uploads/{resumeFolderName}/{resumeFileName}";

                    // Save staff entity
                    var newStaff = await _staffinterface.CreateStaffAsync(convertedStaff);
                    if (newStaff == null)
                    {
                        throw new Exception("Failed to create staff.");
                    }
                    await _context.SaveChangesAsync();

                    // Commit the transaction
                    await transaction.CommitAsync();

                    // Return success response
                    return Ok(newStaff.ToGetStaff());
                }
                catch (Exception ex)
                {
                    // Rollback transaction on error
                    await transaction.RollbackAsync();
                    return BadRequest(new { message = $"Error: {ex.Message}" });
                }
            }
        }


        [HttpPut("update-staff/{StaffId}")]
        public async Task<IActionResult> UpdateStaffById([FromRoute] int StaffId, [FromForm] UpdateStaffDTO staffDto)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            var existingStaff = await _staffinterface.GetStaffByIdAsync(StaffId);
            if (existingStaff == null) return NotFound("Staff Not Found");

            string[] allowedFileExtentions = [".jpg", ".jpeg", ".png"];
            string folderName = $"GradeBookTemplate/{staffDto.FirstName}";

            var convertedStaff = staffDto.ToUpdateStaff();


            if (staffDto.ProfileImage != null)
            {
                string[] allowedFileExtensions = [".jpg", ".jpeg", ".png"];
                string imageFolderName = $"profile/{staffDto.FirstName}";
                //Save Profile
                string ImageName = await _fileService.SaveFileAsync(staffDto.ProfileImage, allowedFileExtensions, imageFolderName);
                convertedStaff.ProfileImageName = $"Uploads/{imageFolderName}/{ImageName}";
            }
            if (staffDto.Resume != null)
            {
                string[] documentFileExtensions = { ".pdf", ".doc", ".docx", ".txt", ".rtf" };
                string resumeFolderName = $"Resume/{staffDto.FirstName}";
                // Save resume
                string resumeFileName = await _fileService.SaveFileAsync(staffDto.Resume, documentFileExtensions, resumeFolderName);
                convertedStaff.ResumeFileName = $"Uploads/{resumeFolderName}/{resumeFileName}";
            }

            //if (staffDto.QualificationCertificates != null)
            //{
            //    const int maxFileSize = 3 * 1024 * 1024; // 3 MB
            //    var allowedExtensions = new Dictionary<string, string[]>
            //{
            //    { "ProfileImage", new[] { ".jpg", ".jpeg", ".png" } },
            //    { "Certificates", new[] { ".pdf", ".doc", ".docx" } },
            //    { "Resume", new[] { ".pdf" } }
            //}; ;
            //    string resumeFolderName = $"Certificates/{staffDto.FirstName}";
            //    // Save resume
            //    var qualificationCertificates = await _fileService.SaveFileAsync(staffDto.QualificationCertificates, allowedExtensions["Certificates"], $"Qualification/{staffDto.FirstName + staffDto.LastName}");
            //    convertedStaff.ResumeFileName = $"Uploads/{resumeFolderName}/{qualificationCertificates}";
            //}

            var updatedStaff = await _staffinterface.UpdateStaffByIdAsync(StaffId, convertedStaff);

            if (updatedStaff != null)
            {
                var desgination = await _designationInterface.GetDesignationByIdAsync(updatedStaff.StaffDesignationId);
                if (desgination != null)
                {

                    updatedStaff.StaffDesignation = desgination;
                }
                // Fetch experience certificates
                List<GetStaffWorkExperienceDTO> experienceCertificates = await _context.StaffWorkexperiences
                    .Where(t => t.UserId == StaffId)
                    .Select(f => new GetStaffWorkExperienceDTO
                    {
                        ExperienceId = f.Id,
                        Institute = f.Institute,
                        StartDate = f.StartDate,
                        EndDate = f.EndDate,
                        ExperienceDocumentString = f.ExperienceFilePath,
                    })
                    .ToListAsync();

                var updatedStaffDTO = updatedStaff.ToGetStaff();
                updatedStaffDTO.ExperienceCertificates = experienceCertificates;

                return Ok(updatedStaff.ToGetStaff());
            }

            return BadRequest(new { message = "Something went wrong!" });
        }

        [HttpDelete("delete-staff/{StaffId}")]
        public async Task<IActionResult> DeleteStaff([FromRoute] int StaffId)
        {

            var staff = await _staffinterface.DeleteStaffByIdAsync(StaffId);
            if (staff is null) return NotFound(new { message = "data not found" });
            return Ok(new { message = "data deleted" });

        }

        [HttpGet("get-total-staff-count/{schoolId}")]
        public async Task<IActionResult> GetTotalStaffCount([FromRoute] int schoolId)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var totalStaffCount = await _staffinterface.GetTotalStaffCountAsync(schoolId);
            return Ok(new { TotalStaffCount = totalStaffCount });
        }

        [HttpGet("get-total-teacher-count/{schoolId}")]
        public async Task<IActionResult> GetTotalTeacherCount([FromRoute] int schoolId)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var totalTeacherCount = await _staffinterface.GetTotalTeacherCountAsync(schoolId);
            return Ok(new { TotalTeacherCount = totalTeacherCount });
        }

        [HttpGet("get-total-staff-teacher-count/{schoolId}")]
        public async Task<IActionResult> GetTotalStaffAndTeacherCount([FromRoute] int schoolId)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var result = await _staffinterface.GetTotalStaffAndTeacherCountAsync(schoolId);

            return Ok(new
            {
                TotalStaffCount = result.TotalStaffCount,
                TotalTeacherCount = result.TotalTeacherCount,
                TotalCount = result.TotalStaffCount + result.TotalTeacherCount
            });
        }

        [HttpGet("search staff")]
        public async Task<ActionResult<IEnumerable<Staff>>> SearchStaffs([FromQuery] StaffSearchDto searchDto)
        {
            var result = await _staffinterface.SearchStaffsAsync(searchDto);

            if (!result.Any())
            {
                return NotFound("No Staffs found matching the criteria.");
            }

            return Ok(result);
        }

        [HttpPost("Staff-workexperience/{StaffId}")]
        public async Task<IActionResult> AddWorkExperience([FromRoute] int StaffId, [FromForm] StaffWorkexperienceDto expDtos)
        {
            try
            {

                var Staff = await _context.Staffs.FindAsync(StaffId);
                if (Staff == null)
                {
                    return BadRequest(new { message = "Staff details not found" });
                }

                // Validate date range
                if (expDtos.StartDate > expDtos.EndDate)
                {
                    return BadRequest(new { message = "Start date cannot be later than end date." });
                }
                if (expDtos.StartDate == expDtos.EndDate)
                {
                    return BadRequest(new { message = "Start date should not be same as end date." });
                }
                var alreadyWorkExperience = await _context.StaffWorkexperiences
      .Where(We => We.UserId == StaffId &&
          !(expDtos.EndDate < We.StartDate || expDtos.StartDate > We.EndDate)) // Check for overlapping dates
      .FirstOrDefaultAsync();

                if (alreadyWorkExperience != null)
                {
                    return BadRequest(new { message = "Work experience already exists in this date range." });
                }

                string[] allowedExtensions = { ".pdf", ".doc", ".docx", ".jpeg", ".png" };

                if (expDtos.Document != null)
                {
                    var extension = Path.GetExtension(expDtos.Document.FileName).ToLowerInvariant();

                    if (!allowedExtensions.Contains(extension))
                    {
                        return BadRequest(new { message = "Invalid file type. Allowed types: PDF, DOC, DOCX, JPEG, PNG." });
                    }
                }
                var experienceFilesResut = await _staffinterface.HandleworkExpericeneSave(expDtos.Document, Staff);

                var newExperience = new StaffWorkexperience
                {
                    UserId = StaffId,
                    Institute = expDtos.Institute,
                    StartDate = expDtos.StartDate,
                    EndDate = expDtos.EndDate,
                    ExperienceFilePath = $"Uploads/experience/{Staff.FirstName + Staff.LastName}/{experienceFilesResut}"
                };

                await _context.StaffWorkexperiences.AddAsync(newExperience);
                await _context.SaveChangesAsync();

                var response = new
                {
                    experienceId = newExperience.Id,
                    Institute = newExperience.Institute,
                    StartDate = newExperience.StartDate,
                    EndDate = newExperience.EndDate,
                    Document = newExperience.ExperienceFilePath,
                };

                return Ok(response);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, new { message = ex.Message });
            }
        }
        [HttpPut("update-workexperience/{StaffId}/{experienceId:int}")]
        public async Task<IActionResult> UpdateWorkexperience([FromRoute] int StaffId, [FromRoute] int experienceId, [FromForm] UpdateStaffWorkexperienceDto expDto)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            var Staff = await _context.Staffs.FindAsync(StaffId);
            if (Staff is null) return BadRequest(new { message = "Staff not found" });

            var experience = await _context.StaffWorkexperiences.FindAsync(experienceId);
            if (experience is null) return BadRequest(new { message = "Experience not found" });

            // Validate date range
            if (expDto.StartDate > expDto.EndDate)
            {
                return BadRequest(new { message = "Start date cannot be later than end date." });
            }
            var alreadyWorkExperience = await _context.StaffWorkexperiences
  .Where(We => We.UserId == StaffId &&
      !(expDto.EndDate < We.StartDate || expDto.StartDate > We.EndDate) && (We.Id != experienceId)) // Check for overlapping dates
  .FirstOrDefaultAsync();
            if (alreadyWorkExperience != null)
            {
                return BadRequest(new { message = "Work experience already exists in this date range." });
            }

            experience.Institute = expDto.Institute;
            experience.StartDate = expDto.StartDate;
            experience.EndDate = expDto.EndDate;

            if (expDto.Document is not null)
            {
                var experienceFilesResut = await _staffinterface.HandleworkExpericeneSave(expDto.Document, Staff);
                experience.ExperienceFilePath = $"Uploads/experience/{Staff.FirstName + Staff.LastName}/{experienceFilesResut}";
            }

            await _context.SaveChangesAsync();

            var response = new
            {
                experienceId = experience.Id,
                Institute = experience.Institute,
                StartDate = experience.StartDate,
                EndDate = experience.EndDate,
                Document = experience.ExperienceFilePath,
            };

            return Ok(response);
        }


        [HttpDelete("remove-workexperience/{StaffId}/{experienceId:int}")]
        public async Task<IActionResult> RemoveWorkexperience([FromRoute] int StaffId, [FromRoute] int experienceId)
        {
            Staff? Staff = await _context.Staffs.FindAsync(StaffId);
            if (Staff is null) return BadRequest(new { message = "Staff not found" });

            StaffWorkexperience? experience = await _context.StaffWorkexperiences.FindAsync(experienceId);
            if (experience is null) return BadRequest(new { message = "Experience not found" });

            _context.StaffWorkexperiences.Remove(experience);
            // Save changes to the database
            await _context.SaveChangesAsync();
            return Ok(new { message = "data removed" });
        }

        [HttpGet("GetStaffWorkExperience/{staffId}")]
        public async Task<IActionResult> GetStaffWorkExperience(int staffId)
        {
            var experiences = await _staffinterface.GetStaffWorkExperienceByStaffIdAsync(staffId);

            if (experiences == null || !experiences.Any())
            {
                return NotFound(new { Message = "No work experience found for this staff member." });
            }

            var staffName = experiences.FirstOrDefault()?.Staff != null
                ? $"{experiences.First().Staff.FirstName} " +
                  $"{(string.IsNullOrEmpty(experiences.First().Staff.MiddleName) ? "" : experiences.First().Staff.MiddleName + " ")}" +
                  $"{experiences.First().Staff.LastName}".Trim()
                : null;

            var response = new
            {
                StaffId = staffId,
                StaffName = staffName,
                DesignationId = experiences.FirstOrDefault()?.Staff?.StaffDesignation?.DesignationId ?? 0,
                DesignationName = experiences.FirstOrDefault()?.Staff?.StaffDesignation?.Name ?? "Unknown",
                City = experiences.FirstOrDefault()?.Staff?.City ?? "Unknown",
                State = experiences.FirstOrDefault()?.Staff?.State ?? "Unknown",
                Experiences = experiences.Select(s => new GetStaffWorkExperienceDTO
                {
                    ExperienceId = s.Id,
                    Institute = s.Institute,
                    StartDate = s.StartDate,
                    EndDate = s.EndDate,
                    ExperienceDocumentString = s.ExperienceFilePath
                }).ToList()
            };

            return Ok(response);
        }
        [HttpPost("Staff-Add-work")]
        public async Task<IActionResult> AddWork([FromForm] staffworkhistorydto workDtos)
        {
            try
            {
                // Check if staff exists
                var staff = await _context.Staffs.FindAsync(workDtos.staffId);
                if (staff == null)
                {
                    return BadRequest(new { message = "Staff details not found" });
                }
                var school = await _context.Schools.FindAsync(workDtos.schoolId);
                if (school == null)
                {
                    return BadRequest(new { message = "School details not found" });
                }
                // Convert DTO to entity
                var staffwork = workDtos.Tocreatework();

                // Save to database
                var createdWork = await _staffinterface.CreateStaffwork(staffwork);

                // Return the response
                var response = new
                {
                    StaffId = createdWork.Id,  // Corrected variable name
                    WorkDetails = createdWork.Workdetails,
                    AssignedDate = createdWork.Assigneddate,
                    AssignedTime = createdWork.AssignedTime
                };

                return Ok(response);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, new { message = ex.Message });
            }
        }

        [HttpGet("Get-Staff-Work/{StaffId}")]
        public async Task<IActionResult> GetStaffWorkHistory([FromRoute] int StaffId)
        {
            try
            {
                var staff = await _context.Staffs.FindAsync(StaffId);
                if (staff == null)
                {
                    return NotFound(new { message = "Staff not found" });
                }

                var workHistory = await _context.Staffworkhistory
                    .Where(w => w.staffId == StaffId)
                    .Select(w => new
                    {
                        Id = w.Id,
                        StaffId = w.staffId,
                        StaffName = w.Staff.FirstName,
                        WorkDetails = w.Workdetails,
                        AssignedDate = w.Assigneddate,
                        AssignedTime = w.AssignedTime.HasValue
                    ? DateTime.Today.AddTicks(w.AssignedTime.Value.Ticks).ToString("hh:mm tt", CultureInfo.InvariantCulture)
                    : null  // If null, return null
                    })
                    .ToListAsync();

                if (workHistory.Count() == 0) // Corrected usage of Count()
                {
                    return NotFound(new { message = "No work history found for this staff" });
                }

                return Ok(workHistory);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, new { message = ex.Message });
            }
        }


        [HttpGet("Get-All-Staff-Work/{SchoolId}")]
        public async Task<IActionResult> GetAllStaffWorkHistoryBySchool([FromRoute] int SchoolId)
        {
            try
            {
                var workHistory = await _context.Staffworkhistory
                    .Where(w => w.SchoolId == SchoolId) // ✅ Filtering by SchoolId
                    .Select(w => new
                    {
                        Id = w.Id,
                        StaffId = w.staffId,
                        StaffName = w.Staff.FirstName,
                        SchoolId = w.SchoolId,
                        WorkDetails = w.Workdetails,
                        AssignedDate = w.Assigneddate,
                        AssignedTime = w.AssignedTime.HasValue
                            ? DateTime.Today.AddTicks(w.AssignedTime.Value.Ticks).ToString("hh:mm tt", CultureInfo.InvariantCulture)
                            : null, // ✅ Handles null time values
                        StaffStatus = w.staffstatus.ToString()
                    })
                    .ToListAsync();

                if (!workHistory.Any())
                {
                    return NotFound(new { message = "No work history found for this school" });
                }

                return Ok(workHistory);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, new { message = ex.Message });
            }
        }
        [HttpGet("get-staff-attendance")]
        public async Task<IActionResult> GetStaffAttendance(int staffId, int academicYearId)
        {
            var staffExists = await _context.Staffs.AnyAsync(s => s.Id == staffId);
            if (!staffExists)
                return NotFound(new { message = "Staff not found" });

            var academicYear = await _context.AcademicYear
                .FirstOrDefaultAsync(a => a.AcademicYearId == academicYearId);

            if (academicYear == null)
                return NotFound(new { message = "Invalid academic year" });

            DateOnly startDate = academicYear.StartDate;
            DateOnly today = DateOnly.FromDateTime(DateTime.Today);

            var attendanceRecords = await _context.attendancesstaffs
                .Where(a => a.staffid == staffId && a.attendancestafflog.academicyearId == academicYearId)
                .Select(a => new
                {
                    a.attendancestafflog.Attendancedate,
                    a.AttendanceStatus
                })
                .ToListAsync();

            var attendanceLookup = attendanceRecords
                .ToDictionary(a => a.Attendancedate, a => a.AttendanceStatus);

            var attendanceList = new List<AttendanceDTO>();
            for (DateOnly date = startDate; date <= today; date = date.AddDays(1))
            {
                string status;
                if (attendanceLookup.ContainsKey(date))
                {
                    status = attendanceLookup[date] ? "Present" : "Absent";
                }
                else
                {
                    status = "Not Marked";
                }

                attendanceList.Add(new AttendanceDTO
                {
                    AttendanceDate = date,
                    AttendanceStatus = status
                });
            }

            return Ok(attendanceList.OrderByDescending(a => a.AttendanceDate).ToList());
        }
        [HttpGet("export-staff-excel/{schoolId}")]
        public async Task<IActionResult> ExportStaffExcel(int schoolId)
        {
            var excelBytes = await _staffinterface.GenerateStaffExcelAsync(schoolId);
            return File(excelBytes,
                "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                $"StaffDetails_{schoolId}.xlsx");
        }
        [HttpGet("download-staff-import-template")]
        public async Task<IActionResult> DownloadStaffImportTemplate(int schoolId)
        {
            var fileBytes = await _staffinterface.GenerateStaffImportTemplateAsync(schoolId);
            return File(fileBytes,
                "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                "StaffImportTemplate.xlsx");
        }
        [HttpPost("import-excel")]
        public async Task<IActionResult> ImportFromExcel(IFormFile file, [FromQuery] int schoolId)
        {
            try
            {
                if (file == null || file.Length == 0)
                    return BadRequest(new { message = "Invalid file" });

                using var stream = new MemoryStream();
                await file.CopyToAsync(stream);
                using var package = new ExcelPackage(stream);
                var worksheet = package.Workbook.Worksheets[0];
                int rowCount = worksheet.Dimension.Rows;

                var staffList = new List<StaffImportDTO>();
                var errorMessages = new List<string>();

                var existingEmails = await _context.Staffs
                    .Where(s => s.SchoolId == schoolId)
                    .Select(s => s.Email.ToLower())
                    .ToListAsync();

                var existingPhones = await _context.Staffs
                    .Where(s => s.SchoolId == schoolId)
                    .Select(s => s.PhoneNumber)
                    .ToListAsync();

                var excelEmails = new HashSet<string>();
                var excelPhones = new HashSet<string>();

                for (int row = 2; row <= rowCount; row++)
                {
                    bool rowHasError = false;

                    var firstName = worksheet.Cells[row, 1].Text;
                    var lastName = worksheet.Cells[row, 3].Text;
                    var gender = worksheet.Cells[row, 4].Text;
                    var dobText = worksheet.Cells[row, 5].Text;
                    var email = worksheet.Cells[row, 7].Text;
                    var phoneNumber = worksheet.Cells[row, 8].Text;

                    if (string.IsNullOrWhiteSpace(firstName) &&
                        string.IsNullOrWhiteSpace(lastName) &&
                        string.IsNullOrWhiteSpace(gender) &&
                        string.IsNullOrWhiteSpace(dobText) &&
                        string.IsNullOrWhiteSpace(email) &&
                        string.IsNullOrWhiteSpace(phoneNumber))
                    {
                        Console.WriteLine($"Row {row} skipped (empty).");
                        continue;
                    }

                    var dto = new StaffImportDTO
                    {
                        FirstName = firstName,
                        MiddleName = worksheet.Cells[row, 2].Text,
                        LastName = lastName,
                        Gender = gender,
                        DOB = _repo.ParseDateOnly(worksheet.Cells[row, 5]) ?? default,
                        JobType = worksheet.Cells[row, 6].Text,
                        Email = email,
                        PhoneNumber = phoneNumber,
                        AlternatePhoneNumber = worksheet.Cells[row, 9].Text,
                        Address = worksheet.Cells[row, 10].Text,
                        City = worksheet.Cells[row, 12].Text,
                        State = worksheet.Cells[row, 11].Text,
                        ZipCode = worksheet.Cells[row, 13].Text,
                        DateOfJoin = _repo.ParseDateOnly(worksheet.Cells[row, 14]),
                        DesignationName = worksheet.Cells[row, 15].Text,
                        ResumeFile = worksheet.Cells[row, 16].Text,
                        ProfileImageName = worksheet.Cells[row, 17].Text,
                        MaritalStatus = worksheet.Cells[row, 18].Text,
                        HighestQualification = worksheet.Cells[row,19].Text,
                        WorkExperiences = new List<WorkExperienceDTO>()
                    };

                    // Validation
                    var missingFields = new List<string>();
                    if (string.IsNullOrWhiteSpace(dto.FirstName)) missingFields.Add("FirstName");
                    if (string.IsNullOrWhiteSpace(dto.LastName)) missingFields.Add("LastName");
                    if (string.IsNullOrWhiteSpace(dto.Gender)) missingFields.Add("Gender");
                    if (dto.DOB == null) missingFields.Add("DOB");
                    if (string.IsNullOrWhiteSpace(dto.JobType)) missingFields.Add("JobType");
                    if (string.IsNullOrWhiteSpace(dto.MaritalStatus)) missingFields.Add("MartialStatus");
                    if (string.IsNullOrWhiteSpace(dto.Email)) missingFields.Add("Email");
                    if (string.IsNullOrWhiteSpace(dto.PhoneNumber)) missingFields.Add("PhoneNumber");
                    if (dto.DateOfJoin == null) missingFields.Add("DateOfJoin");
                    if (string.IsNullOrWhiteSpace(dto.DesignationName)) missingFields.Add("DesignationName");
                    if (string.IsNullOrWhiteSpace(dto.HighestQualification)) missingFields.Add("HighestQualification");

                    if (missingFields.Any())
                    {
                        errorMessages.Add($"Row {row}: Missing required fields - {string.Join(", ", missingFields)}");
                        rowHasError = true;
                    }

                    var lowerEmail = dto.Email.ToLower();
                    if (!excelEmails.Add(lowerEmail))
                    {
                        errorMessages.Add($"Row {row}: Duplicate email '{dto.Email}' found in Excel.");
                        rowHasError = true;
                    }

                    if (!excelPhones.Add(dto.PhoneNumber))
                    {
                        errorMessages.Add($"Row {row}: Duplicate phone '{dto.PhoneNumber}' found in Excel.");
                        rowHasError = true;
                    }

                    if (existingEmails.Contains(lowerEmail))
                    {
                        errorMessages.Add($"Row {row}: Email '{dto.Email}' already exists in the system.");
                        rowHasError = true;
                    }

                    if (existingPhones.Contains(dto.PhoneNumber))
                    {
                        errorMessages.Add($"Row {row}: Phone '{dto.PhoneNumber}' already exists in the system.");
                        rowHasError = true;
                    }

                    // Work experiences
                    for (int i = 0; i < 3; i++)
                    {
                        int baseIndex = 20 + (i * 4);
                        string institute = worksheet.Cells[row, baseIndex].Text;
                        string fromDateText = worksheet.Cells[row, baseIndex + 1].Text;
                        string toDateText = worksheet.Cells[row, baseIndex + 2].Text;
                        string fileName = worksheet.Cells[row, baseIndex + 3].Text;

                        bool anyFieldFilled = !string.IsNullOrWhiteSpace(institute) ||
                                              !string.IsNullOrWhiteSpace(fromDateText) ||
                                              !string.IsNullOrWhiteSpace(toDateText) ||
                                              !string.IsNullOrWhiteSpace(fileName);

                        if (anyFieldFilled)
                        {
                            var expErrors = new List<string>();

                            if (string.IsNullOrWhiteSpace(institute))
                                expErrors.Add("Institute");
                            if (!DateOnly.TryParse(fromDateText, out var start))
                                expErrors.Add("FromDate");
                            if (!DateOnly.TryParse(toDateText, out var end))
                                expErrors.Add("ToDate");
                            if (string.IsNullOrWhiteSpace(fileName))
                                expErrors.Add("ExperienceCertificate");

                            if (expErrors.Any())
                            {
                                errorMessages.Add($"Row {row} WorkExperience{i + 1}: Missing/Invalid fields - {string.Join(", ", expErrors)}");
                                rowHasError = true;
                                continue;
                            }

                            dto.WorkExperiences.Add(new WorkExperienceDTO
                            {
                                Institute = institute,
                                StartDate = start,
                                EndDate = end,
                                ExperienceFilePath = fileName,
                                FileFormat = Path.GetExtension(fileName)?.Trim('.')
                            });
                        }
                    }

                    // Only add to list if this row has no errors
                    if (!rowHasError)
                    {
                        staffList.Add(dto);
                    }
                }

                // ❌ If any error in any row, DO NOT import anything
                if (errorMessages.Any())
                {
                    return BadRequest(new { message = "Validation failed", errors = errorMessages });
                }
                if (!staffList.Any())
                {
                    return BadRequest(new { message = "No valid records to import." });
                }

                // ✅ All rows valid — proceed with import
                await _staffinterface.BulkImportStaffAsync(staffList, schoolId);
                return Ok(new { message = "Staff imported successfully." });
            }
            catch (Exception ex)
            {
                return BadRequest(new { error = ex.Message });
            }
        }
    }
}