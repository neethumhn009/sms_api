using Microsoft.AspNetCore.Mvc;

namespace SMSystem.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TestController : ControllerBase
    {

        [HttpGet("test-api")]
        public async Task<IActionResult> TestAPI()
        {
            Console.WriteLine("Testing....");
            await Task.Delay(1000); 

            return Ok(new { message = "Test API" });
        }

    }
}
