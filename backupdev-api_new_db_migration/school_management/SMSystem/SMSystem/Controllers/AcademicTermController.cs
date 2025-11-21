using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SMSystem.Entity.ModelDTO.TermDTO;
using SMSystem.Services.Interfaces;
using SMSystem.Services.Mappers;
using System.ComponentModel.DataAnnotations;

namespace SMSystem.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AcademicTermController : ControllerBase
    {
        private readonly IAcademicTermRepository _repository;
        private readonly AcademicYearInterface _academicYearInterface;
        private readonly ISchool _schoolInterface;
        private readonly ILogger<AcademicTermController> _logger;

        public AcademicTermController(IAcademicTermRepository repository,AcademicYearInterface academicYearInterface,ISchool school,ILogger<AcademicTermController> logger)
        {
            _repository = repository;
            _schoolInterface = school;
            _academicYearInterface = academicYearInterface;
            _logger = logger;
        }

        [HttpPost]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> Create(CreateAcademicTermRequest request)
        {

           
           
                var today = DateOnly.FromDateTime(DateTime.UtcNow);
                var maxAllowedDate = today.AddYears(10);

                /*if (request.StartDate < today || request.EndDate < today)
                {
                    return StatusCode(StatusCodes.Status400BadRequest, new
                    {
                        statusCode = StatusCodes.Status400BadRequest,
                        message = "Dates cannot be in the past."
                    });
                }*/

                if (request.StartDate > maxAllowedDate || request.EndDate > maxAllowedDate)
                {
                    return StatusCode(StatusCodes.Status400BadRequest, new
                    {
                        statusCode = StatusCodes.Status400BadRequest,
                        message = $"Dates cannot be beyond {maxAllowedDate:dd-MM-yyyy}."
                    });
                }

                if (request.StartDate > request.EndDate)
                {
                    return StatusCode(StatusCodes.Status400BadRequest, new
                    {
                        statusCode = StatusCodes.Status400BadRequest,
                        message = "StartDate must be earlier than or equal to EndDate."
                    });
                }
            
            var academicYear = await _academicYearInterface.GetAcademicYearByIdAsync(request.AcademicYearId);
            if (academicYear == null)
            {
                return StatusCode(StatusCodes.Status404NotFound, new
                {
                    statusCode = StatusCodes.Status404NotFound,
                    message = $"Academic Year with ID {request.AcademicYearId} not found."
                });
            }
            var school = await _schoolInterface.GetSchoolDetails(request.SchoolId);
            if (school == null)
            {
                return StatusCode(StatusCodes.Status404NotFound, new
                {
                    statusCode = StatusCodes.Status404NotFound,
                    message = $" School with ID {request.SchoolId} not found."
                });
            }
            if (request.StartDate < academicYear.StartDate || request.EndDate > academicYear.EndDate)
            {
                return BadRequest(new
                {
                    statusCode = StatusCodes.Status400BadRequest,
                    message = $"The term dates must fall within the academic year ({academicYear.StartDate:dd-MM-yyyy} to {academicYear.EndDate:dd-MM-yyyy})."
                });
            }
            /*var exists = await _repository.ExistsAsync(request.SchoolId, request.AcademicYearId);
            if (exists)
            {
                return StatusCode(StatusCodes.Status409Conflict, new
                {
                    statusCode = StatusCodes.Status409Conflict,
                    message = $"An AcademicTerm already exists ."
                });
            }*/

            if (await _repository.ExistsByNameWithYearAsync(request.TermName, request.SchoolId, request.AcademicYearId))
            {

                _logger.LogWarning("Duplicate term detected: {CategoryName} for SchoolId {SchoolId} and AcademicYearId {AcademicYearId} ", request.TermName, request.SchoolId, request.AcademicYearId);
                return Ok(new
                {
                    statusCode = StatusCodes.Status400BadRequest,
                    message = $"Term '{request.TermName}' already exists."
                });
            }

            if (await _repository.ExistsOverlappingTermAsync(request.SchoolId, request.AcademicYearId, request.StartDate, request.EndDate))
            {
                _logger.LogWarning("Overlapping term dates detected for SchoolId {SchoolId} and AcademicYearId {AcademicYearId}",
                    request.SchoolId, request.AcademicYearId);

                return BadRequest(new
                {
                    statusCode = StatusCodes.Status400BadRequest,
                    message = "The term dates overlap with an existing term for the same academic year."
                });
            }

            var entity = AcademicTermMapper.ToEntity(request);
            var created = await _repository.AddAsync(entity);

            return StatusCode(StatusCodes.Status200OK, new
            {
                statusCode = StatusCodes.Status200OK,
                message = "Academic term created successfully.",
                data = AcademicTermMapper.ToDto(created)
            });
        }

        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<IActionResult> GetAll([FromQuery, Required] int schoolId, [FromQuery, Required] int academicYearId)
        {
            var entities = await _repository.GetAllAsync(schoolId, academicYearId);
            return StatusCode(StatusCodes.Status200OK, new
            {
                statusCode = StatusCodes.Status200OK,
                data = AcademicTermMapper.ToDtoList(entities)
            });
        }

        [HttpGet("{id}")]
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
                    message = $"Academic term with Id {id} not found."
                });
            }

            return StatusCode(StatusCodes.Status200OK, new
            {
                statusCode = StatusCodes.Status200OK,
                data = AcademicTermMapper.ToDto(entity)
            });
        }

        [HttpPut]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Update(UpdateAcademicTermRequest request)
        {
            if (request.Id <= 0)
            {
                return StatusCode(StatusCodes.Status404NotFound, new
                {
                    statusCode = StatusCodes.Status404NotFound,
                    message = $"Academic term with Id {request.Id} not found."
                });
            }

            
                var today = DateOnly.FromDateTime(DateTime.UtcNow);
                var maxAllowedDate = today.AddYears(10); 

                if (request.StartDate > maxAllowedDate || request.EndDate > maxAllowedDate)
                {
                    return StatusCode(StatusCodes.Status400BadRequest, new
                    {
                        statusCode = StatusCodes.Status400BadRequest,
                        message = $"Dates cannot be beyond {maxAllowedDate:dd-MM-yyyy}."
                    });
                }
                // Rule 1: StartDate must be earlier than or equal to EndDate
                if (request.StartDate > request.EndDate)
                {
                    return StatusCode(StatusCodes.Status400BadRequest, new
                    {
                        statusCode = StatusCodes.Status400BadRequest,
                        message = "StartDate must be earlier than or equal to EndDate."
                    });
                }
            


            var academicYear = await _academicYearInterface.GetAcademicYearByIdAsync(request.AcademicYearId);
            if (academicYear == null)
            {
                return StatusCode(StatusCodes.Status404NotFound, new
                {
                    statusCode = StatusCodes.Status404NotFound,
                    message = $"Academic Year with ID {request.AcademicYearId} not found."
                });
            }
            var school = await _schoolInterface.GetSchoolDetails(request.SchoolId);
            if (school == null)
            {
                return StatusCode(StatusCodes.Status404NotFound, new
                {
                    statusCode = StatusCodes.Status404NotFound,
                    message = $" School with ID {request.SchoolId} not found."
                });
            }

           

            var existing = await _repository.GetByIdAsync(request.Id);
            if (existing == null)
            {
                return StatusCode(StatusCodes.Status404NotFound, new
                {
                    statusCode = StatusCodes.Status404NotFound,
                    message = $"Academic term with Id {request.Id} not found."
                });
            }

            /*var exists = await _repository.ExistsAsync(request.SchoolId, request.AcademicYearId, request.Id);
            if (exists)
            {
                return StatusCode(StatusCodes.Status409Conflict, new
                {
                    statusCode = StatusCodes.Status409Conflict,
                    message = $"Another AcademicTerm already exists for SchoolId {request.SchoolId} and AcademicYearId {request.AcademicYearId}."
                });
            }*/
            if (await _repository.ExistsByNameAsync(request.TermName, request.SchoolId, request.AcademicYearId, request.Id))
            {
                _logger.LogWarning("Duplicate term name '{Name}' for SchoolId {SchoolId} and AcademicYearId {AcademicYearId}", request.TermName, request.SchoolId, request.AcademicYearId);

                return StatusCode(StatusCodes.Status400BadRequest, new
                {
                    statusCode = StatusCodes.Status400BadRequest,
                    message = $"Term Name '{request.TermName}' already exists."
                });
            }


            var entity = AcademicTermMapper.ToEntity(request);
            var updated = await _repository.UpdateAsync(entity);

            return StatusCode(StatusCodes.Status200OK, new
            {
                statusCode = StatusCodes.Status200OK,
                message = "Academic term updated successfully.",
                data = AcademicTermMapper.ToDto(updated)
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
                return StatusCode(StatusCodes.Status404NotFound, new
                {
                    statusCode = StatusCodes.Status404NotFound,
                    message = $"Academic term with Id {id} not found."
                });
            }

            return StatusCode(StatusCodes.Status200OK, new
            {
                statusCode = StatusCodes.Status200OK,
                message = "Academic term deleted successfully."
            });
        }
        

        [HttpGet("academicYear/{id}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetByAcademicYearId(int id)
        {
            var entity = await _repository.GetByAcademicYearIdAsync(id);
            if (entity == null)
            {
                return StatusCode(StatusCodes.Status404NotFound, new
                {
                    statusCode = StatusCodes.Status404NotFound,
                    message = $"Academic Year with Id {id} not found."
                });
            }

            return StatusCode(StatusCodes.Status200OK, new
            {
                statusCode = StatusCodes.Status200OK,
                data = AcademicTermMapper.ToDto(entity)
            });
        }
    }
}
