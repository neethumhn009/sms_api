using Microsoft.AspNetCore.Mvc;
using SMSystem.Entity.ModelDTO.TimeTableDTO;
using SMSystem.Services.Common.Types;
using SMSystem.Services.Interfaces;

namespace SMSystem.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TimeTableController : ControllerBase
    {
        private readonly ITimetableRepostory _timetable;
        private readonly ILogger<TimeTableController> _logger;

        public TimeTableController(ITimetableRepostory timetable, ILogger<TimeTableController> logger
        )
        {
            _timetable = timetable;
            _logger = logger;
        }

        // [HttpPost("generate-timetable/{schoolId}/{academicYearId}")]
        // public async Task<IActionResult> GenerateTimetable(
        //     [FromRoute] int schoolId,
        //     [FromRoute] int academicYearId,
        //     [FromBody] TimetableRequestDto request)
        // {
        //     return Ok("");
        // }

        [HttpGet("get-timetable/{classId:int}/{divisionId:int}/{academicYearId:int}")]
        public async Task<IActionResult> GetTimetable([FromRoute] int classId, [FromRoute] int divisionId,
            [FromRoute] int academicYearId)
        {
            return Ok("");
        }

        // New Timetable Setup Endpoints

        /// <summary>
        /// Create a new timetable setup configuration
        /// </summary>
        [HttpPost("setup")]
        public async Task<IActionResult> CreateTimetableSetup(
            [FromBody] TimetableSetupDto setupDto,
            CancellationToken cancellationToken)
        {
            var result = await _timetable.CreateTimetableSetup(setupDto, cancellationToken);
            
            if (!result.Success)
            {
                return BadRequest(result);
            }
            
            return Ok(result);
        }

        /// <summary>
        /// Update an existing timetable setup configuration
        /// </summary>
        [HttpPut("setup/{setupId}")]
        public async Task<IActionResult> UpdateTimetableSetup(
            [FromRoute] int setupId,
            [FromBody] TimetableSetupDto setupDto,
            CancellationToken cancellationToken)
        {
            var result = await _timetable.UpdateTimetableSetup(setupId, setupDto, cancellationToken);
            
            if (!result.Success)
            {
                return BadRequest(result);
            }
            
            return Ok(result);
        }

        /// <summary>
        /// Get timetable setup configuration for a school and academic year
        /// </summary>
        [HttpGet("setup/{schoolId}/{academicYearId}/{academicStageId}")]
        public async Task<IActionResult> GetTimetableSetup(
            [FromRoute] int schoolId,
            [FromRoute] int academicYearId,
            [FromRoute] int academicStageId,
            CancellationToken cancellationToken)
        {
            var result = await _timetable.GetTimetableSetup(schoolId, academicYearId, academicStageId, cancellationToken);
            
            if (!result.Success)
            {
                return NotFound(result);
            }
            
            return Ok(result);
        }

        /// <summary>
        /// Delete a timetable setup configuration
        /// </summary>
        [HttpDelete("setup/{setupId}")]
        public async Task<IActionResult> DeleteTimetableSetup(
            [FromRoute] int setupId,
            CancellationToken cancellationToken)
        {
            var result = await _timetable.DeleteTimetableSetup(setupId, cancellationToken);
            
            if (!result.Success)
            {
                return BadRequest(result);
            }
            
            return Ok(result);
        }

        [HttpPost("create-timetable")]
        [ProducesResponseType(typeof(Result<int?>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(Result<int?>), StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> CreateTimetable([FromBody]TimeTableCreateDto dto, CancellationToken cancellationToken)
        {
            var result =  await _timetable.CreateTimetable(dto, cancellationToken);
            return result.ToActionResult();
        }

        [HttpGet("get-all/{schoolId:int}")]
        [ProducesResponseType(typeof(Result<List<TimetableViewDto>>), StatusCodes.Status200OK)]
        [ProducesResponseType( StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> GetAllTimetables([FromRoute] int schoolId, CancellationToken cancellationToken)
        {
            var result = await _timetable.GetAll(schoolId, cancellationToken);
            return result.ToActionResult();
        }

        [HttpGet("get-by-id/{timetableId:int}")]
        [ProducesResponseType(typeof(Result<TimetableViewDto?>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(Result<TimetableViewDto?>), StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> GetTimetableById([FromRoute] int timetableId, CancellationToken cancellationToken)
        {
            var result = await _timetable.GetById(timetableId, cancellationToken);
            return result.ToActionResult();
        }

        [HttpPut("update-timetable/{timetableId:int}")]
        [ProducesResponseType(typeof(Result<bool>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(Result<bool>), StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> UpdateTimetable([FromRoute] int timetableId,[FromBody] TimetableUpdateDto dto, CancellationToken cancellationToken)
        {
            var result = await _timetable.UpdateTimetable(timetableId, dto, cancellationToken);
            return result.ToActionResult();
        }

        [HttpPost]
        [Route("publish-timetable/{timetableId:int}")]
        [ProducesResponseType(typeof(Result<bool>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(Result<bool>), StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> PublishTimetable([FromRoute] int timetableId,
            CancellationToken cancellationToken)
        {
            var result = await _timetable.PublishAsync(timetableId, cancellationToken);
            return result.ToActionResult();
        }
    }
}