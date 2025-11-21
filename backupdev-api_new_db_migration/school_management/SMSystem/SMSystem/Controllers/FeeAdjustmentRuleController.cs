using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SMSystem.Entity.ModelDTO.FeeAdjustmentRuleDTO;
using SMSystem.Services.Interfaces;
using SMSystem.Services.Mappers;

namespace SMSystem.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class FeeAdjustmentRuleController : ControllerBase
    {
        private readonly IFeeAdjustmentRuleRepository _repository;
        private readonly AcademicYearInterface _academicYearInterface;


        public FeeAdjustmentRuleController(IFeeAdjustmentRuleRepository repository,
            AcademicYearInterface academicYearInterface)
        {
            _repository = repository;
            _academicYearInterface = academicYearInterface;
        }


        // GET All
        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<IActionResult> GetAll([FromQuery] FeeAdjustmentRuleFilterDto filter)
        {
            if (filter.SchoolId <= 0 || filter.AcademicYearId <= 0)
                return BadRequest(new { message = "SchoolId and AcademicYearId are required fields." });

            var list = await _repository.GetAllAsync(filter);
            return Ok(new
            {
                statusCode = StatusCodes.Status200OK,
                data = list.Select(FeeAdjustmentRuleMapper.ToGetDto)
            });
        }


        // CREATE
        [HttpPost]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> Create([FromBody] CreateFeeAdjustmentRuleDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(new { statusCode = 400, message = "Validation failed", errors = ModelState });

            var entity = FeeAdjustmentRuleMapper.ToEntity(dto);
            var academicYear = await _academicYearInterface.GetAcademicYearByIdAsync(dto.AcademicYearId);
            if (academicYear == null)
            {
                return StatusCode(StatusCodes.Status404NotFound, new
                {
                    statusCode = StatusCodes.Status404NotFound,
                    message = $"Academic Year with ID {dto.AcademicYearId} not found."
                });
            }
            if (dto.StartDate < academicYear.StartDate || dto.EndDate > academicYear.EndDate)
            {
                return BadRequest(new
                {
                    statusCode = StatusCodes.Status400BadRequest,
                    message = $"The term dates must fall within the academic year ({academicYear.StartDate:dd-MM-yyyy} to {academicYear.EndDate:dd-MM-yyyy})."
                });
            }

            // 5️⃣ Validate that fine dates fall within the academic year range
            if (dto.StartDate < academicYear.StartDate || dto.EndDate > academicYear.EndDate)
            {
                return BadRequest(new
                {
                    statusCode = StatusCodes.Status400BadRequest,
                    message = $"The fine dates must fall within the academic year ({academicYear.StartDate:dd-MM-yyyy} to {academicYear.EndDate:dd-MM-yyyy})."
                });
            }
            var created = await _repository.AddAsync(entity);

            return Ok(new
            {
                statusCode = 200,
                message = "Fee Adjustment Rule created successfully",
                data = FeeAdjustmentRuleMapper.ToDto(created)
            });
        }

        // UPDATE
        [HttpPut("{id}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Update(int id, [FromBody] UpdateFeeAdjustmentRuleDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(new { statusCode = 400, message = "Validation failed", errors = ModelState });

            var entity = await _repository.GetByIdAsync(id);
            if (entity == null)
                return NotFound(new { statusCode = 404, message = "Fee Adjustment Rule not found" });
            var academicYear = await _academicYearInterface.GetAcademicYearByIdAsync(dto.AcademicYearId);
            if (academicYear == null)
            {
                return StatusCode(StatusCodes.Status404NotFound, new
                {
                    statusCode = StatusCodes.Status404NotFound,
                    message = $"Academic Year with ID {dto.AcademicYearId} not found."
                });
            }
            if (dto.StartDate < academicYear.StartDate || dto.EndDate > academicYear.EndDate)
            {
                return BadRequest(new
                {
                    statusCode = StatusCodes.Status400BadRequest,
                    message = $"The term dates must fall within the academic year ({academicYear.StartDate:dd-MM-yyyy} to {academicYear.EndDate:dd-MM-yyyy})."
                });
            }
            FeeAdjustmentRuleMapper.UpdateEntity(entity, dto);
            var updated = await _repository.UpdateAsync(entity);

            return Ok(new
            {
                statusCode = 200,
                message = "Fee Adjustment Rule updated successfully",
                data = FeeAdjustmentRuleMapper.ToDto(updated)
            });
        }

        // DELETE (Soft Delete)
        [HttpDelete("{id}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Delete(int id)
        {
            var deleted = await _repository.DeleteAsync(id);
            if (!deleted)
                return NotFound(new { statusCode = 404, message = "Fee Adjustment Rule not found" });

            return Ok(new { statusCode = 200, message = "Fee Adjustment Rule deleted successfully" });
        }

        // POST: api/StudentFeeAdjustmentRule/copy-to-academic-year
        [HttpPost("copy-to-academic-year")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> CopyToAcademicYear([FromBody] CopyStudentFeeAdjustmentRuleDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(new { statusCode = 400, message = "Validation failed", errors = ModelState });

            if (dto.SourceAcademicYearId == dto.TargetAcademicYearId)
                return BadRequest(new { statusCode = 400, message = "Source and Target Academic Year cannot be the same" });

            var rules = await _repository.GetByAcademicYearAndIdsAsync(dto.SourceAcademicYearId, dto.RuleIds);
            if (rules == null || !rules.Any())
                return NotFound(new { statusCode = 404, message = "No rules found to copy" });

            var copies = rules.Select(r => FeeAdjustmentRuleMapper.ToCopy(r, dto.TargetAcademicYearId)).ToList();
            await _repository.AddRangeAsync(copies);

            return Ok(new
            {
                statusCode = 200,
                message = "Student Fee Adjustment Rules copied successfully",
                data = copies.Select(FeeAdjustmentRuleMapper.ToDto)
            });
        }
    }
}

