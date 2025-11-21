using Microsoft.AspNetCore.Mvc;
using SMSystem.Entity.ModelDTO.SchoolDTO;
using SMSystem.Services.Interfaces;
using SMSystem.Services.Mappers;
using SMSystem.Services.Service.FileServices;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace SMSystem.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SchoolController : ControllerBase
    {
        private readonly ISchool _schoolInterface;
        private readonly IFileService _fileServiceInterface;
        public SchoolController(ISchool schoolInterface, IFileService fileServiceInterface)
        {
            _schoolInterface = schoolInterface;
            _fileServiceInterface = fileServiceInterface;
        }


        [HttpGet("get-school-details/{schoolId:int}")]
        public async Task<IActionResult> GetSchoolDetails([FromRoute] int schoolId)
        {
            var result = await _schoolInterface.GetSchoolDetails(schoolId);
            if (result == null) return NotFound(new { message = "No data found" });
            return Ok(result.ToGetSchool());
        }

        [HttpPost("register-school")]
        public async Task<IActionResult> RegisterSchoolAsync([FromForm] CreateSchoolDto schoolDto)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            var schoolModel = schoolDto.ToCreateSchool();
            if (Request.Form.Count > 0 && schoolDto.LogoFile != null)
            {
                string[] allowedFileExtentions = [".jpg", ".jpeg", ".png"];
                string folderName = $"logo/{new string(schoolDto.SchoolName.Where(c => !char.IsWhiteSpace(c)).ToArray())}";

                string createdImageName = await _fileServiceInterface.SaveFileAsync(schoolDto.LogoFile, allowedFileExtentions, folderName);
                schoolModel.Logo = $"Uploads/{folderName}/{createdImageName}";
            }
            var result = await _schoolInterface.RegisterSchoolAsync(schoolModel);
            if (result == null) return BadRequest(new { message = "Please check all fields are valid" });
            return Ok(result.ToGetSchool());
        }


        [HttpPut("update-school/{schoolId:int}")]
        public async Task<IActionResult> UpdateSchoolAsync(int schoolId, [FromForm] UpdateSchoolDto schoolDto)
        {
            if (string.IsNullOrWhiteSpace(Request.Form["NumberOfDigit"]))
                schoolDto.NumberOfDigit = null;

            if (string.IsNullOrWhiteSpace(Request.Form["AdmissionStartingNumber"]))
                schoolDto.AdmissionStartingNumber = null;
            if (!ModelState.IsValid) return BadRequest(ModelState);
            var schoolModel = schoolDto.ToUpdateSchool();

            if (Request.Form.Count > 0 && schoolDto.LogoFile != null)
            {
                string[] allowedFileExtentions = [".jpg", ".jpeg", ".png"];
                string folderName = $"logo/{new string(schoolDto.SchoolName.Where(c => !char.IsWhiteSpace(c)).ToArray())}";

                string createdImageName = await _fileServiceInterface.SaveFileAsync(schoolDto.LogoFile, allowedFileExtentions, folderName);
                schoolModel.Logo = $"Uploads/{folderName}/{createdImageName}";
            }

            var result = await _schoolInterface.UpdateSchool(schoolId, schoolModel);
            if (result == null) return NotFound(new { message = "No data found" });
            return Ok(result.ToGetSchool());
        }


        [HttpDelete("delete-school/{schoolId}")]
        public async Task<IActionResult> Delete(int schoolId)
        {
            var result = await _schoolInterface.DeleteSchool(schoolId);
            if (result == null) return NotFound(new { message = "No data found" });
            return Ok(new { message = "Data deleted" });
        }

        [HttpGet("service/school-exists/{schoolId:int}")]
        public async Task<IActionResult> SchoolExistsAsync([FromRoute] int schoolId)
        {
            var result = await _schoolInterface.SchoolExistsAsync(schoolId);
            if (!result.Success) return StatusCode(500, result); 
            if (!result.Data) return NotFound(result); 
            return Ok(result); 
        }
    }
}
