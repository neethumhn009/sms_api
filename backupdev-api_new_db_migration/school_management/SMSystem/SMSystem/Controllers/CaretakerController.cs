using Microsoft.AspNetCore.Mvc;
using Microsoft.DotNet.Scaffolding.Shared.Messaging;
using Microsoft.EntityFrameworkCore;
using SMSystem.Entity.DatabaseContext;

using SMSystem.Entity.ModelDTO.caretakerdto;
using SMSystem.Entity.ModelDTO.ClassDTO;
using SMSystem.Entity.Models;
using SMSystem.Entity.Models.Shared;
using SMSystem.Entity.Security;
using SMSystem.Services.Interfaces;
using SMSystem.Services.Mappers;
using SMSystem.Services.Service.FileServices;

namespace SMSystem.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CaretakerController : ControllerBase
    {
        private readonly ApplicationDbContext _context;
        private readonly CaretakerInterface _caretakerInterface;
        private readonly IFileService _fileService;
        public CaretakerController(ApplicationDbContext context, CaretakerInterface caretakerInterface, IFileService fileService)
        {
            _context = context;
            _caretakerInterface = caretakerInterface;
            _fileService = fileService;

        }

        [HttpPost("create-caretaker")]
        public async Task<IActionResult> CreateCaretaker([FromForm] Createcaretaker createDto)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            try
            {
                if (createDto == null)
                    return BadRequest(new { message = "Invalid data submitted." });

                var caretakerModel = createDto.Tocreatecaretaker();

                // Profile Image Validation
                if (createDto.ProfileImageFile != null)
                {
                    if (createDto.ProfileImageFile.Length > 2 * 1024 * 1024)
                        return BadRequest(new { message = "Profile image size should not exceed 2 MB." });

                    string[] allowedFileExtensions = { ".jpg", ".jpeg", ".png" };
                    string folderName = $"profile/{createDto.Name}";
                    string createdImageName = await _fileService.SaveFileAsync(createDto.ProfileImageFile, allowedFileExtensions, folderName);

                    if (createdImageName == null)
                        return BadRequest(new { message = $"Only {string.Join(", ", allowedFileExtensions)} are allowed for profile image." });

                    caretakerModel.ProfileImageName = $"/Uploads/{folderName}/{createdImageName}";
                }

                // Voter ID Card Validation
                //if (createDto.VoterIdCard != null)
                //{
                //    if (createDto.VoterIdCard.Length > 2 * 1024 * 1024)
                //        return BadRequest(new { message = "Voter ID size should not exceed 2 MB." });

                //    string[] allowedFileExtensions = { ".jpeg", ".pdf", ".jpg", ".png" };
                //    string folderName = $"VoterId_Card/{createDto.Name + createDto.LastName}";
                //    string createdImageName = await _fileService.SaveFileAsync(createDto.VoterIdCard, allowedFileExtensions, folderName);

                //    if (createdImageName == null)
                //        return BadRequest(new { message = $"Only {string.Join(", ", allowedFileExtensions)} are allowed for Voter ID." });

                //    caretakerModel.VoterIdCard = $"/Uploads/{folderName}/{createdImageName}";
                //}

                caretakerModel.Status = createDto.Status; // Map the status

                // Start a transaction
                using (var transaction = await _context.Database.BeginTransactionAsync())
                {
                    try
                    {
                        // Create the caretaker record
                        await _caretakerInterface.Createcaretakerforvehicles(caretakerModel);
                        // Validate if the busId is provided
                        if (createDto.busId.HasValue)

                        {
                            if (caretakerModel.Status != UserStatus.Active) // Ensure only active caretakers get assigned a bus
                            {
                                return BadRequest(new { message = "Cannot assign a bus to the caretaker since they are inactive." });
                            }

                            // Check if the busId is already in the AssignFleet table
                            var assignFleetEntry = await _context.AssignFleet
                                .FirstOrDefaultAsync(af => af.BusId == createDto.busId.Value);

                            if (assignFleetEntry != null)
                            {
                                // If the bus is assigned but no caretakerId is set, assign the new caretakerId
                                if (assignFleetEntry.CaretakerId == null)
                                {
                                    assignFleetEntry.CaretakerId = caretakerModel.Id;
                                    _context.AssignFleet.Update(assignFleetEntry);
                                }
                                else
                                {
                                    return BadRequest(new { message = "This bus is already assigned to another caretaker." });
                                }
                            }
                            else
                            {
                                // If no entry exists for the busId, create a new AssignFleet entry
                                var assignFleet = new AssignFleet
                                {
                                    BusId = createDto.busId.Value, // Link the busId to the caretaker
                                    CaretakerId = caretakerModel.Id // Link the caretakerId to the new caretaker
                                };

                                // Save the new AssignFleet entry
                                await _context.AssignFleet.AddAsync(assignFleet);
                            }
                        }

                        // Commit the transaction if everything is successful
                        await _context.SaveChangesAsync();
                        await transaction.CommitAsync();
                    }
                    catch (Exception ex)
                    {
                        await transaction.RollbackAsync();
                        return BadRequest(new { message = "An error occurred while saving the caretaker and bus assignment.", error = ex.Message });
                    }

                }

                return Ok(caretakerModel.ToGetcaretakerdto());
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { message = ex.Message });
            }
        }
        [HttpGet("get-all-caretaker/{schoolId:int}")]
        public async Task<IActionResult> GetClasses([FromRoute] int schoolId)
        {
            var care = await _caretakerInterface.GetCaretakersBySchoolIdAsync(schoolId);
            if (care == null) return BadRequest(new { message = "Caretaker details not found." });
            var careDTO = care.Select(c => c.ToGetcaretakerdto());

            return Ok(careDTO);
        }
        [HttpGet("get-all-caretakerbystatus/{schoolId:int}")]
        public async Task<IActionResult> GetCaretakers([FromRoute] int schoolId)
        {
            var care = await _caretakerInterface.GetCaretakersbyStatusSchoolId(schoolId); if (care == null) return BadRequest(new { message = "Caretaker details not found." });


            var careDTO = care.Select(c => c.ToGetstatuscaretakerdto());

            return Ok(careDTO);
        }
        //[HttpGet("get-availablecaretakers/{busId}")]
        //public async Task<IActionResult> GetCaretakersByBus(int busId)
        //{
        //    var assignedFleet = await _context.AssignFleet
        //        .Include(a => a.Caretaker)
        //        .Include(a => a.Driver)
        //        .FirstOrDefaultAsync(a => a.BusId == busId);

        //    var unassignedCaretakers = await _context.Caretaker
        //        .Where(c => c.Status == "Active" && !_context.AssignFleet.Any(a => a.CaretakerId == c.Id))
        //        .Select(c => new Caretakerresponse
        //        {
        //            Id = c.Id,
        //            Name = $"{c.Name} {c.MiddelName ?? ""} {c.LastName ?? ""}".Trim(),
        //            Status = c.Status,
        //            AssignedDetails = null // No assigned details for unassigned caretakers
        //        })
        //        .ToListAsync();

        //    // Ensure assigned caretaker is added even if there is no driver
        //    if (assignedFleet != null && assignedFleet.Caretaker != null)
        //    {
        //        var assignedCaretaker = new Caretakerresponse
        //        {
        //            Id = assignedFleet.Caretaker.Id,
        //            Name = $"{assignedFleet.Caretaker.Name} {assignedFleet.Caretaker.MiddelName ?? ""} {assignedFleet.Caretaker.LastName ?? ""}".Trim(),
        //            Status = assignedFleet.Caretaker.Status,
        //            AssignedDetails = new AssignedDetailsResponse
        //            {
        //                BusId = assignedFleet.BusId,
        //                CaretakerName = $"{assignedFleet.Caretaker.Name} {assignedFleet.Caretaker.MiddelName ?? ""} {assignedFleet.Caretaker.LastName ?? ""}".Trim(),
        //                DriverName = assignedFleet.Driver != null
        //                    ? $"{assignedFleet.Driver.FirstName} {assignedFleet.Driver.MiddleName ?? ""} {assignedFleet.Driver.LastName ?? ""}".Trim()
        //                    : "Unknown"
        //            }
        //        };

        //        unassignedCaretakers.Insert(0, assignedCaretaker);
        //    }

        //    return Ok(unassignedCaretakers);
        //}
        //[HttpGet("Getcaretaker-by-id/{Id}")]
        //public async Task<IActionResult> Getcaretakersbyid([FromRoute] string Id)
        //{
        //    var care = await _caretakerInterface.GetcaretakerbyId(Id);
        //    if (care == null) return BadRequest(new { Message = "Caretaker not found" });
        //    // Map manually since ToGetcaretakerdto is not available for Caretaker
        //    var careDTO = new
        //    {
        //        caretakerId = care.Id,
        //        Name = care.FirstName,
        //        MiddelName = care.MiddleName,
        //        LastName = care.LastName,
        //        dob = care.DOB,
        //        Gender = care.Gender,
        //        Address = care.Address,
        //        //VoteIdNumber = care.VoteIdNumber,
        //        Contact = care.PhoneNumber,
        //        ProfileImage = care.ProfileImageName,
        //        VoterIdCard = care.GetType().GetProperty("VoterIdCard") != null ? care.GetType().GetProperty("VoterIdCard")?.GetValue(care) : null,
        //        Status = care.Status
        //    };
        //    return Ok(careDTO);
        //}

        [HttpGet("Getcaretaker-by-id/{Id}")]
        public async Task<IActionResult> GetCaretakerById([FromRoute] string Id)
        {
            var caretaker = await _caretakerInterface.GetcaretakerbyId(Id);
            if (caretaker == null)
                return BadRequest(new { Message = "Caretaker not found" });

            // Get assigned bus (if any)
            var assignedFleet = caretaker.CaretakerAssignFleets?.FirstOrDefault();
            var bus = assignedFleet?.Bus;

            // Prepare bus details section
            var busDetails = bus != null ? new
            {
                busId = bus.Id,
                busNumber = bus.vehicleNumber,
                assignFleetId = assignedFleet.AssignFleetId,
                busImage = bus.BusImageName,
                driverId = assignedFleet.DriverId,
                driverName = assignedFleet.Driver != null
                    ? $"{assignedFleet.Driver.FirstName} {assignedFleet.Driver.LastName}".Trim()
                    : "",
                driverImage = assignedFleet.Driver?.ProfileImageName,
                caretakerPhoneNumber = caretaker.PhoneNumber,
                routes = bus.BusRoutes?.Select(r => new
                {
                    routeId = r.RouteId,
                    routeName = r.RouteName,
                    //startLocation = r.StartLocation,
                    //endLocation = r.EndLocation
                })
            } : null;

            // Build caretaker DTO response
            var caretakerDto = new
            {
                caretakerId = caretaker.Id,
                EmployeeId = caretaker.StaffId,
                //caretakerCode = caretaker.EmployeeCode,
                firstName = caretaker.FirstName,
                middelName = caretaker.MiddleName,
                lastName = caretaker.LastName,
                gender = caretaker.Gender,
                licenseNumber = caretaker.LicenseNumber,
                licenseExpireDate = caretaker.LicenseExpireDate,
                email = caretaker.Email,
                //experience = caretaker.Experience,
                dateOfBirth = caretaker.DOB,
                profileImageName = caretaker.ProfileImageName,
                licenseDocuments = caretaker.LicenseNumber,
                //idCard = caretaker.IdCard,
                address = caretaker.Address,
                mobile = caretaker.PhoneNumber,
                status = caretaker.Status,
                schoolId = caretaker.SchoolId,
                busDetails = busDetails
            };

            return Ok(caretakerDto);
        }


        [HttpPut("update-caretaker/{Id:int}")]
        public async Task<IActionResult> UpdateCaretaker([FromRoute] string Id, [FromForm] Createcaretaker _care)
        {
            using var transaction = await _context.Database.BeginTransactionAsync();

            try
            {
                var caretakerModel = _care.Tocreatecaretaker();
                caretakerModel.Status = _care.Status;

                // 🟢 Handle Profile Image Upload
                if (_care.ProfileImageFile != null && Request.Form.Files.Count > 0)
                {
                    if (_care.ProfileImageFile.Length > 2 * 1024 * 1024)
                        return BadRequest(new { message = "Profile image size should not exceed 2 MB" });

                    string[] allowedFileExtensions = [".jpg", ".jpeg", ".png"];
                    string folderName = $"profile/{_care.Name}";
                    string createdImageName = await _fileService.SaveFileAsync(_care.ProfileImageFile, allowedFileExtensions, folderName);
                    caretakerModel.ProfileImageName = $"/Uploads/{folderName}/{createdImageName}";
                }

                // 🟢 Handle Voter ID Upload
                if (_care.VoterIdCard != null && Request.Form.Files.Count > 0)
                {
                    if (_care.VoterIdCard.Length > 2 * 1024 * 1024)
                        return BadRequest(new { message = "Voter ID size should not exceed 2 MB" });

                    string[] allowedFileExtensions = [".pdf", ".jpg", ".png"];
                    string folderName = $"VoterId_Card/{_care.Name + _care.LastName}";
                    string createdImageName = await _fileService.SaveFileAsync(_care.VoterIdCard, allowedFileExtensions, folderName);
                    // Only set if property exists
                    var voterIdCardProp = caretakerModel.GetType().GetProperty("VoterIdCard");
                    if (voterIdCardProp != null && createdImageName != null)
                        voterIdCardProp.SetValue(caretakerModel, $"/Uploads/{folderName}/{createdImageName}");

                    if (createdImageName == null)
                        return BadRequest(new { message = $"Only {string.Join(", ", allowedFileExtensions)} are allowed for Voter ID" });
                }

                // 🟢 Check if busId is provided
                if (_care.busId.HasValue)
                {
                    if (_care.Status == UserStatus.Inactive && _care.busId.HasValue)
                    {
                        return BadRequest(new { message = "Cannot assign a bus to an inactive caretaker." });
                    }
                    // Check if bus exists
                    var busExists = await _context.vehicles.AnyAsync(v => v.Id == _care.busId.Value);
                    if (!busExists)
                        return BadRequest(new { message = "Invalid bus ID. The bus does not exist." });

                    //Check if the bus already has another caretaker assigned
                    var existingBusAssignment = await _context.AssignFleet
                        .FirstOrDefaultAsync(af => af.BusId == _care.busId.Value);

                    if (existingBusAssignment != null)
                    {
                            // CaretakerId is string, so check for not null/empty and not equal to the current caretakerId
                        if (!string.IsNullOrEmpty(existingBusAssignment.CaretakerId) && existingBusAssignment.CaretakerId != _care.caretakerId)
                        {
                            return BadRequest(new { message = "This bus is already assigned to another caretaker. Choose a different bus." });
                        }

                        if (!string.IsNullOrEmpty(existingBusAssignment.DriverId))
                        {
                            // If bus already has a driver, just update the caretaker
                            existingBusAssignment.CaretakerId = _care.caretakerId;
                            _context.AssignFleet.Update(existingBusAssignment);
                        }
                        else
                        {
                            // If bus has no driver, allow replacing caretaker
                            existingBusAssignment.CaretakerId = _care.caretakerId;
                            _context.AssignFleet.Update(existingBusAssignment);
                        }
                    }
                    else
                    {
                        // No previous assignment, create a new entry
                        var newAssignFleet = new AssignFleet
                        {
                            BusId = _care.busId.Value,
                            CaretakerId = _care.caretakerId
                        };
                        await _context.AssignFleet.AddAsync(newAssignFleet);
                    }

                    // If the caretaker was previously assigned to another bus, remove the old assignment
                    var previousAssignment = await _context.AssignFleet
                        .FirstOrDefaultAsync(af => af.CaretakerId == _care.caretakerId && af.BusId != _care.busId.Value);

                    if (previousAssignment != null)
                    {
                        if (!string.IsNullOrEmpty(previousAssignment.DriverId))
                        {
                            // If previous assignment had a driver, only unassign caretaker
                            previousAssignment.CaretakerId = null;
                            _context.AssignFleet.Update(previousAssignment);
                        }
                        else
                        {
                            // If no driver, remove the row
                            _context.AssignFleet.Remove(previousAssignment);
                        }
                    }
                }
                else
                {
                    // If busId is null, update assignment without removing row if DriverId exists
                    var existingAssignment = await _context.AssignFleet
                        .FirstOrDefaultAsync(af => af.CaretakerId == _care.caretakerId);

                    if (existingAssignment != null)
                    {
                        if (!string.IsNullOrEmpty(existingAssignment.DriverId))
                        {
                            // Only unassign caretaker without deleting the row
                            existingAssignment.CaretakerId = null;
                            _context.AssignFleet.Update(existingAssignment);
                        }
                        else
                        {
                            // Remove row only if no DriverId exists
                            _context.AssignFleet.Remove(existingAssignment);
                        }
                    }
                }
                // 🟢 Update Caretaker
                var result = await _caretakerInterface.UpdatecaretakerbyIdAsync(Id, caretakerModel);
                if (result == null)
                {
                    await transaction.RollbackAsync();
                    return BadRequest(new { message = "Caretaker update failed, try again." });
                }

                await _context.SaveChangesAsync();
                await transaction.CommitAsync();

                // 🟢 Fetch updated bus details after caretaker update
                var busDetails = await _context.AssignFleet
                    .Where(af => af.CaretakerId == result.Id)
                    .Select(af => new
                    {
                        assignFleetId = af.AssignFleetId, // Fetch AssignFleetId
                        busId = af.BusId
                    })
                    .FirstOrDefaultAsync();

                // 🟢 Response with updated details
                var response = new
                {
                    //Id = result.Id,
                    caretakerId = result.Id,
                    Name = result.FirstName,
                    MiddelName = result.MiddleName,
                    LastName = result.LastName,
                    dob = result.DOB,
                    Gender = result.Gender,
                    Address = result.Address,
                    //VoteIdNumber = result.VoteIdNumber,
                    //Contact = result.Contact,
                    ProfileImage = result.ProfileImageName,
                    VoterIdCard = result.GetType().GetProperty("VoterIdCard") != null ? result.GetType().GetProperty("VoterIdCard")?.GetValue(result) : null,
                    Status = result.Status,
                    busId = busDetails
                };

                return Ok(response);
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                return StatusCode(StatusCodes.Status500InternalServerError, new { message = ex.Message });
            }
        }
        [HttpDelete("delete-caretaker/{id:int}")]
        public async Task<IActionResult> DeleteCaretaker(string id)
        {
            try
            {
                var care = await _caretakerInterface.DeleteCaretakerAsync(id);
                if (care is null) return NotFound(new { message = "No Data Found" });
                return Ok(new { message = "Caretaker Deleted" });
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status400BadRequest, new { message = ex.Message });
            }
        }


    }
}