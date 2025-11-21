using Microsoft.AspNetCore.Mvc;
using SMSystem.Entity.DatabaseContext;
using SMSystem.Entity.ModelDTO.vehicleDTO;
using SMSystem.Entity.Models;
using SMSystem.Services.Interfaces;
using SMSystem.Services.Service.FileServices;
using SMSystem.Services.Mappers;
using NuGet.DependencyResolver;
using SMSystem.Entity.ModelDTO.StudentDTO;
using Microsoft.EntityFrameworkCore;
using ClosedXML.Excel;
using SMSystem.Entity.Models.Shared;
using SMSystem.Services.Repository;

namespace SMSystem.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class VehicleController : ControllerBase
    {
        private readonly IFileService _fileService;
        private readonly ApplicationDbContext _context;
        private readonly VehiclesInterface _vehiclesInterface;
        private readonly ILogger<VehicleController> _logger;

        public VehicleController(IFileService fileService, ApplicationDbContext context, VehiclesInterface vehiclesInterface, ILogger<VehicleController> logger)
        {
            _fileService = fileService;
            _context = context;
            _vehiclesInterface = vehiclesInterface;
            _logger = logger;

        }
        [HttpPost("create-vehicles")]
public async Task<IActionResult> CreateVehicle([FromForm] AddvehiclesDTO vehicles)
{
    if (vehicles == null)
    {
        return BadRequest("Vehicle data is required.");
    }

    if (!ModelState.IsValid)
    {
        return BadRequest(ModelState);
    }

    try
    {
        // Validate file presence and size
        if (vehicles.fitnesscertificate == null || vehicles.vehicleRegistrationDoc == null || vehicles.PUCcertificates == null || vehicles.insuranceDocument == null)
            return BadRequest(new { message = "All required documents must be provided." });

        // Validate file size (max 5MB)
        if ((vehicles.vehicleRegistrationDoc.Length > 5 * 1024 * 1024) ||
            (vehicles.insuranceDocument.Length > 5 * 1024 * 1024) ||
            (vehicles.PUCcertificates.Length > 5 * 1024 * 1024) ||
            (vehicles.fitnesscertificate.Length > 5 * 1024 * 1024))
        {
            return BadRequest(new { message = "File size should not exceed 5 MB" });
        }

        // Validate file extensions
        string[] allowedExtensions = { ".pdf", ".doc", ".docx", ".png", ".jpg", ".jpeg" };
        if (!IsValidFileExtension(vehicles.vehicleRegistrationDoc.FileName, allowedExtensions) ||
            !IsValidFileExtension(vehicles.insuranceDocument.FileName, allowedExtensions) ||
            !IsValidFileExtension(vehicles.PUCcertificates.FileName, allowedExtensions) ||
            !IsValidFileExtension(vehicles.fitnesscertificate.FileName, allowedExtensions))
        {
            return BadRequest(new { message = "Invalid file type. Allowed types: " + string.Join(", ", allowedExtensions) });
        }

        var convertedvehicles = vehicles.ToAddvehiclesDTO();

        // Save files
        string vehicleRegistrationDocfolderName = $"RegistrationDocuments/{vehicles.vehicleRegistrationNumber}";
        var savedRegTask = await _fileService.SaveFileAsync(vehicles.vehicleRegistrationDoc, allowedExtensions, vehicleRegistrationDocfolderName);
        convertedvehicles.vehicleRegistrationDoc = $"/Uploads/{vehicleRegistrationDocfolderName}/{savedRegTask}";

        string insuranceDocumentsfolderName = $"insuranceDocuments/{vehicles.vehicleRegistrationNumber}";
        var savedDocTask = await _fileService.SaveFileAsync(vehicles.insuranceDocument, allowedExtensions, insuranceDocumentsfolderName);
        convertedvehicles.insuranceDocument = $"/Uploads/{insuranceDocumentsfolderName}/{savedDocTask}";

        string PUCcertificatesfolderName = $"PUCcertificates/{vehicles.vehicleRegistrationNumber}";
        var savedPucTask = await _fileService.SaveFileAsync(vehicles.PUCcertificates, allowedExtensions, PUCcertificatesfolderName);
        convertedvehicles.PUCcertificates = $"/Uploads/{PUCcertificatesfolderName}/{savedPucTask}";

        string fitnesscertificatefolderName = $"fitnesscertificate/{vehicles.vehicleRegistrationNumber}";
        var savedfitnessTask = await _fileService.SaveFileAsync(vehicles.fitnesscertificate, allowedExtensions, fitnesscertificatefolderName);
        convertedvehicles.fitnesscertificate = $"/Uploads/{fitnesscertificatefolderName}/{savedfitnessTask}";
                if (vehicles.BusImageFile != null)
                {
                    if (vehicles.BusImageFile.Length > 2 * 1024 * 1024)
                        return BadRequest(new { message = "Voter ID size should not exceed 2 MB." });

                    string[] allowedFileExtensions = { ".jpeg", ".jpg", ".png" };
                    string folderName = $"Bus_image/{vehicles.vehicleRegistrationNumber}";
                    string createdImageName = await _fileService.SaveFileAsync(vehicles.BusImageFile, allowedFileExtensions, folderName);

                    if (createdImageName == null)
                        return BadRequest(new { message = $"Only {string.Join(", ", allowedFileExtensions)} are allowed for Bus Image." });

                    convertedvehicles.BusImageName = $"/Uploads/{folderName}/{createdImageName}";
                }



                // Save vehicle and optionally assign fleet
                var newvehicle = await _vehiclesInterface.CreatevehiclesAsync(convertedvehicles, vehicles.DriverId, vehicles.CaretakerId);

        if (newvehicle == null)
            return NotFound("Please check the fields are valid");

                var assignFleet = await _context.AssignFleet
    .Include(af => af.Driver)
    .Include(af => af.Caretaker)
    .FirstOrDefaultAsync(af => af.BusId == newvehicle.Id);

                // Return the vehicle response including driver and caretaker info
                return Ok(newvehicle.TOGetvehiclesDTO(assignFleet));
    }
    catch (KeyNotFoundException ex)
    {
        return NotFound(new { Message = ex.Message });
    }
    catch (Exception ex)
    {
        return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
    }
}
 // Helper method to check if the file extension is valid
        private bool IsValidFileExtension(string fileName, string[] allowedExtensions)
        {
            var extension = Path.GetExtension(fileName).ToLowerInvariant();
            return allowedExtensions.Contains(extension);
        }
        [HttpGet("list-of-vehicles/{schoolId}")]
        public async Task<IActionResult> GetAllVehicles([FromRoute] int schoolId)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            var vehicle = await _vehiclesInterface.GetAllVehiclesAsync(schoolId);

            var vehicleDto = vehicle.Select(s => s.ToviewvehiclesDTO()).ToList();


            return Ok(vehicleDto);
        }
        [HttpGet("get-vehicle/{vehicleId:int}")]
        public async Task<IActionResult> GetStudents([FromRoute] int vehicleId)
        {

            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var vehicle = await _vehiclesInterface.GetVehicleByIdAsync(vehicleId);
            if (vehicle == null)
            {
                return NotFound(new { message = "No data found" });
            }

            var assignFleet = await _context.AssignFleet
    .Include(af => af.Driver)
    .Include(af => af.Caretaker)
    .FirstOrDefaultAsync(af => af.BusId == vehicle.Id);


            var vehicleDTO = vehicle.TOGetvehiclesDTO(assignFleet);

            return Ok(vehicleDTO);
        }
        [HttpGet("get-all-vehiclesbystatus/{schoolId:int}")]
        public async Task<IActionResult> Getvehiclesstatus([FromRoute] int schoolId)
        {
            var bus = await _vehiclesInterface.GetAllvehiclesbystatus(schoolId); if (bus == null) return BadRequest(new { message = "Caretaker details not found." });


            var busDTO = bus.Select(c => c.TOGetvehiclesstatusDTO());

            return Ok(busDTO);
        }

        [HttpDelete("delete-vehicle/{vehicleId}")]
        public async Task<IActionResult> DeleteStudent([FromRoute] int vehicleId)
        {

            var removedvehicle = await _vehiclesInterface.DeleteVehicleAsync(vehicleId);
            if (removedvehicle == null) return BadRequest(new { message = "No data found" });
            return Ok(new { message = "data deleted" });
        }
        [HttpPut("update-vehicles/{vehicleId:int}")]
        public async Task<IActionResult> UpdateVehicle([FromRoute] int vehicleId, [FromForm] UpdatevehicleDTO updateDto)
        {
            try
            {
              
                // Check if any document is larger than 5 MB
                if ((updateDto.vehicleRegistrationDoc != null && updateDto.vehicleRegistrationDoc.Length > 5 * 1024 * 1024) ||
                    (updateDto.insuranceDocument != null && updateDto.insuranceDocument.Length > 5 * 1024 * 1024) ||
                    (updateDto.PUCcertificates != null && updateDto.PUCcertificates.Length > 5 * 1024 * 1024) ||
                    (updateDto.fitnesscertificate != null && updateDto.fitnesscertificate.Length > 5 * 1024 * 1024))
                {
                    return StatusCode(StatusCodes.Status400BadRequest, new { message = "File size should not exceed 5 MB" });
                }

                // Validate file extensions
                string[] allowedExtensions = { ".pdf", ".doc", ".docx", ".png", ".jpg", ".jpeg" };
               
                //if (Request.Form.Files.Count <= 0) return BadRequest("File Not Found");
                var vehicleModel = updateDto.ToUpatevehicleDTO();





                // Validate file extensions only if the file is provided
                if (updateDto.vehicleRegistrationDoc != null && !IsValidFileExtension(updateDto.vehicleRegistrationDoc.FileName, allowedExtensions))
                {
                    return BadRequest(new { message = "Invalid file type for vehicle registration document." });
                }

                if (updateDto.insuranceDocument != null && !IsValidFileExtension(updateDto.insuranceDocument.FileName, allowedExtensions))
                {
                    return BadRequest(new { message = "Invalid file type for insurance document." });
                }

                if (updateDto.PUCcertificates != null && !IsValidFileExtension(updateDto.PUCcertificates.FileName, allowedExtensions))
                {
                    return BadRequest(new { message = "Invalid file type for PUC certificate." });
                }

                if (updateDto.fitnesscertificate != null && !IsValidFileExtension(updateDto.fitnesscertificate.FileName, allowedExtensions))
                {
                    return BadRequest(new { message = "Invalid file type for fitness certificate." });
                }

                // Save files only if provided
                if (updateDto.vehicleRegistrationDoc != null)
                {
                    string vehicleRegistrationDocfolderName = $"RegistrationDocuments/{updateDto.vehicleRegistrationNumber}";
                    var savedRegTask = await _fileService.SaveFileAsync(updateDto.vehicleRegistrationDoc, allowedExtensions, vehicleRegistrationDocfolderName);
                    vehicleModel.vehicleRegistrationDoc = $"/Uploads/{vehicleRegistrationDocfolderName}/{savedRegTask}";
                }

                if (updateDto.insuranceDocument != null)
                {
                    string insuranceDocumentsfolderName = $"insuranceDocuments/{updateDto.vehicleRegistrationNumber}";
                    var savedDocTask = await _fileService.SaveFileAsync(updateDto.insuranceDocument, allowedExtensions, insuranceDocumentsfolderName);
                    vehicleModel.insuranceDocument = $"/Uploads/{insuranceDocumentsfolderName}/{savedDocTask}";
                }

                if (updateDto.PUCcertificates != null)
                {
                    string PUCcertificatesfolderName = $"PUCcertificates/{updateDto.vehicleRegistrationNumber}";
                    var savedPucTask = await _fileService.SaveFileAsync(updateDto.PUCcertificates, allowedExtensions, PUCcertificatesfolderName);
                    vehicleModel.PUCcertificates = $"/Uploads/{PUCcertificatesfolderName}/{savedPucTask}";
                }

                if (updateDto.fitnesscertificate != null)
                {
                    string fitnesscertificatefolderName = $"fitnesscertificate/{updateDto.vehicleRegistrationNumber}";
                    var savedfitTask = await _fileService.SaveFileAsync(updateDto.fitnesscertificate, allowedExtensions, fitnesscertificatefolderName);
                    vehicleModel.fitnesscertificate = $"/Uploads/{fitnesscertificatefolderName}/{savedfitTask}";
                }

                // Process Bus Image only if provided
                if (updateDto.BusImageFile != null)
                {
                    if (updateDto.BusImageFile.Length > 2 * 1024 * 1024)
                        return BadRequest(new { message = "Bus image size should not exceed 2 MB." });

                    string[] allowedFileExtensions = { ".jpeg", ".jpg", ".png" };
                    string folderName = $"Bus_image/{updateDto.vehicleRegistrationNumber}";
                    string createdImageName = await _fileService.SaveFileAsync(updateDto.BusImageFile, allowedFileExtensions, folderName);

                    if (createdImageName == null)
                        return BadRequest(new { message = $"Only {string.Join(", ", allowedFileExtensions)} are allowed for Bus Image." });

                    vehicleModel.BusImageName = $"/Uploads/{folderName}/{createdImageName}";
                }

                var vehicles = await _vehiclesInterface.UpdateVehicleAsync(vehicleId, vehicleModel, updateDto.DriverId, updateDto.CaretakerId);
                if (vehicles is null) return NotFound(new { message = "No data found" });
                var assignFleet = await _context.AssignFleet
    .Include(af => af.Caretaker)
    .Include(af => af.Driver)
    .FirstOrDefaultAsync(af => af.BusId == vehicles.Id);

                // Return the vehicle response including driver and caretaker info
                return Ok(vehicles.TOGetvehiclesDTO(assignFleet));
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { Message = ex.Message });
            }
        }
        [HttpGet("document-status/{vehicleId}")]
        public async Task<IActionResult> GetVehicleDocumentStatus(int vehicleId)
        {
            var result = await _vehiclesInterface.GetVehicleDocumentStatusAsync(vehicleId);

            if (result == null)
                return NotFound(new { message = "Vehicle not found" });

            return Ok(result);
        }
        [HttpGet("search")]
        public async Task<IActionResult> SearchVehicles([FromQuery] string? vehicleCode, [FromQuery] int? seatCapacity)
        {
            var result = await _vehiclesInterface.SearchVehiclesAsync(vehicleCode, seatCapacity);

            if (!result.Any())
                return NotFound(new { message = "No vehicles found matching the criteria" });

            return Ok(result);
        }

        ////[HttpGet("search-vehicles")]
        //public async Task<IActionResult> SearchVehiclesOnCriteria([FromQuery] VehicleSearchDTO searchDTO)
        //{
        //    // Start by filtering with SchoolId (mandatory)
        //    var query = _context.vehicles
        //        .Where(v => v.schoolId == searchDTO.SchoolId)
        //        .AsQueryable();
        //}
        //[HttpGet("search-vehicles")]
        //public async Task<IActionResult> SearchVehicles([FromQuery] VehicleSearchDTO searchDTO)
        //{
        //    // Start by filtering with SchoolId (mandatory)
        //    var query = _context.vehicles
        //        .Where(v => v.schoolId == searchDTO.SchoolId)
        //        .AsQueryable();


        //    // Apply other optional filters
        //    if (!string.IsNullOrEmpty(searchDTO.VehicleNumber))
        //        query = query.Where(v => v.vehicleNumber.Contains(searchDTO.VehicleNumber));

        //    if (searchDTO.Type.HasValue) // Change to enum check
        //        query = query.Where(v => v.type == searchDTO.Type.Value);
        //    if (!string.IsNullOrEmpty(searchDTO.RegistrationNumber))
        //        query = query.Where(v => v.registrationNumber.Contains(searchDTO.RegistrationNumber));


        //    if (searchDTO.VehicleModel.HasValu) // Change to enum check
        //        query = query.Where(v => v.VehicleModel == searchDTO.VehicleModel.Value);
        //    if (searchDTO.ManufactureDate.HasValue)
        //        query = query.Where(v => v.manufacturedate == searchDTO.ManufactureDate.Value);
        //    // Get all the filtered results
        //    var filteredVehicles = await query.ToListAsync();


        //    //Check if no teachers were found
        //    if (!filteredVehicles.Any())
        //    {
        //        return NotFound("No vehicles found matching the provided criteria.");
        //    }

        //    //  Map the result to DTOs
        //    var vehicles = filteredVehicles.Select(t => t.ToviewvehiclesDTO()).ToList();


        //    return Ok(vehicles);

        //    // Check if no teachers were found
        //    if (!filteredVehicles.Any())
        //    {
        //        return NotFound("No teachers found matching the provided criteria.");
        //    }

        //    // Map the result to DTOs
        //    var vehicleDTOs = filteredVehicles.Select(t => t.ToviewvehiclesDTO()).ToList();


        //    return Ok(vehicleDTOs);


        //}

        [HttpGet("export-vehicles/{schoolId}")]
        public async Task<IActionResult> ExportVehiclesToExcel(int schoolId)
        {
            var vehicles = await _vehiclesInterface.GetAllVehiclesAsync(schoolId);
            var vehicleDtos = vehicles.Select(s => s.ToviewvehiclesDTO()).ToList();

            using (var workbook = new XLWorkbook())
            {
                var worksheet = workbook.Worksheets.Add("Vehicles");

                // Adding headers
                worksheet.Cell(1, 1).Value = "ID";
                //worksheet.Cell(1, 2).Value = "School ID";
                worksheet.Cell(1, 2).Value = "Vehicle Number";
                worksheet.Cell(1, 3).Value = "Type";
                worksheet.Cell(1, 4).Value = "Registration Number";
                worksheet.Cell(1, 5).Value = "Model";
                worksheet.Cell(1, 6).Value = "Manufacture Date";
                worksheet.Cell(1, 7).Value = "Seat Capacity";

                // Populating data
                for (int i = 0; i < vehicleDtos.Count; i++)
                {
                    var row = i + 2;
                    var vehicle = vehicleDtos[i];
                    worksheet.Cell(row, 1).Value = vehicle.Id;
                    //worksheet.Cell(row, 2).Value = vehicle.schoolId;
                    worksheet.Cell(row, 2).Value = vehicle.vehicleCode;
                    worksheet.Cell(row, 3).Value = vehicle.type.ToString();
                    //worksheet.Cell(row, 4).Value = vehicle.registrationNumber;
                    worksheet.Cell(row, 5).Value = vehicle.VehicleModel;

                    // Convert DateOnly to DateTime and set format for date
                    worksheet.Cell(row, 6).Value = vehicle.VehicleMake;
                    worksheet.Cell(row, 6).Style.DateFormat.Format = "yyyy-MM-dd"; // Optional: Set date format if needed
                    worksheet.Cell(row, 7).Value = vehicle.seatcapacity;
                }

                // Adjust column widths to fit content
                worksheet.Columns().AdjustToContents();

                // Save to a stream and return as a file
                using (var stream = new MemoryStream())
                {
                    workbook.SaveAs(stream);
                    var content = stream.ToArray();
                    return File(content, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "Vehicles.xlsx");
                }
            }
        }

        public class NotFoundException : Exception
        {
            public NotFoundException(string message) : base(message)
            {
            }
        }

        [HttpGet("vehicle-by-student/{studentId}")]
        public async Task<IActionResult> GetVehicleDetailsByStudentId(int studentId)
        {
            try
            {
                var vehicleDetails = await _vehiclesInterface.GetVehicleDetailsByStudentIdAsync(studentId);
                return Ok(vehicleDetails);
            }
            catch (NotFoundException ex)
            {
                return NotFound(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving vehicle details for student {StudentId}", studentId);
                return StatusCode(500, new { message = "The student currently does not have a bus subscription" });
            }
        }

        [HttpGet("get-vehicle-by-student/{studentId:int}")]
        public async Task<IActionResult> GetVehicleByStudent(int studentId)
        {
            var studentTransportAllocation = await _context.StudentTransportAllocations
                .Where(sta => sta.StudentId == studentId)
                .Include(sta => sta.BusRoutes)
                .ThenInclude(br => br.VehicleManagement)
                .FirstOrDefaultAsync();

            if (studentTransportAllocation == null || studentTransportAllocation.BusRoutes == null)
            {
                return NotFound(new { message = "No transport allocation found for this student." });
            }

            var vehicle = studentTransportAllocation.BusRoutes.VehicleManagement;
            if (vehicle == null)
            {
                return NotFound(new { message = "Vehicle details not found." });
            }

            return Ok(new
            {
                VehicleId = vehicle.Id,
                
            });
        }


    }
}
