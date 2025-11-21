using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SMSystem.Entity.ModelDTO.FeeCategoryDTO;
using SMSystem.Services.Interfaces;
using SMSystem.Services.Mappers;
using System.ComponentModel.DataAnnotations;

namespace SMSystem.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class FeeCategoryController : ControllerBase
    {
        private readonly IFeeCategoryRepository _repository;
        private readonly ISchool _schoolInterface;
        private readonly ILogger<FeeCategoryController> _logger;
        public FeeCategoryController(IFeeCategoryRepository repository,          
            ISchool schoolInterface,
            ILogger<FeeCategoryController> logger)
        {
            _repository = repository;
            _schoolInterface = schoolInterface;
            _logger = logger;
        }

        [HttpPost]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> Create(CreateFeeCategoryRequest request)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState); 
            }
            
                var school = await _schoolInterface.GetSchoolDetails(request.SchoolId);
                if (school == null)
                {

                _logger.LogWarning("SchoolId {SchoolId} not found", request.SchoolId);
                return StatusCode(StatusCodes.Status404NotFound, new
                    {
                        statusCode = StatusCodes.Status404NotFound,
                        message = $" School with ID {request.SchoolId} not found."

                    });
                }
                
                if (await _repository.ExistsByNameWithYearAsync(request.CategoryName,request.SchoolId))
                {

                _logger.LogWarning("Duplicate category detected: {CategoryName} for SchoolId {SchoolId}", request.CategoryName, request.SchoolId);
                return Ok(new
                    {
                        statusCode = StatusCodes.Status400BadRequest,
                        message = $"Category '{request.CategoryName}' already exists."
                    });
                }

                var entity = FeeCategoryMapper.ToEntity(request);
                var created = await _repository.AddAsync(entity);

            _logger.LogInformation("FeeCategory created successfully with Id {Id}", created.Id);

            return Ok(new
                {
                    statusCode = StatusCodes.Status200OK,
                    message = "Fee category created successfully.",
                    data = FeeCategoryMapper.ToCreateResponse(created)
                });
            }

        [HttpGet]
        public async Task<IActionResult> GetAll(
            [FromQuery, Required] int schoolId, 
            [FromQuery] FeeCategoryFilter filter = null)
        {
            var entities = await _repository.GetAllAsync(schoolId, filter);

            _logger.LogInformation("Fetched {Count} Fee Categories for SchoolId {SchoolId}", entities.Count, schoolId);

            return Ok(FeeCategoryMapper.ToDtoList(entities));
        }

        [HttpPut]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Update(UpdateFeeCategoryRequest request)
        {
            if (request.Id <= 0)
            {
                _logger.LogWarning("Invalid FeeCategory Id {Id}", request.Id);

                return StatusCode(StatusCodes.Status404NotFound, new
                {
                    statusCode = StatusCodes.Status404NotFound,
                    message = $"Category with Id {request.Id} not found."
                });
            }

            var existingCategory = await _repository.GetByIdAsync(request.Id);
            if (existingCategory == null)
            {
                _logger.LogWarning("FeeCategory not found for Id {Id}", request.Id);

                return StatusCode(StatusCodes.Status404NotFound, new
                {
                    statusCode = StatusCodes.Status404NotFound,
                    message = $"Category with Id {request.Id} not found."
                });
            }
            
            var school = await _schoolInterface.GetSchoolDetails(request.SchoolId);
            if (school == null)
            {
                _logger.LogWarning("SchoolId {SchoolId} not found", request.SchoolId);

                return StatusCode(StatusCodes.Status404NotFound, new
                {
                    statusCode = StatusCodes.Status404NotFound,
                    message = $" School with ID {request.SchoolId} not found."
                });
            }

            if (await _repository.ExistsByNameAsync(request.CategoryName,request.SchoolId, request.Id))
            {
                _logger.LogWarning("Duplicate category name '{Name}' for SchoolId {SchoolId}", request.CategoryName, request.SchoolId);

                return StatusCode(StatusCodes.Status400BadRequest, new
                {
                    statusCode = StatusCodes.Status400BadRequest,
                    message = $"Category '{request.CategoryName}' already exists."
                });
            }

            var entity = FeeCategoryMapper.ToEntity(request);
            var updated = await _repository.UpdateAsync(entity);

            _logger.LogInformation("FeeCategory updated successfully Id {Id}", updated.Id);

            return StatusCode(StatusCodes.Status200OK, new
            {
                statusCode = StatusCodes.Status200OK,
                message = "Fee category updated successfully.",
                data = FeeCategoryMapper.ToCreateResponse(updated)
            });
        }

        [HttpDelete("{id}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Delete(int id)
        {
            var deleted = await _repository.DeleteAsync(id);

            if (!deleted)
            {
                _logger.LogWarning("FeeCategory not found for Id {Id}", id);

                return Ok(new
                {
                    statusCode = StatusCodes.Status404NotFound,
                    message = $"Category with Id {id} not found."
                });
            }
            _logger.LogInformation("FeeCategory deleted successfully Id {Id}", id);

            return Ok(new
            {
                statusCode = StatusCodes.Status200OK,
                message = "Fee category deleted successfully."
            });
        }
    }
}
