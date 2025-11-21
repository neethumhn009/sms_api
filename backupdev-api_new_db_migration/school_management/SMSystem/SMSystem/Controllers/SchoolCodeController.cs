using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;


namespace SMSystem.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SchoolCodeController : ControllerBase
    {
        private readonly IConfiguration _configuration;

        public SchoolCodeController(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        [HttpGet]
        public IActionResult GetSchoolCode()
        {
            // Read from appsettings.json
            var code = _configuration["Schoolcode:code"];

            if (string.IsNullOrEmpty(code))
            {
                return NotFound("School code not configured.");
            }

            return Ok(new { code });
        }
    }
}
