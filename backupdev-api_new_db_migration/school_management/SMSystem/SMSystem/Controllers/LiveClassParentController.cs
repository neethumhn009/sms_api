using Microsoft.AspNetCore.Mvc;
using SMSystem.Services.Interfaces;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace SMSystem.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class LiveClassParentController : ControllerBase
    {
        private readonly LiveClassParentInterface _liveClassParentRepository;

        public LiveClassParentController(LiveClassParentInterface liveClassParentRepository)
        {
            _liveClassParentRepository = liveClassParentRepository;
        }

        // GET: api/LiveClassParent/{studentId}
        [HttpGet("get-live-class-by-parent{studentId}")]
        public async Task<IActionResult> GetLiveClassesByStudent(int studentId)
        {
            try
            {
                var liveClasses = await _liveClassParentRepository.GetAllAsync(studentId);

                if (liveClasses == null || liveClasses.Count == 0)
                {
                    return NotFound(new { Message = "No live classes found for this student." });
                }

                return Ok(liveClasses);
            }
            catch (Exception ex)
            {
                // Log the exception (not shown here for brevity)
                return StatusCode(500, new { Message = "An error occurred while processing the request.", Error = ex.Message });
            }
        }
    }
}
