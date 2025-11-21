using Microsoft.AspNetCore.Mvc;
using SMSystem.Entity.DatabaseContext;
using SMSystem.Entity.ModelDTO.FeeTypeDTO;
using SMSystem.Entity.Models;
using SMSystem.Services.Interfaces;
using SMSystem.Services.Mappers;

namespace SMSystem.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class FeeTypeController : ControllerBase
    {
        private readonly FeeTypeInterface _feeTypeRepository;
        private readonly ApplicationDbContext _context;
        private readonly ClassInterface _classInterface;
        private readonly DivisionInterface _divisionInterface;
        private readonly PaymentTypeInterface _paymentTypeRepository;

        public FeeTypeController(FeeTypeInterface feeTypeRepository, ApplicationDbContext context, ClassInterface classInterface, DivisionInterface divisionInterface, PaymentTypeInterface paymentTypeRepository)
        {
            _feeTypeRepository = feeTypeRepository;
            _context = context;
            _classInterface = classInterface;
            _divisionInterface = divisionInterface;
            _paymentTypeRepository = paymentTypeRepository;
        }

        // GET: api/FeeType
        [HttpGet("get-FeeType-all/{schoolId}")]
        public async Task<IActionResult> GetAllFeeType([FromRoute] int schoolId)
        {
            var feeType = await _feeTypeRepository.GetAllAsync(schoolId);
            /*  var feeTypeDTOs = feeType.ConvertAll(at => at.ToGetFeeTypeDTO());*/
            var feeTypeDTO = feeType.Select(f => f.ToGetFeeTypeDTO());

            return Ok(feeTypeDTO);
        }

        // GET: api/FeeType/5
        [HttpGet("get-FeeType-by-id/{id}")]
        public async Task<IActionResult> GetFeeType(int id)
        {
            var feeType = await _feeTypeRepository.GetFeeTypeByIdAsync(id);
            if (feeType == null)
            {
                return NotFound(new { message = "No data found" });
            }

            var feeTypeDTO = feeType.ToGetFeeTypeDTO();
            return Ok(feeTypeDTO);
        }

        // POST: api/FeeType
        [HttpPost("add-FeeType")]
        public async Task<IActionResult> CreateFeeType([FromBody] CreateFeeTypeDTO feeTypeDto)
        {

            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState); // Return validation errors if model is invalid
            }

            var feeType = feeTypeDto.ToCreateFeeTypeDTO();

            DateOnly currentDate = DateOnly.FromDateTime(DateTime.Now);
            DateOnly twoYearsAhead = currentDate.AddYears(2);

            

            // Create the FeeType
            var createdFeeType = await _feeTypeRepository.CreateFeeTypeAsync(feeType);

            if (createdFeeType == null) return BadRequest(new { message = "Please check the school, class and division values are correct" });
            // Check if the class exists

            // Convert the created entity to a DTO
            var createdFeeTypeDTO = createdFeeType.ToGetFeeTypeDTO();

            return CreatedAtAction(nameof(GetFeeType), new { id = createdFeeTypeDTO.FeeTypeId }, createdFeeTypeDTO);
        }

        // Publish FeeType for student's
        //[HttpPut("publish-fee-type/{feetypeId:int}")]
        //public async Task<IActionResult> PublishFeeType([FromRoute] int feetypeId, bool isPublish)
        //{
        //    var feeType = await _feeTypeRepository.PublishFeeType(feetypeId, isPublish);

        //    if (feeType == null) return BadRequest(new { message = "no data found" });

        //    if (feeType == false) return BadRequest(new { message = "Fee status changed to Draft" });

        //    return Ok(new { message = "Fee Published" });
        //}


        [HttpPut("update-FeeType/{feeTypeId}")]
        public async Task<IActionResult> UpdateFeeType(int feeTypeId, [FromBody] UpdateFeeTypeDto feeTypeDto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState); // Return validation errors if model is invalid
            }

            // Retrieve the existing FeeType entity from the database
            var existingFeeType = await _feeTypeRepository.GetFeeTypeByIdAsync(feeTypeId);
            if (existingFeeType == null)
            {
                return NotFound(new { message = "FeeType not found." });
            }

            // Map DTO to Entity
            existingFeeType.FeeName = feeTypeDto.FeeName;
            existingFeeType.FeeTerm = feeTypeDto.FeeTerm;
            existingFeeType.AcademicYearId = feeTypeDto.AcademicYearId;

            // Perform update
            var updatedFeeType = await _feeTypeRepository.UpdateFeeTypeAsync(feeTypeId, existingFeeType);
            if (updatedFeeType == null)
            {
                return StatusCode(500, new { message = "Error updating FeeType." });
            }

            // Convert the updated entity to a DTO
            var updatedFeeTypeDTO = updatedFeeType.ToGetFeeTypeDTO();

            return Ok(updatedFeeTypeDTO);
        }




        // DELETE: api/FeeType/5
        [HttpDelete("delete-FeeType/{id}")]
        public async Task<IActionResult> DeleteFeeType(int id)
        {
            var deletedFeeType = await _feeTypeRepository.DeleteFeeTypeAsync(id);
            if (deletedFeeType == null)
            {
                return NotFound(new { message = "No data found" });
            }
            return Ok(new { message = "Data deleted" });
        }


        [HttpGet("get-feeType-by-id-and-AcademicYear/{feeTypeId:int}/{academicYearId:int}")]
        public async Task<IActionResult> GetFeeTypeByIdAndAcademicYear(int feeTypeId, int academicYearId)
        {
            {
                try
                {
                    var feeType = await _feeTypeRepository.GetFeeTypeByIdAndAcademicYearAsync(feeTypeId, academicYearId);
                    if (feeType == null)
                    {
                        return NotFound(new { message = "No data found" });
                    }

                    var feeTypeDTO = feeType.ToGetFeeTypeDTO();
                    return Ok(feeTypeDTO);
                }
                catch (Exception ex)
                {
                    return StatusCode(500, new { message = ex.Message });
                }
            }
        }

        //[HttpGet("get-fee-by-student/{studentId:int}")]
        //public async Task<IActionResult> GetFeeDetailsByStudentId(int studentId)
        //{
        //    var fees = await _feeTypeRepository.GetFeeDetailsByStudentIdAsync(studentId);

        //    if (fees == null || !fees.Any())
        //        return NotFound(new { message = "No fee details found for the student." });

        //    var result = fees.Select(f => f.ToGetFeeTypeDTO());
        //    return Ok(result);
        //}
    }
}