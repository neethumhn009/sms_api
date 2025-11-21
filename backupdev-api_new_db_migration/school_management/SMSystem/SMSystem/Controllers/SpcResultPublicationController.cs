using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SMSystem.Entity.ModelDTO.StudentProgressCardPublishDTO;
using SMSystem.Services.Interfaces;
using SMSystem.Services.Mappers;

namespace SMSystem.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SpcResultPublicationController : ControllerBase
    {
        private readonly ISpcResultPublicationRepository _repository;

        public SpcResultPublicationController(ISpcResultPublicationRepository repository)
        {
            _repository = repository;
        }

        [HttpPost]
        public async Task<IActionResult> Create(CreateSpcResultPublicationDto request)
        {
            try
            {
                var entity = SpcResultPublicationMapper.ToEntity(request);
                var result = await _repository.CreateAsync(entity);
                var response = SpcResultPublicationMapper.ToDto(result);
                return Ok(response);
            }
            catch (InvalidOperationException ex)
            {
                return Conflict(new { message = ex.Message });
            }
        }

        [HttpGet("by-parent/{parentId}")]
        public async Task<IActionResult> GetByParentId(string parentId,
            [FromQuery] int? studentId,
            [FromQuery] int? academicYearId)
        {
            var result = await _repository.GetByParentIdAsync(parentId, studentId, academicYearId);
            if (result == null)
                return NotFound($"No publication found for Parent");

            var dto = SpcResultPublicationMapper.ToGetDto(result);
            return Ok(dto);
        }
    }
}
