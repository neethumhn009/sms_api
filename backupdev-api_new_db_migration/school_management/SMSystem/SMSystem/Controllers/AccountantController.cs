using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SMSystem.Entity.ModelDTO.AccountantDTO;
using SMSystem.Services.Interfaces;

namespace SMSystem.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AccountantController : ControllerBase
    {
        private readonly IAccountantRepository _repository;

        public AccountantController(IAccountantRepository repository)
        {
            _repository = repository;
        }

        //[HttpPost("register-accountant")]
        //[ProducesResponseType(StatusCodes.Status200OK)]
        //[ProducesResponseType(StatusCodes.Status400BadRequest)]
        //public async Task<IActionResult> RegisterAccountant([FromBody] RegisterAccountantDto dto)
        //{
        //    if (!ModelState.IsValid) return BadRequest(ModelState);

        //    var accountant = await _repository.RegisterAsync(dto);

        //    if (accountant == null)
        //        return BadRequest(new { Errors = "Accountant registration failed" });

        //    return Ok(new
        //    {
        //        Message = "Accountant registered successfully",
        //        accountant.Id,
        //        accountant.Email
        //    });
        //}
    }
}
