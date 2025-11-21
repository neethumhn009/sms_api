using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SMSystem.Entity.DatabaseContext;
using SMSystem.Entity.ModelDTO.AcademicYearDTO;
using SMSystem.Services.Interfaces;
using SMSystem.Services.Mappers;

namespace SMSystem.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AcademicYearController : ControllerBase
    {
        private readonly ApplicationDbContext _context;
        private readonly AcademicYearInterface _AcademicYearInterface;
        public AcademicYearController(ApplicationDbContext context, AcademicYearInterface AcademicYearInterface)
        {
            _context = context;
            _AcademicYearInterface = AcademicYearInterface;

        }

        [HttpGet("get-all-AcademicYear/{schoolId:int}")]
        public async Task<IActionResult> GetAcademicYeares([FromRoute] int schoolId)
        {
            var AcademicYeares = await _AcademicYearInterface.GetAllAsync(schoolId);
            var AcademicYearDTO = AcademicYeares.Select(c => c.ToGetAcademicYearDTO());

            return Ok(AcademicYearDTO);
        }

        [HttpGet("get-AcademicYear-by-id/{id:int}")]
        public async Task<IActionResult> GetAcademicYear(int id)
        {

            var @AcademicYear = await _AcademicYearInterface.GetAcademicYearByIdAsync(id);
            if (@AcademicYear == null)
            {
                return NotFound(new { message = "No data found" });
            }
            var AcademicYearDTO = @AcademicYear.ToGetAcademicYearDTO();

            return Ok(AcademicYearDTO);
        }

        [HttpPost("create-AcademicYear")]
        public async Task<IActionResult> CreateAcademicYear([FromBody] CreateAcademicYearDTO academicYearDto)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            var startDateYear = academicYearDto.StartDate.Year;
            var endDateYear = academicYearDto.EndDate.Year;
            var currentYear = DateTime.Now.Year;

            // Custom validation for year ranges
            if (startDateYear < currentYear || startDateYear > currentYear + 10)
            {
                return BadRequest(new { message = $"StartDate must be between {currentYear} and {currentYear + 10}." });
            }

            if (endDateYear < currentYear || endDateYear > currentYear + 10)
            {
                return BadRequest(new { message = $"EndDate must be between {currentYear} and {currentYear + 10}." });
            }

            if (endDateYear != startDateYear + 1)
            {
                return BadRequest(new { message = "EndDate must be the immediate next year of StartDate." });
            }

            if (startDateYear == endDateYear)
            {
                return BadRequest(new { message = "StartDate and EndDate cannot be the same year." });
            }

            //// Check for duplicate names within the same SchoolId
            //var existingNameRecord = await _context.AcademicYear
            //    .Where(x => x.SchoolId == academicYearDto.SchoolId && x.Name == academicYearDto.Name)
            //    .FirstOrDefaultAsync();

            //if (existingNameRecord != null)
            //{
            //    return BadRequest(new { message = "An Academic Year with the same name already exists for this school." });
            //}

            // Check for duplicates within the same SchoolId by year range
            var existingRecord = await _context.AcademicYear
                .Where(x => x.SchoolId == academicYearDto.SchoolId &&
                            (x.StartDate.Year == startDateYear || x.EndDate.Year == endDateYear))
                .FirstOrDefaultAsync();

            if (existingRecord != null)
            {
                return BadRequest(new { message = "An Academic Year with the same StartDate or EndDate already exists for this school." });
            }

            // Business rule: If setting as current, it should also be active
            if (academicYearDto.SetAsCurrent && !academicYearDto.IsActive)
            {
                academicYearDto.IsActive = true; // Auto-set as active if setting as current
            }

            try
            {
                var academicYearModel = academicYearDto.ToCreateAcademicYearDTO();
                
                // If setting as current, deactivate all other current academic years for this school
                if (academicYearModel.IsCurrentlyActive)
                {
                    var currentAcademicYears = await _context.AcademicYear
                        .Where(ay => ay.SchoolId == academicYearModel.SchoolId && ay.IsCurrentlyActive)
                        .ToListAsync();

                    foreach (var activeYear in currentAcademicYears)
                    {
                        activeYear.IsCurrentlyActive = false;
                    }
                }

                var createdAcademicYear = await _AcademicYearInterface.CreateAcademicYearAsync(academicYearModel);

                var responseMessage = "Academic Year created successfully.";
                if (createdAcademicYear.IsCurrentlyActive)
                {
                    responseMessage += " It has been set as the current academic year.";
                }
                else if (createdAcademicYear.IsActive)
                {
                    responseMessage += " It has been set as active.";
                }

                return Ok(new 
                { 
                    message = responseMessage,
                    data = createdAcademicYear.ToGetAcademicYearDTO() 
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "An error occurred while creating the Academic Year.", details = ex.Message });
            }
        }
        [HttpPut("activate-academicyear/{academicYearId:int}/{schoolId:int}")]
        public async Task<IActionResult> SetActiveAcademicYearAsync(int academicYearId, int schoolId, [FromQuery] bool forceActivate = false)
        {
            try
            {
                var (selected, currentlyActive) = await _AcademicYearInterface.GetAcademicYearsForActivationAsync(academicYearId, schoolId);

                // If another academic year is active and forceActivate is false
                if (currentlyActive != null && currentlyActive.AcademicYearId != academicYearId && !forceActivate)
                {
                    var startYear = selected.StartDate.Year;
                    var endYear = selected.EndDate.Year;
                    return BadRequest(new
                    {
                        message = $"Only one academic year can be active at a time.\nActivating {startYear}-{endYear} will be deactivating the currently active year.",
                        canOverride = true
                    });
                }

                // Proceed with actual activation
                var activated = await _AcademicYearInterface.ActivateAcademicYearAsync(academicYearId, schoolId);

                var response = new
                {
                    Id = activated.AcademicYearId,
                    StartDate = activated.StartDate,
                    EndDate = activated.EndDate,
                    Status = activated.IsCurrentlyActive,
                    SchoolId = activated.SchoolId
                };

                return Ok(new
                {
                    message = "Academic year activated",
                    data = response
                });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpPut("deactivate-academicyear/{academicYearId:int}/{schoolId:int}")]
        public async Task<IActionResult> DeactivateAcademicYearAsync(int academicYearId, int schoolId)
        {
            try
            {
                var deactivatedAcademicYear = await _AcademicYearInterface.DeactivateAcademicYearAsync(academicYearId, schoolId);

                var response = new
                {
                    Id = deactivatedAcademicYear.AcademicYearId,
                    StartDate = deactivatedAcademicYear.StartDate,
                    EndDate = deactivatedAcademicYear.EndDate,
                    Status = deactivatedAcademicYear.IsCurrentlyActive,
                    SchoolId = deactivatedAcademicYear.SchoolId
                };

                return Ok(new
                {
                    message = "Academic year deactivated successfully.",
                    data = response
                });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }



        [HttpPut("update-AcademicYear/{AcademicYearId:int}")]
        public async Task<IActionResult> UpdateAcademicYear([FromRoute] int AcademicYearId, [FromBody] UpdateAcademicYearDTO academicYearDto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var startDateYear = academicYearDto.StartDate.Year;
            var endDateYear = academicYearDto.EndDate.Year;
            var currentYear = DateTime.Now.Year;

            // Custom validation for year ranges
            if (startDateYear < currentYear || startDateYear > currentYear + 10)
            {
                return BadRequest(new { message = $"StartDate must be between {currentYear} and {currentYear + 10}." });
            }

            if (endDateYear < currentYear || endDateYear > currentYear + 10)
            {
                return BadRequest(new { message = $"EndDate must be between {currentYear} and {currentYear + 10}." });
            }

            if (endDateYear != startDateYear + 1)
            {
                return BadRequest(new { message = "EndDate must be the immediate next year of StartDate." });
            }

            if (startDateYear == endDateYear)
            {
                return BadRequest(new { message = "StartDate and EndDate cannot be the same year." });
            }

            //// Check for duplicate names within the same SchoolId (excluding the current record)
            //var existingNameRecord = await _context.AcademicYear
            //    .Where(x => x.AcademicYearId != AcademicYearId && 
            //                x.SchoolId == academicYearDto.SchoolId && 
            //                x.Name == academicYearDto.Name)
            //    .FirstOrDefaultAsync();

            //if (existingNameRecord != null)
            //{
            //    return BadRequest(new { message = "An Academic Year with the same name already exists for this school." });
            //}

            // Check for duplicates within the same SchoolId by year range (excluding the current record)
            var existingRecord = await _context.AcademicYear
                .Where(x => x.AcademicYearId != AcademicYearId &&
                            x.SchoolId == academicYearDto.SchoolId &&
                            (x.StartDate.Year == startDateYear || x.EndDate.Year == endDateYear))
                .FirstOrDefaultAsync();

            if (existingRecord != null)
            {
                return BadRequest(new { message = "An Academic Year with the same StartDate or EndDate already exists for this school." });
            }

            // Business rule: If setting as current, it should also be active
            if (academicYearDto.SetAsCurrent && !academicYearDto.IsActive)
            {
                academicYearDto.IsActive = true; // Auto-set as active if setting as current
            }

            try
            {
                // Get the existing academic year first
                var existingAcademicYear = await _AcademicYearInterface.GetAcademicYearByIdAsync(AcademicYearId);
                if (existingAcademicYear == null)
                {
                    return NotFound(new { message = "Academic Year not found" });
                }

                var academicYearModel = academicYearDto.ToUpdateAcademicYearDTO();

                // Handle setting as current - deactivate all other current academic years for this school
                if (academicYearModel.IsCurrentlyActive && !existingAcademicYear.IsCurrentlyActive)
                {
                    var currentAcademicYears = await _context.AcademicYear
                        .Where(ay => ay.SchoolId == academicYearModel.SchoolId && 
                                    ay.IsCurrentlyActive && 
                                    ay.AcademicYearId != AcademicYearId)
                        .ToListAsync();

                    foreach (var activeYear in currentAcademicYears)
                    {
                        activeYear.IsCurrentlyActive = false;
                    }
                }

                var updatedAcademicYear = await _AcademicYearInterface.UpdateAcademicYearAsync(AcademicYearId, academicYearModel);

                if (updatedAcademicYear is null)
                {
                    return NotFound(new { message = "No data found" });
                }

                var responseMessage = "Academic Year updated successfully.";
                if (updatedAcademicYear.IsCurrentlyActive)
                {
                    responseMessage += " It has been set as the current academic year.";
                }
                else if (updatedAcademicYear.IsActive)
                {
                    responseMessage += " It is set as active.";
                }

                return Ok(new
                {
                    message = responseMessage,
                    data = updatedAcademicYear.ToGetAcademicYearDTO()
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "An error occurred while updating the Academic Year.", details = ex.Message });
            }
        }

        [HttpDelete("delete-AcademicYear/{id:int}")]
        public async Task<IActionResult> DeleteAcademicYear(int id)
        {
            var cls = await _AcademicYearInterface.DeleteAcademicYearAsync(id);
            if (cls is null) return NotFound(new { message = "No Data Found" });
            return Ok(new { message = "AcademicYear Deleted" });
        }

        [HttpGet("get-academic-year-with-feeDetails/{academicYearId:int}")]
        public async Task<IActionResult> GetAcademicYearWithFeeDetails([FromRoute] int academicYearId)
        {
            var academicYear = await _AcademicYearInterface.GetAcademicYearWithFeeDetailsAsync(academicYearId);
            if (academicYear == null)
            {
                return NotFound(new { message = "No data found" });
            }

            var result = new
            {
                academicYear.AcademicYearId,
                academicYear.StartDate,
                academicYear.EndDate,
                academicYear.Description,
                FeeTypes = academicYear.FeeType.Select(f => new
                {
                    f.FeeTypeId,
                    FeeStatus = f.FeeTerm.ToString()
                }),
                PaymentTypes = academicYear.PaymentType.Select(f => new
                {
                    f.PaymentTypeId,
                    f.Name,
                    f.Type,
                }),
                Incomes = academicYear.Income.Select(f => new
                {
                    f.IncomeId,
                    f.Status,
                    f.Comment,
                    f.Date,
                }),
                Expenses = academicYear.Expenses.Select(f => new
                {
                    f.ExpensesId,
                    f.SupplierName,
                    f.Amount,
                    f.Status,
                    f.Date,
                    f.Description,
                })
            };

            return Ok(result);
        }

        [HttpPost("get-StudentList-by-AcademicYear")]
        public async Task<IActionResult> GetPromotionHistory([FromBody] PromotionFilterDTO filter)
        {
            if (filter.AcademicYear == 0 || filter.ClassId == 0)
                return BadRequest("AcademicYear and ClassId are required.");

            var students = await _AcademicYearInterface.GetStudentsByPreviousClassAsync(filter);

            if (students == null || !students.Any())
                return Ok(new
                {
                    message = "No students found."
                });

            return Ok(students);

        }
            [HttpGet("get-Student-details-by-AcademicYear/{academicYearId:int}/{studentId:int}")]
            public async Task<IActionResult> GetStudentDetailsByAcademicYearAsync([FromRoute] int academicYearId, [FromRoute] int studentId)
            {
                try
                {
                    var studentDetails = await _AcademicYearInterface.GetStudentDetailsByAcademicYearAsync(academicYearId, studentId);

                    return Ok(studentDetails);
                }
                catch (KeyNotFoundException ex)
                {
                    return NotFound(new { Message = ex.Message });
                }
            }
        [HttpGet("student-details")]
        public async Task<IActionResult> GetStudentDetails(int studentId, int academicYearId)
        {
            var result = await _AcademicYearInterface.GetStudentDetailsAsync(studentId, academicYearId);
            if (result == null)
                return NotFound("Student not found for the given academic year.");

            return Ok(result);
        }
        [HttpGet("payment-details-of-student-academicyear")]
        public async Task<IActionResult> GetStudentFeeDetails([FromQuery] int studentId, [FromQuery] int academicYearId)
        {
            var result = await _AcademicYearInterface.GetStudentFeePaymentsAsync(studentId, academicYearId);
            if (result == null || !result.Any())
                return NotFound("No Fee payment records found for the given student and academic year!.");

            return Ok(result);
        }
    }
    }

