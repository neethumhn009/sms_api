using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SMSystem.Entity.DatabaseContext;
using SMSystem.Services.Interfaces;
using SMSystem.Mappers;
using SMSystem.Entity.ModelDTO.DivisionDTO;
using SMSystem.Entity.Models;

namespace SMSystem.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DivisionsController : ControllerBase
    {
        private readonly ApplicationDbContext _context;
        private readonly DivisionInterface _divisionInterface;

        public DivisionsController(ApplicationDbContext context, DivisionInterface divisionInterface)
        {
            _context = context;
            _divisionInterface = divisionInterface;
        }

        // GET: api/Divisions
        [HttpGet("get-all-division/{ClassId:int}")]
        public async Task<IActionResult> GetDivisions(int ClassId)
        {
            var division = await _divisionInterface.GetDivisionsAsync(ClassId);
            if (division is null) return NotFound(new { message = "No data found" });

            // Passing data as with custom response
            var divisionModel = division.Select(d => d.ToGetDivision());
            return Ok(divisionModel);
        }

        // GET: api/Divisions/5
        [HttpGet("get-division-details/{id:int}")]
        public async Task<IActionResult> GetDivision(int id)
        {
            var division = await _divisionInterface.GetDivisionByIdAsync(id);

            if (division == null)
            {
                return NotFound(new { message = "No data found" });
            }

            return Ok(division.ToGetDivision());
        }

        // PUT: api/Divisions/5

        [HttpPut("update-division/{id:int}")]
        public async Task<IActionResult> PutDivision(int id, CreateDivisionDTO division)
        {
            try
            {
                var diviModel = division.ToCreateDivision();
                var divi = await _divisionInterface.UpdateDivisionAsync(id, diviModel);
                if (divi is null) return NotFound(new { message = "No data found" });

                return Ok(divi.ToGetDivision());
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { message = ex.Message });
            }

        }

        // POST: api/Divisions

        [HttpPost("create-division/{ClassId}")]
        public async Task<IActionResult> CreateDivision(int ClassId, CreateDivisionDTO division)
        {
            try
            {
                var divisionDTO = division.ToCreateDivision();

                var divi = await _divisionInterface.CreateDivisionAsync(ClassId, divisionDTO);

                if (divi is null) return NotFound(new { message = "No data found" });

                return Ok(divi.ToGetDivision());
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { message = ex.Message });
            }
        }

        // DELETE: api/Divisions/5
        [HttpDelete("delete-division/{id:int}")]
        public async Task<IActionResult> DeleteDivision(int id)
        {
            var division = await _divisionInterface.DeleteDivisionAsync(id);
            if (division == null)
            {
                NotFound(new { message = "No data found" });
            }

            return Ok(new { message = "Data deleted" });
        }

    }
}
