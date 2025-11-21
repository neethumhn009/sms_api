using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SMSystem.Entity.ModelDTO.UserDTO;

namespace SMSystem.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AdministrativeController : ControllerBase
    {
        private readonly RoleManager<IdentityRole> _roleManager;

        public AdministrativeController(RoleManager<IdentityRole> roleManager)
        {
            _roleManager = roleManager;
        }

        [HttpGet]
        [Route("GetRoles")]
        public async Task<IActionResult> GetRoles()
        {
            var roles = await _roleManager.Roles.ToListAsync();
            return Ok(roles);
        }

        [HttpPost]
        [Route("AddRole")]
        public async Task<IActionResult> AddRole([FromBody] Role role)
        {
            var newRole = new IdentityRole(role.RoleName);
            var result = await _roleManager.CreateAsync(newRole);

            if (result.Succeeded)
            {
                return CreatedAtAction(nameof(GetRole), new { id = newRole.Id }, newRole);
            }

            return BadRequest(new { message = result.Errors });
        }


        [HttpGet]
        [Route("GetRole/{id:}")]

        public async Task<IActionResult> GetRole(string id)
        {
            var role = await _roleManager.FindByIdAsync(id);

            if (role == null)
            {
                return NotFound(new { message = "No data found" });
            }

            return Ok(role);
        }

        //[HttpDelete("{id}")]
        //public async Task<ActionResult> DeleteRole(string id)
        //{
        //    var role = await _roleManager.FindByIdAsync(id);

        //    if (role == null)
        //    {
        //        return NotFound();
        //    }

        //    var result = await _roleManager.DeleteAsync(role);

        //    if (result.Succeeded)
        //    {
        //        return NoContent();
        //    }

        //    return BadRequest(result.Errors);
        //}

        [HttpDelete]
        [Route("DeleteRole")]
        public async Task<IActionResult> DeleteRole([FromBody] Role model)
        {
            var role = await _roleManager.FindByNameAsync(model.RoleName);

            if (role == null)
            {
                return NotFound(new { message = "No data found" });
            }

            var result = await _roleManager.DeleteAsync(role);

            if (result.Succeeded)
            {
                return Ok(new { Message = "Deleted" });
            }

            return BadRequest(new { message = result.Errors });
        }



    }
}


