using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using NuGet.Protocol.Core.Types;
using SMSystem.Entity.ModelDTO.FeeAdjustTypeDTO;
using SMSystem.Services.Interfaces;
using SMSystem.Services.Mappers;

namespace SMSystem.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class FeeAdjustController : ControllerBase
    {
        private readonly IFeeAdjustmentTypeRepository _repository;

        public FeeAdjustController(IFeeAdjustmentTypeRepository repository)
        {
            _repository = repository;
        }

        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<IActionResult> GetAll([FromQuery] FeeAdjustmentTypeFilterDto filter)
        {
            var entities = await _repository.GetAllAsync(filter);
            return Ok(entities.Select(FeeAdjustmentTypeMapper.ToDto));
        }

        [HttpPost]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> Create([FromBody] CreateFeeAdjustTypeDto dto)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            var entity = FeeAdjustmentTypeMapper.ToEntity(dto);
            var created = await _repository.AddAsync(entity);

            return Ok(new
            {
                statusCode = StatusCodes.Status200OK,
                message = "Fee Adjustment Type created successfully.",
                data = FeeAdjustmentTypeMapper.ToDto(created)
            });

        }

        [HttpDelete("{id}")]
[ProducesResponseType(StatusCodes.Status200OK)]
[ProducesResponseType(StatusCodes.Status404NotFound)]
public async Task<IActionResult> Delete(int id)
{
    var deleted = await _repository.DeleteAsync(id);
    if (!deleted) 
        return NotFound(new
        {
            statusCode = StatusCodes.Status404NotFound,
            message = "Fee Adjustment Type not found."
        });

    return Ok(new
    {
        statusCode = StatusCodes.Status200OK,
        message = "Fee Adjustment Type deleted successfully."
    });
}

    }
}
