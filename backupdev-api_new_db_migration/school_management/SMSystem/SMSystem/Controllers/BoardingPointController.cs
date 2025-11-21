using Microsoft.AspNetCore.Mvc;
using SMSystem.Entity.ModelDTO.BoardingDTO;
using SMSystem.Entity.ModelDTO.PickupPointDTO;
using SMSystem.Entity.Models;
using SMSystem.Services.Interfaces;
using SMSystem.Services.Mappers;

namespace SMSystem.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BoardingPointController : ControllerBase
    {
        private readonly BoardingPointInterface _PickupPointInterface;
        public BoardingPointController(BoardingPointInterface PickupPointInterface)
        {
            _PickupPointInterface = PickupPointInterface;
        }

        [HttpGet("get-all-PickupPoints/{schoolId:int}")]
        public async Task<IActionResult> GetAllPickupPoints([FromRoute] int schoolId)
        {
            var PickupPoints = await _PickupPointInterface.GetAllPickupPointAsync(schoolId);

            var PickupPointsDTO = PickupPoints.Select(s => s.ToGetBoardingDTO());

            return Ok(PickupPointsDTO);
        }


        [HttpGet("get-PickupPoint-by-id/{PickupPointId:int}")]
        public async Task<IActionResult> GetPickupPointById([FromRoute] int PickupPointId)
        {

            var PickupPoint = await _PickupPointInterface.GetPickupPointByIdAsync(PickupPointId);
            if (PickupPoint is null) return NotFound(new { message = "No data found" });
            var PickupPointsDTO = PickupPoint.ToGetBoardingDTO();

            return Ok(PickupPointsDTO);
        }
        [HttpPost("create-PickupPoint")]
        public async Task<IActionResult> CreatePickupPoint([FromBody] CreateBoardingPointDTO pickupPointDto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }


            var pickupPointModel = pickupPointDto.ToCreateBoardingDTO();
            try
            {
                var result = await _PickupPointInterface.CreatePickupPointAsync(pickupPointModel);
                if (result == null) return BadRequest(new { message = "Pickup Point data is not correct" });
                return Ok(pickupPointModel.ToGetBoardingDTO());
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { message = ex.Message });
            }
        }


        [HttpPut("update-PickupPoint/{PickupPointId:int}")]
        public async Task<IActionResult> UpdatePickupPoint([FromRoute] int pickupPointId, [FromBody] CreateBoardingPointDTO pickupPoint)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var pickupPointModel = pickupPoint.ToCreateBoardingDTO();
            var pickupPointData = await _PickupPointInterface.UpdatePickupPointAsync(pickupPointId, pickupPointModel);

            if (pickupPointData is null) return NotFound(new { message = "No data found" });

            return Ok(pickupPointData.ToGetBoardingDTO());
        }


        [HttpDelete("delete-PickupPoint/{PickupPointId:int}")]
        public async Task<IActionResult> DeletePickupPoint([FromRoute] int PickupPointId)
        {
            var PickupPointData = await _PickupPointInterface.DeletePickupPointAsync(PickupPointId);
            if (PickupPointData is null) return NotFound(new { message = "No data found" });

            return Ok(new { message = "Data deleted" });
        }

        [HttpGet("search pickup point")]
        public async Task<ActionResult<IEnumerable<BoardingPoint>>> SearchPickupPoints([FromQuery] BoardingPointSearchDTO searchDto)
        {
            var result = await _PickupPointInterface.SearchPickupPointAsync(searchDto);

            if (!result.Any())
            {
                return NotFound("No PickupPoints found matching the criteria.");
            }

            return Ok(result);
        }
    }
}
