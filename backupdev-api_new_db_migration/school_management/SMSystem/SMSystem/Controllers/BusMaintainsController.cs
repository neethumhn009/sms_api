using Microsoft.AspNetCore.Mvc;
using NuGet.Protocol.Core.Types;
using SMSystem.Entity.ModelDTO.BusMaintainsDTO;
using SMSystem.Services.Interfaces;
using SMSystem.Services.Mappers;
using SMSystem.Services.Service.FileServices;

namespace SMSystem.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BusMaintainceController : ControllerBase
    {
        private readonly IBusMaintains _busInterface;
        private readonly IFileService _fileService;
        public BusMaintainceController(IBusMaintains busInterface, IFileService fileService)
        {
            _busInterface = busInterface;
            _fileService = fileService;
        }

        [HttpPost("add-busmaintaince/{schoolId:int}")]
        public async Task<IActionResult> AddBusMaintaince([FromRoute] int schoolId, [FromForm] CreateBusMaintainsDto Dto)
        {
            if (!ModelState.IsValid) return BadRequest(new { messsage = ModelState });

            var convertedBusMaintance = Dto.ToCreateMaintaince();
            try
            {
                if (Dto.File != null && Request.Form.Files.Count > 0)
                {
                    string[] allowedFileExtentions = [".jpg", ".jpeg", ".png", ".pdf", ".doc"];
                    string folderName = $"Maintaince/{Dto.ServiceTitle}";
                    var fileResult = await _fileService.SaveFileAsync(Dto.File, allowedFileExtentions, folderName);

                    convertedBusMaintance.FileNameString = $"Uploads/{folderName}/{fileResult.Trim()}";
                }
                var result = await _busInterface.AddBusMaintainsAsync(schoolId, convertedBusMaintance);

                var response = new GetBusMaintainsDto(
                    Id: result.Id,
                    BusId: result.Bus?.Id,
                    BusNumber: result.Bus?.vehicleNumber,
                    RegistrationNumber: result.Bus?.registrationNumber,
                    Category: result.Category,
                    ServiceTitle: result.ServiceTitle,
                    ServiceDate: result.ServiceDate,
                    ServiceTime: result.ServiceTime,
                    Location: result.Location,
                    Price: result.Price,
                    AcademicYearId: result.AcademicYear.AcademicYearId,
                    AcademicYearStartDate: result.AcademicYear.StartDate,
                    AcademicYearEndDate: result.AcademicYear.EndDate,
                    FileName: result.FileNameString
                    

                );
                return Ok(response);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status400BadRequest, new { message = ex.Message });
            }
        }

        [HttpGet("list-all-maintaince/{schoolId:int}")]
        public async Task<IActionResult> GetAllBusMaintaince([FromRoute] int schoolId, [FromQuery] int? busId)
        {

            var result = await _busInterface.GetAllBusMaintainsAsync(schoolId,busId);
            List<GetBusMaintainsDto> response = result.Select(bm => new GetBusMaintainsDto(
                    Id: bm.Id,
                    BusId: bm.Bus?.Id,
                    BusNumber: bm.Bus?.vehicleNumber,
                    RegistrationNumber: bm.Bus?.registrationNumber,
                    Category: bm.Category,
                    ServiceTitle: bm.ServiceTitle,
                    ServiceDate: bm.ServiceDate,
                    ServiceTime: bm.ServiceTime,
                    Location:bm.Location,
                    Price: bm.Price,
                    AcademicYearId: bm.AcademicYear.AcademicYearId,
                    AcademicYearStartDate: bm.AcademicYear.StartDate,
                    AcademicYearEndDate: bm.AcademicYear.EndDate,
                    FileName: bm.FileNameString
            )).ToList();
            return Ok(response);
        }

        [HttpGet("get-maintaince-details/{maintainceId:int}")]
        public async Task<IActionResult> GetBusMaintainceDetails([FromRoute] int maintainceId)
        {

            var result = await _busInterface.GetBusMaintainsDetailsAsync(maintainceId);

            GetBusMaintainsDto? response = new GetBusMaintainsDto(
                    Id: result.Id,
                    BusId: result.Bus?.Id,
                    BusNumber: result.Bus?.vehicleNumber,
                    RegistrationNumber: result.Bus?.registrationNumber,
                    Category: result.Category,
                    ServiceTitle: result.ServiceTitle,
                    ServiceDate: result.ServiceDate,
                    ServiceTime: result.ServiceTime,
                    Location: result.Location,
                    Price: result.Price,
                    AcademicYearId: result.AcademicYear.AcademicYearId,
                    AcademicYearStartDate: result.AcademicYear.StartDate,
                    AcademicYearEndDate: result.AcademicYear.EndDate,
                    FileName: result.FileNameString);

            return Ok(response);
        }

        [HttpPut("update-maintaince-details/{schoolId:int}/{maintainceId:int}")]
        public async Task<IActionResult> UpdateBusMaintainceDetails([FromRoute] int schoolId, [FromRoute] int maintainceId, [FromForm] UpdateBusMaintainsDto Dto)
        {

            var convertedBusMaintance = Dto.ToUpdateMaintaince();
            if (Dto.File != null && Request.Form.Files.Count > 0)
            {
                string[] allowedFileExtentions = [".jpg", ".jpeg", ".png", ".pdf", ".doc"];
                string folderName = $"Maintaince/{Dto.ServiceTitle}";
                var fileResult = await _fileService.SaveFileAsync(Dto.File, allowedFileExtentions, folderName);

                convertedBusMaintance.FileNameString = $"Uploads/{folderName}/{fileResult.Trim()}";
            }

            var result = await _busInterface.UpdateBusMaintainsAsync(schoolId, maintainceId, convertedBusMaintance);

            GetBusMaintainsDto? response = new GetBusMaintainsDto(
                    Id: result.Id,
                    BusId: result.Bus?.Id,
                    BusNumber: result.Bus?.vehicleNumber,
                    RegistrationNumber: result.Bus?.registrationNumber,
                    Category: result.Category,
                    ServiceTitle: result.ServiceTitle,
                    ServiceDate: result.ServiceDate,
                    ServiceTime: result.ServiceTime,
                    Location: result.Location,  
                    Price: result.Price,
                    AcademicYearId: result.AcademicYear.AcademicYearId,
                    AcademicYearStartDate:result.AcademicYear.StartDate,
                    AcademicYearEndDate: result.AcademicYear.EndDate,
                    FileName: result.FileNameString);

            return Ok(response);
        }

        
        [HttpDelete("remove-busmaintains/{busmaintainsId:int}")]
        public async Task<IActionResult> RemoveBusmaintains([FromRoute] int busmaintainsId)
        {
            try
            {
                var result = await _busInterface.DeleteBusMaintainsAsync(busmaintainsId);

                if (result.isError)
                {
                    return BadRequest(new
                    {
                        message = result.result
                    });
                }

                return Ok(new
                {
                    message = result.result
                });
            }
            catch (Exception)
            {
                return StatusCode(500, new
                {
                    message = "An error occurred while processing your request."
                });
            }
        }

        [HttpGet("bus-expense-graph")]
        public async Task<IActionResult> GetBusExpenseGraph([FromQuery] int academicYearId, [FromQuery] int busId)
        {
            var data = await _busInterface.GetMaintenanceAndFuelGraphData(academicYearId, busId);
            return Ok(data);
        }


    }
}
