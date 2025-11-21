using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SMSystem.Entity.ModelDTO.StudentFeeFineDTO;
using SMSystem.Entity.Models;
using SMSystem.Services.Interfaces;
using SMSystem.Services.Mappers;

namespace SMSystem.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class StudentFeeFineController : ControllerBase
    {
        private readonly IStudentFeeFineRepository _repository;
        private readonly AcademicYearInterface _academicYearInterface;

        public StudentFeeFineController(IStudentFeeFineRepository repository,
            AcademicYearInterface academicYearInterface)
        {
            _repository = repository;
            _academicYearInterface = academicYearInterface;
        }

        [HttpPost]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> Create([FromBody] CreateStudentFeeFineDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var entity = StudentFeeFineMapper.ToEntity(dto);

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

            return StatusCode(StatusCodes.Status201Created, new
            {
                statusCode = StatusCodes.Status201Created,
                message = "Student fee fine created successfully.",
                data = StudentFeeFineMapper.ToResponseDto(created)
            });
        }

        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<IActionResult> GetAll([FromQuery] StudentFeeFineFilterDto filter)
        {
            if (filter.SchoolId <= 0 || filter.AcademicYearId <= 0)
                return BadRequest(new { message = "SchoolId and AcademicYearId are required fields." });

            var entities = await _repository.GetAllAsync(filter);
            var result = entities.Select(StudentFeeFineMapper.ToGetResponseDto);

            return Ok(new
            {
                statusCode = StatusCodes.Status200OK,
                data = result
            });
        }




        [HttpPut("{id}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Update(int id, [FromBody] UpdateStudentFeeFineDto dto)
        {
            var entity = await _repository.GetByIdAsync(id);
            if (entity == null)
                return NotFound(new { message = "Student fee fine not found." });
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

            StudentFeeFineMapper.UpdateEntity(entity, dto);
            await _repository.UpdateAsync(entity);

            return Ok(new
            {
                statusCode = StatusCodes.Status200OK,
                message = "Student fee fine updated successfully.",
                data = StudentFeeFineMapper.ToResponseDto(entity)
            });
        }

        [HttpDelete("{id}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Delete(int id)
        {
            var deleted = await _repository.DeleteAsync(id);
            if (!deleted)
                return NotFound(new { message = "Student fee fine not found." });

            return Ok(new
            {
                statusCode = StatusCodes.Status200OK,
                message = "Student fee fine deleted successfully."
            });
        }
        [HttpPost("copy-to-academic-year")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> CopyToAcademicYear([FromBody] CopyStudentFeeFineDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(new { statusCode = 400, message = "Validation failed", errors = ModelState });

            if (dto.SourceAcademicYearId == dto.TargetAcademicYearId)
                return BadRequest(new { statusCode = 400, message = "Source and Target Academic Year cannot be the same" });

            var fines = await _repository.GetByAcademicYearAndIdsAsync(dto.SourceAcademicYearId, dto.FineIds);
            if (fines == null || !fines.Any())
                return NotFound(new { statusCode = 404, message = "No fines found to copy" });

            var copies = fines.Select(f => StudentFeeFineMapper.ToCopy(f, dto.TargetAcademicYearId)).ToList();
            await _repository.AddRangeAsync(copies);

            return Ok(new
            {
                statusCode = 200,
                message = "Student Fee Fines copied successfully",
                data = copies.Select(StudentFeeFineMapper.ToResponseDto)
            });
        }
    }
}
