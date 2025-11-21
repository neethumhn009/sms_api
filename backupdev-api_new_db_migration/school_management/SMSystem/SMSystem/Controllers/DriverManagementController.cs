using DocumentFormat.OpenXml.Office2010.Excel;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NuGet.DependencyResolver;
using NuGet.Protocol.Core.Types;
using SMSystem.Entity.DatabaseContext;
using SMSystem.Entity.ModelDTO.BusRouteDTO;
using SMSystem.Entity.ModelDTO.caretakerdto;
using SMSystem.Entity.ModelDTO.DriverManagementDTO;
using SMSystem.Entity.ModelDTO.LiveTrackingDTO;
using SMSystem.Entity.Models;
using SMSystem.Entity.Models.Shared;
using SMSystem.Entity.Models.TransportationModels;
using SMSystem.Entity.Security;
using SMSystem.Services.Interfaces;
using SMSystem.Services.Mappers;
using SMSystem.Services.Service.FileServices;
using SMSystem.Services.Service.pushnotificationservices;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace SMSystem.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DriverManagementController : ControllerBase
    {
        private readonly DriverManagementInterface _driverService;
        private readonly IFileService _fileService;
        private readonly ApplicationDbContext _context;
        private readonly PushNotificationService _push;
        private readonly NotificationService _notify;


        public DriverManagementController(DriverManagementInterface driverService, IFileService fileService, ApplicationDbContext context, PushNotificationService push, NotificationService notify)
        {
            _driverService = driverService;
            _fileService = fileService;
            _context = context;
            _push = push;
            _notify = notify;
        }

        // GET: api/DriverManagement/{schoolId}
        [HttpGet("get-all-Drivers-by/{schoolId}")]
        public async Task<ActionResult<IEnumerable<GetDriverManagementDTO>>> GetAllDrivers(int schoolId)
        {
            try
            {
                var drivers = await _driverService.GetAllAsync(schoolId);
                return drivers.Select(d => d.ToGetDriverManagementDTO()).ToList();
            }
            catch (Exception ex)
            {
                return NotFound(new { message = ex.Message });
            }

        }
        [HttpGet("get-all-driverbystatus/{schoolId:int}")]
        public async Task<IActionResult> GetCaretakers([FromRoute] int schoolId)
        {
            var care = await _driverService.GetdriversbyStatusSchoolId(schoolId); if (care == null) return BadRequest(new { message = "Caretaker details not found." });


            var careDTO = care.Select(c => c.ToGetDriverstatusManagementDTO());

            return Ok(careDTO);
        }
        [HttpGet("get-availabledrivers/{busId}")]
        public async Task<IActionResult> GetCaretakersByBus(int busId)
        {
            var assignedFleet = await _context.AssignFleet
                .Include(a => a.Driver)
                .Include(a => a.Caretaker)
                .FirstOrDefaultAsync(a => a.BusId == busId);

            var unassignedDrivers = await _context.Users
                .Where(c => c.Status == UserStatus.Active && !_context.AssignFleet.Any(a => a.DriverId == c.Id))
                .Select(c => new Caretakerresponse
                {
                    Id = c.Id,
                    Name = $"{c.FirstName} {c.MiddleName ?? ""} {c.LastName ?? ""}".Trim(),
                    Status = c.Status,
                    AssignedDetails = null // No assigned details for unassigned drivers
                })
                .ToListAsync();

            // Ensure assigned driver is added even if there is no caretaker
            if (assignedFleet != null && assignedFleet.Caretaker != null)
            {
                var assignedDriver = new Caretakerresponse
                {
                    Id = assignedFleet.Caretaker.Id,
                    Name = $"{assignedFleet.Caretaker.FirstName} {assignedFleet.Caretaker.MiddleName ?? ""} {assignedFleet.Caretaker.LastName ?? ""}".Trim(),
                    Status = assignedFleet.Caretaker.Status,
                    AssignedDetails = new AssignedDetailsResponse
                    {
                        BusId = assignedFleet.BusId,
                        DriverName = $"{assignedFleet.Driver.FirstName} {assignedFleet.Driver.MiddleName ?? ""} {assignedFleet.Driver.LastName ?? ""}".Trim(),
                        CaretakerName = assignedFleet.Caretaker != null
                            ? $"{assignedFleet.Caretaker.FirstName} {assignedFleet.Caretaker.MiddleName ?? ""} {assignedFleet.Caretaker.LastName ?? ""}".Trim()
                            : "Unknown"
                    }
                };

                unassignedDrivers.Insert(0, assignedDriver);
            }

            return Ok(unassignedDrivers);
        }
        // GET: api/DriverManagement/{id}
        [HttpGet("get-driver-by/{id}")]
        public async Task<ActionResult<GetDriverManagementDTO>> GetDriverById(string id)
        {
            var driver = await _driverService.GetDriverManagementByIdAsync(id);
            if (driver == null) return NotFound();

            return driver.ToGetDriverManagementDTO();
        }

        [HttpPost("create-driver")]
        public async Task<IActionResult> CreateDriver([FromForm] CreateDriverManagementDTO driverDTO)
        {
            if (!ModelState.IsValid)
            {
                var errors = ModelState
                    .Where(ms => ms.Value.Errors.Count > 0)
                    .Select(ms => new
                    {
                        Field = ms.Key,
                        Errors = ms.Value.Errors.Select(e => e.ErrorMessage).ToArray()
                    })
                    .ToArray();

                return BadRequest(new { message = errors });
            }

            try
            {
                // Check for duplicate driver by DriverCode - Updated to use Users instead of DriverManagements
                var duplicateDriver = await _context.Users
                    .Where(u =>  u.SchoolId == driverDTO.SchoolId)
                    .AnyAsync();
                if (duplicateDriver)
                    return BadRequest(new { message = "Driver is already registered" });

                // Validate driver code format
                if (driverDTO.DriverCode.Contains(" ") || driverDTO.DriverCode.Length > 10 || 
                    Regex.IsMatch(driverDTO.DriverCode, @"^0+$") || !Regex.IsMatch(driverDTO.DriverCode, @"[1-9]"))
                {
                    return BadRequest(new { message = "Invalid Driver code" });
                }

                var driver = driverDTO.ToDriverManagement();

                // Handle profile photo file upload if provided
                if (driverDTO.ProfileImageFile != null && Request.Form.Files.Count > 0)
                {
                    string[] allowedFileExtensions = { ".jpg", ".jpeg", ".png" };
                    string folderName = $"profile/{driverDTO.FirstName}";
                    string createdImageName = await _fileService.SaveFileAsync(driverDTO.ProfileImageFile, allowedFileExtensions, folderName);
                    driver.ProfileImageName = $"/Uploads/{folderName}/{createdImageName}";
                }

                // Parse and set the UserStatus enum
                //if (Enum.TryParse<UserStatus>(driverDTO.Status, true, out var userStatus))
                //{
                //    driver.Status = userStatus;
                //}
                //else
                //{
                //    return BadRequest(new { message = "Invalid status value. Valid values are: Active, Inactive, Onboarding" });
                //}

                // **Check if driver is inactive but trying to assign a bus**
                if (driverDTO.busId.HasValue && driver.Status != UserStatus.Active)
                {
                    return BadRequest(new { message = "Cannot assign a bus to the driver since they are inactive." });
                }

                // **Declare createdDriver before the try block**
                Applicationuser createdDriver = null;
                string password = null;

                using (var transaction = await _context.Database.BeginTransactionAsync())
                {
                    try
                    {
                        (createdDriver, password) = await _driverService.CreateDriverManagementAsync(driver);

                        if (driverDTO.busId.HasValue)
                        {
                            if (driver.Status != UserStatus.Active) // Ensure only active drivers get assigned a bus
                            {
                                return BadRequest(new { message = "Cannot assign a bus to the driver since they are inactive." });
                            }
                            
                            var bus = await _context.vehicles.FindAsync(driverDTO.busId.Value);
                            if (bus == null)
                            {
                                return BadRequest(new { message = "Invalid bus ID. The bus does not exist." });
                            }

                            var existingAssignment = await _context.AssignFleet
                                .FirstOrDefaultAsync(af => af.BusId == driverDTO.busId.Value);

                            if (existingAssignment != null)
                            {
                                // If bus already has a driver, prevent override
                                if (!string.IsNullOrEmpty(existingAssignment.DriverId))
                                {
                                    return BadRequest(new { message = "This bus is already assigned to another driver." });
                                }

                                // If bus only has a caretaker, update existing row with the new DriverId
                                existingAssignment.DriverId = createdDriver.Id;
                                _context.AssignFleet.Update(existingAssignment);
                            }
                            else
                            {
                                // If no existing assignment, create a new one
                                var assignFleet = new AssignFleet
                                {
                                    BusId = driverDTO.busId.Value,
                                    DriverId = createdDriver.Id
                                };

                                await _context.AssignFleet.AddAsync(assignFleet);
                            }
                        }
                        await _context.SaveChangesAsync();
                        await transaction.CommitAsync();
                    }
                    catch (Exception)
                    {
                        // Rollback the transaction if there is any error
                        await transaction.RollbackAsync();
                        return BadRequest(new { message = "An error occurred while saving the driver and bus assignment." });
                    }
                }

                // **Check if createdDriver is null before accessing it**
                if (createdDriver == null)
                    return BadRequest(new { message = "Please check the fields are valid" });

                try
                {
                    var school = await _context.Schools.FindAsync(driver.SchoolId);
                    var result = await _driverService.SendWelcomeEmailAsync(createdDriver, school, password);

                    var emailLog = new EmailServiceLog
                    {
                        FromEmail = school.Email,
                        Role = "Driver",
                        ToEmail = createdDriver.Email,
                        Description = result.message,
                        IsFail = !result.success,
                        IsSent = result.success,
                        SendAt = DateTime.Now
                    };

                    _context.EmailServiceLogs.Add(emailLog);
                    await _context.SaveChangesAsync();
                }
                catch (Exception ex)
                {
                    var emailLog = new EmailServiceLog
                    {
                        FromEmail = createdDriver?.Email ?? "Unknown",
                        Role = "Driver",
                        ToEmail = createdDriver?.Email ?? "Unknown",
                        Description = $"Failed to log email: {ex.Message}",
                        IsFail = true,
                        IsSent = false,
                        SendAt = DateTime.Now
                    };

                    _context.EmailServiceLogs.Add(emailLog);
                    await _context.SaveChangesAsync();

                    Console.WriteLine($"Error logging driver email: {ex.Message}");
                }

                return Ok(createdDriver.ToGetDriverManagementDTO());
            }
            catch (Exception ex)
            {
                return NotFound(new { message = ex.Message });
            }
        }
        // PUT: api/DriverManagement/{id}
        [HttpPut("update-driver/{driverId:int}")]
        public async Task<IActionResult> UpdateDriver([FromRoute] string driverId, [FromForm] UpdateDriverDto driverDto)
        {
            if (!ModelState.IsValid)
            {
                // Return only the error messages
                var errors = ModelState
                    .Where(ms => ms.Value.Errors.Count > 0)
                    .Select(ms => new
                    {
                        Field = ms.Key,
                        Errors = ms.Value.Errors.Select(e => e.ErrorMessage).ToArray()
                    })
                    .ToArray(); // Materialize the collection into an array

                return BadRequest(new { message = errors });
            }
            using var transaction = await _context.Database.BeginTransactionAsync();

            try
            {

                var driverDtoModel = driverDto.ToUpdateDriverManagement();
                // Validations for driver code
                if (driverDto.DriverCode.Contains(" ") || driverDto.DriverCode.Length > 10 || Regex.IsMatch(driverDto.DriverCode, @"^0+$") || !Regex.IsMatch(driverDto.DriverCode, @"[1-9]"))
                {
                    return BadRequest(new { message = "Invalid Driver ID" });
                }


                var existingDriver = await _driverService.GetDriverManagementByIdAsync(driverId);
                if (existingDriver == null) return NotFound(new { message = "No data found" });

                // Handle profile photo file upload if provided
                if (driverDto.ProfileImageFile != null && Request.Form.Files.Count > 0)
                {
                    if (driverDto.ProfileImageFile.Length > 2 * 1024 * 1024)
                    {
                        return StatusCode(StatusCodes.Status400BadRequest, new { message = "File size should not exceed 2 MB" });
                    }

                    string[] allowedFileExtensions = { ".jpg", ".jpeg", ".png" };
                    string folderName = $"profile/{driverDto.FirstName}";
                    string createdImageName = await _fileService.SaveFileAsync(driverDto.ProfileImageFile, allowedFileExtensions, folderName);
                    existingDriver.ProfileImageName = $"/Uploads/{folderName}/{createdImageName}";
                    existingDriver.Status = driverDto.Status;
                }
                // Handle profile photo file upload if provided
                //if (driverDto.licenseDocuments != null && Request.Form.Files.Count > 0)
                //{
                //    if (driverDto.licenseDocuments.Length > 2 * 1024 * 1024)
                //    {
                //        return StatusCode(StatusCodes.Status400BadRequest, new { message = "License File size should not exceed 2 MB" });
                //    }

                //    string[] allowedFileExtensions = { ".jpg", ".jpeg", ".png", ".pdf" };
                //    string folderName = $"profile/{driverDto.FirstName}";
                //    string createdImageName = await _fileService.SaveFileAsync(driverDto.licenseDocuments, allowedFileExtensions, folderName);
                //    existingDriver.licenseDocuments = $"/Uploads/{folderName}/{createdImageName}";
                //}
                // Handle profile photo file upload if provided
                //if (driverDto.IdCard != null && Request.Form.Files.Count > 0)
                //{
                //    if (driverDto.IdCard.Length > 2 * 1024 * 1024)
                //    {
                //        return StatusCode(StatusCodes.Status400BadRequest, new { message = "IdCard File size should not exceed 2 MB" });
                //    }

                //    string[] allowedFileExtensions = { ".jpg", ".jpeg", ".png", ".pdf" };
                //    string folderName = $"profile/{driverDto.FirstName}";
                //    string createdImageName = await _fileService.SaveFileAsync(driverDto.IdCard, allowedFileExtensions, folderName);
                //    existingDriver.IdCard = $"/Uploads/{folderName}/{createdImageName}";
                //}
                // 🟢 Check if busId is provided
                if (driverDto.busId.HasValue)
                {
                    if (driverDto.Status == UserStatus.Inactive && driverDto.busId.HasValue)
                    {
                        return BadRequest(new { message = "Cannot assign a bus to an inactive caretaker." });
                    }
                    // Check if bus exists
                    var busExists = await _context.vehicles.AnyAsync(v => v.Id == driverDto.busId.Value);
                    if (!busExists)
                        return BadRequest(new { message = "Invalid bus ID. The bus does not exist." });

                    //Check if the bus already has another caretaker assigned
                    var existingBusAssignment = await _context.AssignFleet
                        .FirstOrDefaultAsync(af => af.BusId == driverDto.busId.Value);

                    if (existingBusAssignment != null)
                    {
                        if (!string.IsNullOrEmpty(existingBusAssignment.DriverId) && existingBusAssignment.DriverId != driverId)
                        {
                            return BadRequest(new { message = "This bus is already assigned to another caretaker. Choose a different bus." });
                        }

                        if (!string.IsNullOrEmpty(existingBusAssignment.DriverId)&& existingBusAssignment.DriverId != driverId)
                        {
                            // If bus already has a driver, just update the caretaker
                            existingBusAssignment.DriverId = driverId;
                            _context.AssignFleet.Update(existingBusAssignment);
                        }
                        else
                        {
                            // If bus has no driver, allow replacing caretaker
                            existingBusAssignment.DriverId = driverId;
                            _context.AssignFleet.Update(existingBusAssignment);
                        }
                    }
                    else
                    {
                        // No previous assignment, create a new entry
                        var newAssignFleet = new AssignFleet
                        {
                            BusId = driverDto.busId.Value,
                            DriverId = driverId
                        };
                        await _context.AssignFleet.AddAsync(newAssignFleet);
                    }

                    // If the caretaker was previously assigned to another bus, remove the old assignment
                    var previousAssignment = await _context.AssignFleet
                        .FirstOrDefaultAsync(af => af.DriverId == driverId && af.BusId != driverDto.busId.Value);

                    if (previousAssignment != null)
                    {
                        if (!string.IsNullOrEmpty(previousAssignment.CaretakerId))
                        {

                            previousAssignment.DriverId = null;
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
                        .FirstOrDefaultAsync(af => af.DriverId == driverId);

                    if (existingAssignment != null)
                    {
                        if (!string.IsNullOrEmpty(existingAssignment.CaretakerId))
                        {
                            // Only unassign caretaker without deleting the row
                            existingAssignment.DriverId = null;
                            _context.AssignFleet.Update(existingAssignment);
                        }
                        else
                        {
                            // Remove row only if no DriverId exists
                            _context.AssignFleet.Remove(existingAssignment);
                        }
                    }
                }



                var updatedDriver = await _driverService.UpdateDriverManagementAsync(driverId, driverDtoModel);
                if (updatedDriver == null)
                {
                    await transaction.RollbackAsync();
                    return BadRequest(new { message = "Caretaker update failed, try again." });
                }

                await _context.SaveChangesAsync();
                await transaction.CommitAsync();

                return Ok(updatedDriver.ToGetDriverManagementDTO());
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                return NotFound(new { message = ex.Message });

            }
        }


        // DELETE: api/DriverManagement/{id}
        [HttpDelete("delete-driver/{id}")]
        public async Task<ActionResult> DeleteDriver(string id)
        {
            try
            {
                var driver = await _driverService.DeleteDriverManagementAsync(id);


                if (driver is null) return NotFound(new { message = "No Data Found" });
                return Ok(new { message = " Driver Deleted" });

            }
            catch (Exception ex)
            {

                return NotFound(new { message = ex.Message });

            }
        }

        [HttpGet("driver-search-by-name")]
        public async Task<IActionResult> SearchDrivers([FromQuery] int schoolId, [FromQuery] string? Name, [FromQuery] string? DriverCode)
        {
            try
            {
                var drivers = await _driverService.SearchDriverAsync(schoolId, Name, DriverCode);
                return Ok(drivers);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "An error occurred while searching for drivers.", error = ex.Message });
            }
        }

        [HttpGet("get-all-routes/{driverId}")]
        public async Task<ActionResult<IEnumerable<BusRouteGetDTO>>> GetAllRoutes(string driverId)
        {
            try
            {
                var routes = await _driverService.GetBusRoutesByDriverIdAsync(driverId);

                if (routes == null || !routes.Any())
                {
                    return NotFound(new { message = "No routes found for the given driver ID." });
                }

                return Ok(routes);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = ex.Message });
            }
        }

        [HttpGet("get-all-students/{driverId}")]
        public async Task<ActionResult<IEnumerable<StudentDetailsByDriverResponseDto>>> GetAllStudents(string driverId)
        {
            try
            {
                var students = await _driverService.GetStudentDetailsByDriverIdAsync(driverId);

                if (students == null || !students.Any())
                {
                    return NotFound(new { message = "No students mapped for the given driver ID." });
                }

                return Ok(students);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = ex.Message });
            }
        }

        [HttpPost("reset-password")]
        public async Task<IActionResult> ResetPassword([FromBody] DriverResetPasswordDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var (success, message) = await _driverService.ResetDriverPasswordAsync(dto);
            if (!success)
                return BadRequest(new { message });

            return Ok(new { message });
        }
        [HttpPost("report-delay")]
        public async Task<IActionResult> ReportBusDelay([FromBody] BusDelayRequest request)
        {
            // 1. Save bus delay
            var delay = new Busdelay
            {
                driverId = request.DriverId,
                busId = request.BusId,
                busdelayreason = request.Reason,
                Additionalreason = request.AdditionalReason
            };
            await _driverService.AddBusDelayAsync(delay);

            // 2. Get route
            var route = await _driverService.GetRouteByDriverIdAsync(request.DriverId);
            if (route == null)
                return NotFound("Route not found for driver");

            // 3. Get parents
            var parents = await _driverService.GetParentsByRouteIdAsync(route.RouteId);
            if (!parents.Any())
                return Ok("No parents found for this route");
            // 4. Notification control check
            var acceptedNames = new[] { "Vehicle Departure/Arrival" }; // lowercase for consistency

            var notifControls = await _context.Notificationcontrols
                .Include(n => n.NotificationChannels)
                .Where(n => n.Enable == true &&
                            acceptedNames.Contains(n.NotificationName.Trim().ToLower()) &&
                            n.SchoolId == route.schoolId) // Adjust according to your route/driver structure
                .ToListAsync();

            var notifControl = notifControls
                .OrderBy(n => Array.IndexOf(acceptedNames, n.NotificationName.Trim().ToLower()))
                .FirstOrDefault();

            // If no matching enabled notification control found, skip sending
            if (notifControl == null)
            {
                return Ok(new { message = "Delay recorded but notification is disabled" });
            }
            string reasonText = $"Reason: {request.Reason}";

            var tableChannels = notifControl.NotificationChannels
      .Where(nc => nc.UserType.Equals("Parent", StringComparison.OrdinalIgnoreCase))
      .Select(nc => nc.NotificationChannelName.ToLower())
      .Distinct()
      .ToList();

            bool sendPush = tableChannels.Contains("pushnotification");
            bool saveToDb = tableChannels.Contains("notification");

            // If neither channel is active, stop
            if (!sendPush && !saveToDb)
            {
                return Ok(new { message = "Delay recorded but no active notification channels for parents" });
            }


            // Extract Parent IDs
            var parentIds = parents.Select(p => p.Id).ToList();
            var message = $"Your child's bus is delayed due to {request.Reason}" +
                  (!string.IsNullOrEmpty(request.AdditionalReason) ? $" | Additional Info: {request.AdditionalReason}" : "");

           

            // Save notification to DB
            if (saveToDb)
            {
                await _notify.SaveParentNotificationsAsync(
                    parentIds,
                    "Bus Delay Alert",
                    message,
                    request.DriverId.ToString()
                );
            }
            if (sendPush)
            {
                // Get device tokens from ParentDevices table
                var deviceIds = await _context.UserDevices
                    .Where(pd => parentIds.Contains(pd.UserId) && !string.IsNullOrEmpty(pd.DeviceId))
                    .Select(pd => pd.DeviceId)
                    .Distinct()
                    .ToListAsync();
                await _push.SendPushNotificationAsync(
          "Bus Delay Alert",
          $"Bus {route.RouteName} is delayed. Reason: {request.Reason}" +
          (!string.IsNullOrEmpty(request.AdditionalReason) ? $" | {request.AdditionalReason}" : ""),
          deviceIds
      );
            }
            //  ADMIN NOTIFICATIONS 
            var adminChannels = notifControl.NotificationChannels
                .Where(nc => nc.UserType.Equals("Admin", StringComparison.OrdinalIgnoreCase))
                .Select(nc => nc.NotificationChannelName.ToLower())
                .Distinct()
                .ToList();

            bool sendPushAdmin = adminChannels.Contains("pushnotification");
            bool saveDbAdmin = adminChannels.Contains("notification");

            if (saveDbAdmin || sendPushAdmin)
            {
                // Fetch Admin users (role = "admin")
                var adminRole = await _context.Roles.FirstOrDefaultAsync(r => r.Name.ToLower() == "it_head");
                if (adminRole != null)
                {
                    var adminIds = await _context.UserRoles
                        .Where(ur => ur.RoleId == adminRole.Id)
                        .Select(ur => ur.UserId)
                        .Distinct()
                        .ToListAsync();
                    var adminMessage = $"Bus delay reported on route {route.RouteName}. {reasonText}";

                    if (saveDbAdmin)
                    {
                        await _notify.SaveadminNotificationsAsync(
                            adminIds,
                            "Bus Delay Alert",
                            adminMessage,
                            request.DriverId.ToString()
                        );
                    }

                    //if (sendPushAdmin)
                    //{
                    //    var adminDeviceIds = await _context.AdminDevices
                    //        .Where(d => adminIds.Contains(d.AdminId))
                    //        .Select(d => d.DeviceId)
                    //        .Distinct()
                    //        .ToListAsync();

                    //    if (adminDeviceIds.Any())
                    //    {
                    //        await _push.SendPushNotificationAdminAsync("Bus Delay Alert", message, adminDeviceIds);
                    //    }
                    //}
                }
            }

            // SUPERADMIN NOTIFICATIONS
            var superAdminChannels = notifControl.NotificationChannels
                .Where(nc => nc.UserType.Equals("SuperAdmin", StringComparison.OrdinalIgnoreCase))
                .Select(nc => nc.NotificationChannelName.ToLower())
                .Distinct()
                .ToList();

            bool sendPushSuper = superAdminChannels.Contains("pushnotification");
            bool saveDbSuper = superAdminChannels.Contains("notification");

            if (saveDbSuper || sendPushSuper)
            {
                // Fetch SuperAdmin users (role = "super_admin")
                var superRole = await _context.Roles.FirstOrDefaultAsync(r => r.Name.ToLower() == "super_admin");
                if (superRole != null)
                {
                    var superAdminIds = await _context.UserRoles
                        .Where(ur => ur.RoleId == superRole.Id)
                        .Select(ur => ur.UserId)
                        .Distinct()
                        .ToListAsync();
                    var superAdminMessage = $"Bus delay reported on route {route.RouteName}. {reasonText}";


                    if (saveDbSuper)
                    {
                        await _notify.SavesuperadminNotificationsAsync(
                            superAdminIds,
                            "Bus Delay Alert",
                            superAdminMessage,
                            request.DriverId.ToString()
                        );
                    }

                    //if (sendPushSuper)
                    //{
                    //    var superDeviceIds = await _context.SuperAdminDevices
                    //        .Where(d => superAdminIds.Contains(d.SuperAdminId))
                    //        .Select(d => d.DeviceId)
                    //        .Distinct()
                    //        .ToListAsync();

                    //    if (superDeviceIds.Any())
                    //    {
                    //        await _push.SendPushNotificationSuperAdminAsync("Bus Delay Alert", message, superDeviceIds);
                    //    }
                    //}
                }
            }

            // ✅ Final response
        //    return Ok(new
        //    {
        //        message = $"Delay reported successfully. Bus {route.BusNumber} is delayed."
        //    });
        //}
            return Ok(new
            {
                message = "Delay reported and parents and Admins get notified"
            });
        }
    }
}
