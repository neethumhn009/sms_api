using Microsoft.AspNetCore.Mvc;
using SMSystem.Entity.DatabaseContext;
using SMSystem.Entity.ModelDTO.currentmedicationDTO;
using SMSystem.Entity.ModelDTO.MedicalHistoryDTO;
using SMSystem.Entity.Models;
using SMSystem.Services.Interfaces;
using SMSystem.Services.Mappers;
using SMSystem.Services.Service.FileServices;


namespace SMSystem.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class StudentCurrentMedicationController : ControllerBase
    {
        private readonly ApplicationDbContext _context;
        private readonly StudentCurrentMedicationInterface _CurrentMedicationInterface;
        private readonly IFileService _fileService;


        public StudentCurrentMedicationController(ApplicationDbContext context, StudentCurrentMedicationInterface CurrentMedicationInterface, IFileService fileService)
        {
            _context = context;
            _CurrentMedicationInterface = CurrentMedicationInterface;
            _fileService = fileService;

        }
        [HttpPost("create-current-medication/{studentId}")]
        public async Task<IActionResult> Createcurrentmedication([FromRoute] int studentId, [FromForm] createmedicationDTO medication)
        {
            string? savedFilePath = null;

            if (medication.MedicationNotes != null && medication.MedicationNotes.Length > 0)
            {
                if (medication.MedicationNotes.Length > 2 * 1024 * 1024)
                    return BadRequest(new { message = "Medication note file size should not exceed 2 MB" });

                string[] allowedFileExtensions = [".pdf", ".docx", ".txt",".jpeg",".png",".jpg"];
                string folderName = $"medicationnotes/{studentId}";
                string savedFileName = await _fileService.SaveFileAsync(medication.MedicationNotes, allowedFileExtensions, folderName);

                if (savedFileName == null)
                    return BadRequest(new { message = $"Only {string.Join(", ", allowedFileExtensions)} are allowed for medication notes" });

                savedFilePath = $"/Uploads/{folderName}/{savedFileName}";
            }

            if (medication.MedicationStartDate != DateOnly.FromDateTime(DateTime.Today))
            {
                return BadRequest(new { message = "Medication start date must be today's date." });
            }

            // MedicationEndDate must not be before MedicationStartDate
            if (medication.MedicationEndDate < medication.MedicationStartDate)
            {
                return BadRequest(new { message = "Medication end date cannot be before start date." });
            }
            var medicationEntity = medication.ToCreateMedicationsDTO();
            medicationEntity.StudentId = studentId;
            medicationEntity.MedicationNotesName = savedFilePath;

            var stu_medication = await _CurrentMedicationInterface.CreatemedicationAsync(studentId, medicationEntity);

            if (stu_medication is null)
                return NotFound(new { message = "No data found" });

            return Ok(stu_medication.ToGetmedicationDTO());
        }

        [HttpGet("get-medications-by-school/{schoolId}")]
        public async Task<ActionResult> GetMedicationsBySchool(int schoolId)
        {
            try
            {
                var medications = await _CurrentMedicationInterface.GetAllMedicationsAsync(schoolId);

                if (medications is null || !medications.Any())
                    return NotFound(new { message = "No medications found for the Student." });

                // Group medications by student
                var groupedMedications = medications
                    .GroupBy(m => m.StudentId)
                    .Select(g => new
                    {
                        studentId = g.Key,
                        studentname = g.First().students != null
                            ? $"{g.First().students.FirstName} " +
                              $"{(string.IsNullOrWhiteSpace(g.First().students.MiddelName) ? "" : g.First().students.MiddelName + " ")}" +
                              $"{g.First().students.LastName}"
                            : "Unknown",
                        medications = g.Select(m => new
                        {
                            m.CurrentMedicationId,
                            m.MedicationName,
                            m.MedicationDosage,
                            m.MedicationFrequency,
                            m.MedicationStartDate,
                            m.MedicationEndDate,
                            m.Description,
                            m.MedicationNotesName
                        }).ToList()
                    }).ToList();

                return Ok(groupedMedications);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }



        [HttpGet("get-medications-by-student/{studentId}")]
        public async Task<ActionResult> GetMedicationsByStudent(int studentId)
        {
            try
            {
                var medications = await _CurrentMedicationInterface.GetMedicationsByStudentIdAsync(studentId);

                if (medications is null || !medications.Any())
                    return NotFound(new { message = "No medications found for this student." });

                var firstMedication = medications.FirstOrDefault();
                string studentFullName = firstMedication?.students != null
                    ? $"{firstMedication.students.FirstName} " +
                      $"{(string.IsNullOrWhiteSpace(firstMedication.students.MiddelName) ? "" : firstMedication.students.MiddelName + " ")}" +
                      $"{firstMedication.students.LastName}"
                    : "Unknown";
                // Prepare the medications list
                var medicationList = medications.Select(m => new
                {
                    m.CurrentMedicationId,
                    m.MedicationName,
                    m.MedicationDosage,
                    m.MedicationFrequency,
                    m.MedicationStartDate,
                    m.MedicationEndDate, 
                    m.Description,
                    m.MedicationNotesName,
                }).ToList();

                // Create a response object with studentname and list of medications
                var response = new
                {
                    studentname = studentFullName,
                    medications = medicationList
                };

                return Ok(response);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }
        [HttpGet("get-medication-by-id/{id:int}")]
        public async Task<IActionResult> Getmedication(int id)
        {
            var medication = await _CurrentMedicationInterface.GetmedicationByIdAsync(id);
            if (medication == null)
            {
                return NotFound(new { message = "No data found" });
            }
            var medDTO = medication.ToGetmedicationDTO();

            return Ok(medDTO);
        }
        [HttpDelete("delete-medication/{id:int}")]
        public async Task<IActionResult> Deletemedication(int id)
        {
            var medication = await _CurrentMedicationInterface.DeletemedicationAsync(id);
            if (medication is null) return NotFound(new { message = "No Data Found" });
            return Ok(new { message = "Medication Report deleted successfully." });
        }

        [HttpPut("edit-student-current-medication/{medicationId:int}")]
        public async Task<IActionResult> EditMedicationAsync([FromRoute] int medicationId, [FromForm] UpdatemedicationDTO medicationupdate)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            string? savedFilePath = null;

            // Handle file upload
            if (medicationupdate.MedicationNotes != null && medicationupdate.MedicationNotes.Length > 0)
            {
                if (medicationupdate.MedicationNotes.Length > 2 * 1024 * 1024)
                {
                    return BadRequest(new { message = "Medication note file size should not exceed 2 MB" });
                }

                string[] allowedFileExtensions = [".pdf", ".docx", ".txt",".jpeg",".jpg",".png"];
                string folderName = $"medicationnotes/{medicationId}";
                string savedFileName = await _fileService.SaveFileAsync(medicationupdate.MedicationNotes, allowedFileExtensions, folderName);

                if (savedFileName == null)
                {
                    return BadRequest(new { message = $"Only {string.Join(", ", allowedFileExtensions)} are allowed for medication notes" });
                }

                savedFilePath = $"/Uploads/{folderName}/{savedFileName}";
            }

            //if (medicationupdate.MedicationStartDate != DateOnly.FromDateTime(DateTime.Today))
            //{
            //    return BadRequest(new { message = "Medication start date must be today's date." });
            //}

            if (medicationupdate.MedicationEndDate < medicationupdate.MedicationStartDate)
            {
                return BadRequest(new { message = "Medication end date cannot be before start date." });
            }

            var medicationEntity = medicationupdate.ToUpdateMedicationsDTO();
            medicationEntity.CurrentMedicationId = medicationId;
            medicationEntity.MedicationNotesName = savedFilePath;

            var med = await _CurrentMedicationInterface.UpdatemedicationAsync(medicationId, medicationEntity);

            if (med is null)
                return NotFound(new { message = "No data found" });

            return Ok(med.ToGetmedicationDTO());
        }


    }
}
