using Microsoft.AspNetCore.Mvc;
using SMSystem.Entity.DatabaseContext;
using SMSystem.Entity.ModelDTO.DesignationDTO;
using SMSystem.Entity.Models;
using SMSystem.Services.Interfaces;
using SMSystem.Services.Mappers;

namespace SMSystem.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DesignationController : ControllerBase
    {
        private readonly ApplicationDbContext _context;
        private readonly DesignationInterface _designationInterface;
        public DesignationController(ApplicationDbContext context, DesignationInterface designationInterface)
        {
            _context = context;
            _designationInterface = designationInterface;
        }

        [HttpPost("create-designation")]
        public async Task<IActionResult> CreateDesignation([FromBody] CreatedesignationDTO desDTO)
        {

            var designationModel = desDTO.ToCreatedesignationDTO();
            await _designationInterface.CreateDesignationAsync(designationModel);
            return Ok(designationModel.ToGetdesignationDTO());
        }

        [HttpGet("get-all-designation/{schoolId:int}")]
        public async Task<IActionResult> GetDesignations([FromRoute] int schoolId)
        {
            var des = await _designationInterface.GetAllAsync(schoolId);
            var desDTO = des.Select(d => d.ToGetdesignationDTO());
            return Ok(desDTO);
        }

        [HttpGet("get-designation-by-id/{id:int}")]
        public async Task<IActionResult> Getbyid(int id)
        {
            var designation = await _designationInterface.GetDesignationByIdAsync(id);

            if (designation == null)
            {
                return NotFound(new { message = "No data found" });
            }

            return Ok(designation.ToGetdesignationDTO());
        }
        
        [HttpDelete("delete_designation/{id:int}")]
        public async Task<IActionResult> deletedesignation(int id)
        {
            try
            {
                var @des = await _designationInterface.DeleteDesignationAsync(id);
                if (@des == null)
                    return NotFound(new { message = "No data found" });
                
                return Ok(new { message = "Designation deleted successfully" });
            }
            catch (Exception ex)
            {
                // This will catch our custom exception and return the user-friendly message
                return BadRequest(new { message = ex.Message });
            }
        }
        
        [HttpPut("update_class/{id:int}")]
        public async Task<IActionResult> UpdateClass(int id, CreatedesignationDTO designationDto)
        {
            var clsModel = designationDto.ToCreatedesignationDTO();
            var clas = await _designationInterface.UpdateDesignationAsync(id, clsModel);
            if (clas == null) return NotFound(new { message = "No Data Found" });


            // Return updated designation with roles
            var updatedDTO = clas.ToGetdesignationDTO();
            return Ok(updatedDTO);
        }

        [HttpGet("export-designation-excel/{schoolId}")]
        public async Task<IActionResult> ExportdesignationExcel(int schoolId)
        {
            var excelBytes = await _designationInterface.GeneratedesignationExcelAsync(schoolId);
            return File(excelBytes,
                "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                $"DesignationDetails_{schoolId}.xlsx");
        }

    }
}
