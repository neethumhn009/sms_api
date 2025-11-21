using Microsoft.AspNetCore.Mvc;
using SMSystem.Entity.Common;
using SMSystem.Entity.ModelDTO.HouseDTO;
using SMSystem.Services.Interfaces;

namespace SMSystem.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class HouseController : ControllerBase
    {
        private readonly IHouseRepository _houseRepository;

        public HouseController(IHouseRepository houseRepository)
        {
            _houseRepository = houseRepository;
        }


        [HttpGet("school/{schoolId}")]
        [ProducesResponseType(typeof(ApiResult<List<GetHouseResponse>>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> GetAllHouses(int schoolId, CancellationToken cancellationToken)
        {
            var result = await _houseRepository.GetAllHouseAsync(schoolId, cancellationToken);
            return StatusCode(int.Parse(result.StatusCode), result);
        }

        [HttpGet("get-by-id/{id}")]
        [ProducesResponseType(typeof(ApiResult<GetHouseResponse>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> GetHouseById(int id, CancellationToken cancellationToken)
        {
            var result = await _houseRepository.GetHouseByIdAsync(id, cancellationToken);
            return StatusCode(int.Parse(result.StatusCode), result);
        }

        [HttpPost("create")]
        [ProducesResponseType(typeof(ApiResult<GetHouseResponse>), StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> CreateHouse([FromBody] CreateHouseRequest request, CancellationToken cancellationToken)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var result = await _houseRepository.CreateHouseAsync(request, cancellationToken);
            return StatusCode(int.Parse(result.StatusCode), result);
        }

        [HttpDelete("delete/{id}")]
        [ProducesResponseType(typeof(ApiResult<string>), StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> DeleteHouse(int id, CancellationToken cancellationToken)
        {
            var result = await _houseRepository.DeleteHouseAsync(id, cancellationToken);
            return StatusCode(int.Parse(result.StatusCode), result);
        }

        [HttpPut("update")]
        [ProducesResponseType(typeof(ApiResult<GetHouseResponse>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> UpdateHouse([FromBody] UpdateHouseRequest request, CancellationToken cancellationToken)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }


            var result = await _houseRepository.UpdateHouseAsync(request, cancellationToken);
            return StatusCode(int.Parse(result.StatusCode), result);
        }

        [HttpPost("assign-student")]
        [ProducesResponseType(typeof(ApiResult<GetHouseResponse>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> AssignStudentToHouseAsync([FromBody] AssignHouseRequest request, CancellationToken cancellationToken)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }


            var result = await _houseRepository.AssigntoStudentAsync(request, cancellationToken);
            return StatusCode(int.Parse(result.StatusCode), result);
        }


    }
}