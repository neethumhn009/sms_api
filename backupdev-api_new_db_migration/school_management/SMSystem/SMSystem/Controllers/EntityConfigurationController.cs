using Humanizer;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SMSystem.Entity.ModelDTO.EntityConfigurationDTO;
using SMSystem.Entity.ModelDTO.GlobalSettingsDTO;
using SMSystem.Services.Interfaces;
using SMSystem.Services.Mappers;
using System.ComponentModel.DataAnnotations;

namespace SMSystem.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EntityConfigurationController : ControllerBase
    {
        private readonly IEntityConfigurationRepository _repository;

        public EntityConfigurationController(IEntityConfigurationRepository repository)
        {
            _repository = repository;
        }

        // POST: api/EntityConfiguration
        [HttpPost]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> Create([FromBody] CreateEntityConfigurationDto request)
        {
            if (!ModelState.IsValid)
            {
                return StatusCode(StatusCodes.Status400BadRequest, new
                {
                    statusCode = StatusCodes.Status400BadRequest,
                    message = "Invalid request data.",
                    errors = ModelState.Values.SelectMany(v => v.Errors.Select(e => e.ErrorMessage))
                });
            }

           
            int length = request.StartNumber.ToString().Length;
            if (length != request.NumberOfDigits)
            {
                return StatusCode(StatusCodes.Status400BadRequest, new
                {
                    statusCode = StatusCodes.Status400BadRequest,
                    message = $"StartNumber must be exactly {request.NumberOfDigits} digits long."
                });
            }

            var exists = await _repository.GetByEntityTypeAsync(request.EntityType);
            if (exists != null)
            {
                return StatusCode(StatusCodes.Status400BadRequest, new
                {
                    statusCode = StatusCodes.Status400BadRequest,
                    message = $"Configuration for {request.EntityType} already exists."
                });
            }

            var entity = EntityConfigurationMapper.ToEntity(request);
            var created = await _repository.CreateAsync(entity);

            return Ok(new
            {
                statusCode = StatusCodes.Status200OK,
                message = "Entity configuration created successfully.",
                data = EntityConfigurationMapper.ToDto(created)
            });
        }

        // GET: api/EntityConfiguration
        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<IActionResult> GetAll()
        {
            var entities = await _repository.GetAllAsync();
            return Ok(new
            {
                statusCode = StatusCodes.Status200OK,
                message = "Entity configurations retrieved successfully.",
                data = entities.Select(EntityConfigurationMapper.ToDto)
            });
        }

        // GET: api/EntityConfiguration/{id}
        [HttpGet("{id:int}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetById(int id)
        {
            var entity = await _repository.GetByIdAsync(id);
            if (entity == null)
            {
                return StatusCode(StatusCodes.Status404NotFound, new
                {
                    statusCode = StatusCodes.Status404NotFound,
                    message = $"Entity configuration with Id {id} not found."
                });
            }

            return Ok(new
            {
                statusCode = StatusCodes.Status200OK,
                message = "Entity configuration retrieved successfully.",
                data = EntityConfigurationMapper.ToDto(entity)
            });
        }

        [HttpPut]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Update([FromBody] UpdateEntityConfigurationDto request)
        {
            if (!ModelState.IsValid)
            {
                return StatusCode(StatusCodes.Status400BadRequest, new
                {
                    statusCode = StatusCodes.Status400BadRequest,
                    message = "Invalid request data.",
                    errors = ModelState.Values.SelectMany(v => v.Errors.Select(e => e.ErrorMessage))
                });
            }

            var entity = await _repository.GetByIdAsync(request.Id);
            if (entity == null)
            {
                return StatusCode(StatusCodes.Status404NotFound, new
                {
                    statusCode = StatusCodes.Status404NotFound,
                    message = $"Entity configuration with Id {request.Id} not found."
                });
            }

            EntityConfigurationMapper.UpdateEntity(entity, request);
            var updated = await _repository.UpdateAsync(entity);

            return Ok(new
            {
                statusCode = StatusCodes.Status200OK,
                message = "Entity configuration updated successfully.",
                data = EntityConfigurationMapper.ToDto(updated)
            });
        }


        // DELETE: api/EntityConfiguration/{id}
        [HttpDelete("{id:int}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Delete(int id)
        {
            var entity = await _repository.GetByIdAsync(id);
            if (entity == null)
            {
                return Ok(new
                {
                    statusCode = StatusCodes.Status404NotFound,
                    message = $"Entity configuration with Id {id} not found."
                });
            }

            await _repository.DeleteAsync(entity);
            return Ok(new
            {
                statusCode = StatusCodes.Status200OK,
                message = "Entity configuration deleted successfully."
            });
        }

        // POST: api/EntityConfiguration/data-migration
        [HttpPost("data-migration")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> DataMigration([FromBody] DataMigratonStatusRequest status, CancellationToken cancellationToken)
        {
            try
            {
                var result = await _repository.DataMigrationAsync(status, cancellationToken);
                
                return StatusCode(int.Parse(result.StatusCode), result);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, new
                {
                    statusCode = StatusCodes.Status500InternalServerError,
                    message = "An error occurred during data migration.",
                    error = ex.Message
                });
            }
        }

        // GET: api/EntityConfiguration/data-migration/status
        [HttpGet("data-migration/status")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> GetDataMigrationStatus(CancellationToken cancellationToken)
        {
            try
            {
                var result = await _repository.GetDataMigrationCurrentStatusAsync(cancellationToken);
                
                return StatusCode(int.Parse(result.StatusCode), result);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, new
                {
                    statusCode = StatusCodes.Status500InternalServerError,
                    message = "An error occurred while retrieving data migration status.",
                    error = ex.Message
                });
            }
        }
    }
}
