using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace SMSystem.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class RoleController : ControllerBase
    {
        private readonly RoleManager<IdentityRole> _roleManager;

        public RoleController(RoleManager<IdentityRole> roleManager)
        {
            _roleManager = roleManager;
        }

        [HttpGet("list")]
        public async Task<IActionResult> GetRoles()
        {
            var roles = _roleManager.Roles
            .Select(role => new 
            {
                id = role.Id,
                name = role.Name,
                normalizedName = role.NormalizedName
            })
            .ToList();

            return Ok(roles);
        }
    }
}
