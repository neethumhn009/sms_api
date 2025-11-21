using DocumentFormat.OpenXml.Spreadsheet;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using SMSystem.Entity.DatabaseContext;
using SMSystem.Entity.ModelDTO.BusRouteDTO;
using SMSystem.Entity.ModelDTO.DriverManagementDTO;
using SMSystem.Entity.Models;
using SMSystem.Entity.Models.TransportationModels;
using SMSystem.Entity.Security;
using SMSystem.Services.Interfaces;
using SMSystem.Services.Service.EmailService;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Services.Repositories
{
    public class DriverManagementRepository : DriverManagementInterface
    {
        private readonly ApplicationDbContext _context;
        private readonly IEmailService _emailService;
        private readonly UserManager<Applicationuser> _userManager;


        public DriverManagementRepository(ApplicationDbContext context,
            IEmailService emailService,
            UserManager<Applicationuser> userManager)
        {
            _context = context;
            _emailService = emailService;
            _userManager = userManager;
        }

        public async Task<List<Applicationuser>> GetAllAsync(int schoolId)
        {
            School? school = await _context.Schools.FindAsync(schoolId);
            if (school == null) throw new KeyNotFoundException("School Not found");
            var driver = await _context.Users.Include(c => c.School)
     .Include(c => c.CaretakerAssignFleets)
     .Include(c => c.DriverAssignFleets)
         .ThenInclude(af => af.Bus)
         .Include(c => c.DriverAssignFleets)
         .Include(c => c.CaretakerAssignFleets)
         .Include(d => d.BusRoutes)

                                 .Where(d => d.SchoolId == schoolId)
                                 .ToListAsync();
            if (driver == null) return null;
            return driver;
        }
        public async Task<List<Applicationuser>?> GetdriversbyStatusSchoolId(int schoolId)
        {
            var driver = await _context.Users
        .Where(c => c.SchoolId == schoolId && c.Status.ToString() == "Active")
        .ToListAsync();
            if (driver == null) return null;
            return driver;
        }

        public async Task<Applicationuser?> GetDriverManagementByIdAsync(string id)
        {
            var driver = await _context.Users.Include(c => c.DriverAssignFleets)
          .ThenInclude(af => af.Bus)
          .Include(c => c.CaretakerAssignFleets)
          .Include(c => c.DriverAssignFleets)
          .Include(d => d.BusRoutes)
                                  .FirstOrDefaultAsync(d => d.Id == id);
            if (driver == null) return null;
            return driver;
        }

        public async Task<(Applicationuser driver, string password)> CreateDriverManagementAsync(Applicationuser driverManagement)
        {
            School? school = await _context.Schools.FindAsync(driverManagement.SchoolId);
            if (school == null) throw new KeyNotFoundException("School Not found");
            // Check if the busId is provided 


            var phoneExists = await _context.Users
                .AnyAsync(c => c.Mobile == driverManagement.Mobile && c.SchoolId == driverManagement.SchoolId);


            if (phoneExists)
            {

                throw new KeyNotFoundException($"Mobile Number already exists.");
            }
            var licenseExists = await _context.Users
               .AnyAsync(c =>  c.SchoolId == driverManagement.SchoolId);


            if (licenseExists)
            {

                throw new KeyNotFoundException($"license Number already exists.");
            }

            // Generate password
            string plainPassword = GenerateRandomPassword(8); 
   
            var identityUser = new Applicationuser
            {
                UserName = driverManagement.Email,
                Email = driverManagement.Email,
                PhoneNumber = driverManagement.Mobile,
                FirstName = driverManagement.FirstName,
                LastName = driverManagement.LastName,
                Gender = driverManagement.Gender,
                DOB = driverManagement.DOB,
                Address = driverManagement.Address,
                City = driverManagement.City,
                State = driverManagement.State,
                PinCode = driverManagement.PinCode?.ToString(),
                Mobile = driverManagement.Mobile,
                ProfileImageName = driverManagement.ProfileImageName,
                SchoolId = driverManagement.SchoolId,
                CreatedDate = DateTime.UtcNow,
                lastUpdatedDate = DateTime.UtcNow,
                LicenseExpireDate = driverManagement.LicenseExpireDate,
                LicenseNumber = driverManagement.LicenseNumber,
                
            };

            //var identityResult = await _userManager.CreateAsync(identityUser, plainPassword);
            //if (!identityResult.Succeeded)
            //    throw new Exception("Failed to create identity user: " + string.Join("; ", identityResult.Errors.Select(e => e.Description)));

            //await _userManager.AddToRoleAsync(identityUser, "Driver");

            driverManagement.Id = identityUser.Id;

            _context.Users.Add(driverManagement);
            await _context.SaveChangesAsync();

            return (driverManagement, plainPassword);

        }

        private string GenerateRandomPassword(int length)
        {
            if (length < 4)
                throw new ArgumentException("Password length must be at least 4 to meet complexity requirements.");

            const string upper = "ABCDEFGHIJKLMNOPQRSTUVWXYZ";
            const string lower = "abcdefghijklmnopqrstuvwxyz";
            const string digits = "0123456789";
            const string special = "!@#$%^&*";

            var random = new Random();
            var password = new StringBuilder();

            // Ensure at least one of each required character type
            password.Append(upper[random.Next(upper.Length)]);
            password.Append(lower[random.Next(lower.Length)]);
            password.Append(digits[random.Next(digits.Length)]);
            password.Append(special[random.Next(special.Length)]);

            // Fill the rest with random characters from all allowed sets
            string allChars = upper + lower + digits + special;
            for (int i = 4; i < length; i++)
            {
                password.Append(allChars[random.Next(allChars.Length)]);
            }

            // Shuffle to avoid predictable order
            return new string(password.ToString().OrderBy(c => random.Next()).ToArray());
        }

        public async Task<(bool success, string message)> SendWelcomeEmailAsync(Applicationuser driver, School school, string password)
        {
            try
            {
                if (string.IsNullOrEmpty(school.Email))
                    return (false, "School email not found.");

                if (string.IsNullOrEmpty(school.SchoolName))
                    return (false, "School name not found.");

                if (string.IsNullOrEmpty(driver.Email))
                    return (false, "Driver email not found.");

                var emailContent = new EmailRequest
                {
                    FromEmail = school.Email,
                    FromName = school.SchoolName,
                    Subject = $"Welcome to {school.SchoolName}!",
                    Body = $"""
                <p>Dear {driver.FirstName},</p>
                <p>Your account has been created successfully at {school.SchoolName}.</p>
                <p><strong>Username:</strong> {driver.Email}<br><strong>Password:</strong> {password}</p>
                <p>Please keep this information secure.</p>
            """,
                    IsHtml = true,
                    ToEmail = driver.Email
                };

                await _emailService.SendEmailAsync(emailContent);
                return (true, "Email sent successfully.");
            }
            catch (Exception ex)
            {
                return (false, ex.Message);
            }
        }

        public async Task<Applicationuser?> UpdateDriverManagementAsync(string id, Applicationuser updatedDriver)
        {
            var driver = await _context.Users.FindAsync(id);

            if (driver == null)
                return null;

            School? school = await _context.Schools.FindAsync(updatedDriver.SchoolId);
            if (school == null) throw new KeyNotFoundException("School not found");

            // Validate bus ID if provided
            if (updatedDriver.busId.HasValue)
            {
                VehicleManagement? vehicleManagement = await _context.vehicles.FindAsync(updatedDriver.busId);
                if (vehicleManagement == null) throw new KeyNotFoundException("Bus not found");
            }


            var phoneExists = await _context.Users
                .AnyAsync(c => c.Mobile == updatedDriver.Mobile && c.SchoolId == updatedDriver.SchoolId && c.Id != id);

            if (phoneExists)
                throw new KeyNotFoundException($"Mobile number already exists.");

            //var licenseExists = await _context.DriverManagements
            //    .AnyAsync(c => c.LicenseNumber == updatedDriver.LicenseNumber && c.SchoolId == updatedDriver.SchoolId && c.DriverId != id);

            //if (licenseExists)
            //    throw new KeyNotFoundException($"License number already exists.");



            //// Update driver fields
            //driver.DriverCode = updatedDriver.DriverCode;
            driver.FirstName = updatedDriver.FirstName;

            if (updatedDriver.MiddleName == null)
            {
                driver.MiddleName = null;  // Update MiddelName to null if null is provided
            }
            else
            {
                driver.MiddleName = updatedDriver.MiddleName;  // Update MiddelName to the provided value
            }

            driver.LastName = updatedDriver.LastName;
            // Bus ID Logic: Update explicitly, even if previously null


            driver.Gender = updatedDriver.Gender;
            //driver.LicenseNumber = updatedDriver.LicenseNumber;
            //driver.LicenseExpireDate = updatedDriver.LicenseExpireDate;
            //driver.Email = updatedDriver.Email;
            driver.DOB = updatedDriver.DOB;
            driver.Address = updatedDriver.Address;
            driver.Mobile = updatedDriver.Mobile;
            driver.ProfileImageName = updatedDriver.ProfileImageName ?? driver.ProfileImageName;
            //driver.licenseDocuments = updatedDriver.licenseDocuments ?? driver.licenseDocuments;
            //driver.IdCard = updatedDriver.IdCard ?? driver.IdCard;
            driver.Status = updatedDriver.Status;
            driver.LicenseExpireDate = updatedDriver.LicenseExpireDate;
            driver.LicenseNumber = updatedDriver.LicenseNumber;

            await _context.SaveChangesAsync();
            return driver;
        }

        public async Task<Applicationuser?> DeleteDriverManagementAsync(string id)
        {
            var driver = await _context.Users.FindAsync(id);
            if (driver == null)
                return null;
            // If the driver is assigned to a bus
            var assignedBus = await _context.AssignFleet
                .AnyAsync(af => af.DriverId == id);

            if (assignedBus)
            {

                throw new KeyNotFoundException("driver cannot be deleted because they are assigned to a bus.");
            }

            // If no 
            _context.Users.Remove(driver);
            await _context.SaveChangesAsync();
            return driver;
        }

        public async Task<List<GetDriverManagementDTO>> SearchDriverAsync(int schoolId, string? Name, string? DriverCode)
        {
            var query = _context.Users.AsQueryable();

            // Filter by schoolId
            query = query.Where(s => s.SchoolId == schoolId);


            if (!string.IsNullOrEmpty(Name))
            {
                query = query.Where(s => s.LastName.Contains(Name) || s.FirstName.Contains(Name));
            }

            //if (!string.IsNullOrEmpty(DriverCode))
            //{
            //    query = query.Where(s => s.DriverCode == DriverCode);
            //}

            var drivers = await query
                .Select(s => new GetDriverManagementDTO
                {
                    DriverId = s.Id,
                    //DriverCode = s.DriverCode,
                    EmployeeId = s.StaffId,
                    FirstName = s.FirstName,
                    MiddelName = s.MiddleName,
                    LastName = s.LastName,
                    DateOfBirth = s.DOB,
                    LicenseNumber = s.LicenseNumber,
                    LicenseExpireDate = s.LicenseExpireDate,
                    //LicenseExpireDate = s.LicenseExpireDate,

                    //IdCard = s.IdCard,
                    Mobile = s.Mobile,

                    Address = s.Address,
                    ProfileImageName = s.ProfileImageName,
                    Status = s.Status,
                    SchoolId = s.SchoolId,
                })
                .ToListAsync();

            if (!drivers.Any())
            {
                throw new Exception("No drivers found matching the search criteria.");
            }

            return drivers;
        }

        public async Task<List<DriverBusRouteGetDTO>> GetBusRoutesByDriverIdAsync(string driverId)
        {
            var busRoutes = await _context.BusRoutes
                                          .Include(br => br.VehicleManagement)
                                          .Include(rbp => rbp.RouteBoardingPoints)
                                          .Where(dm => dm.DriverId == driverId)
                                          .Select(busRoute => new DriverBusRouteGetDTO
                                          {
                                              RouteId = busRoute.RouteId,
                                              RouteNo = busRoute.RouteNo ?? "No Route Number",
                                              RouteName = busRoute.RouteName ?? "No Route Assigned",
                                              RouteTimings = busRoute.RouteTimings ?? "No Route Timings Mapped",
                                              TotalAssignedStudents = busRoute.TotalAssignedStudents,
                                              BusNumber = busRoute.VehicleManagement!.vehicleNumber ?? "Unknown Bus No",
                                              BusId = busRoute.VehicleId,
                                              BoardingPointCount = busRoute.RouteBoardingPoints.Count
                                          })
                                  .ToListAsync();

            return busRoutes;
        }

        public async Task<List<StudentDetailsByDriverResponseDto>> GetStudentDetailsByDriverIdAsync(string driverId)
        {
            DateOnly today = DateOnly.FromDateTime(DateTime.Now);
            var studentDetails = await _context.StudentTransportAllocations
                                            .Include(dm => dm.BusRoutes)
                                            .Include(x => x.Student)
                                                .ThenInclude(s => s.Class)
                                            .Include(x => x.Student)
                                                .ThenInclude(s => s.Division)
                                            .Include(x => x.Student)
                                                .ThenInclude(s => s.ParentStudents)
                                                    .ThenInclude(ps => ps.Parent)
                                            .Where(x => x.BusRoutes != null && 
                                                        x.BusRoutes.DriverId == driverId)
                                            .Select(x => new StudentDetailsByDriverResponseDto
                                            {
                                                StudentFullName = x.Student.FirstName + " " +
                                                                 (x.Student.MiddelName ?? "") + " " +
                                                                 x.Student.LastName,
                                                StudentPhoto = x.Student.ProfileImageName,
                                                Class = x.Student.Class.Name,
                                                Division = x.Student.Division.Name,
                                                RouteNo = x.BusRoutes.RouteNo,
                                                RouteName = x.BusRoutes != null ? x.BusRoutes.RouteName : "N/A",
                                                // Option 1: Get primary parent first, then any login-enabled parent
                                                PhoneNumber = x.Student.ParentStudents
                                                    .Where(ps => ps.Parent != null && ps.Parent.isParentLoginRequired == true)
                                                    .OrderBy(ps => ps.Parent.isParentLoginRequired == true) // Put primary parents first if you have this field
                                                    .Select(ps => ps.Parent.PhoneNumber)
                                                    .FirstOrDefault(),
                                                AttendanceStatus = _context.TransportAttendance
                                            .Any(a => a.studentid == x.Student.StudentId && a.Attendancedate == today && a.Attendance)
                                            })
                                            .ToListAsync();

            return studentDetails;
        }

        public async Task<(bool success, string message)> ResetDriverPasswordAsync(DriverResetPasswordDto dto)
        {
            var driver = await _context.Users.FindAsync(dto.DriverId);
            if (driver == null || string.IsNullOrWhiteSpace(driver.Id))
                return (false, "Driver not found or not linked to an account.");

            var user = await _userManager.FindByIdAsync(driver.Id);
            if (user == null)
                return (false, "Linked user not found.");

            // Check current password
            var validPassword = await _userManager.CheckPasswordAsync(user, dto.CurrentPassword);
            if (!validPassword)
                return (false, "Current password is incorrect.");

            var result = await _userManager.ChangePasswordAsync(user, dto.CurrentPassword, dto.NewPassword);
            if (!result.Succeeded)
            {
                var errors = string.Join("; ", result.Errors.Select(e => e.Description));
                return (false, $"Password change failed: {errors}");
            }

            return (true, "Password updated successfully.");
        }
        public async Task<BusRoutes?> GetRouteByDriverIdAsync(string driverId)
        {
            return await _context.BusRoutes
                .FirstOrDefaultAsync(r => r.DriverId == driverId);
        }


        public async Task<List<Parent>> GetParentsByRouteIdAsync(int routeId)
        {
            var parents = await (
                from ps in _context.ParentStudents
                join student in _context.Students on ps.StudentId equals student.StudentId
                join parent in _context.Parents on ps.ParentId equals parent.Id
                join allocation in _context.StudentTransportAllocations
                    on student.StudentId equals allocation.StudentId into allocGroup
                from allocation in allocGroup.DefaultIfEmpty()
                where parent.isParentLoginRequired == true
                && (
                    // Case 1: Has allocation for this route
                    (allocation != null && allocation.IsActive && allocation.BusRouteId == routeId)
                    ||
                    // Case 2: No allocation, but requested pickup point belongs to this route
                    (allocation == null
                     && !string.IsNullOrEmpty(student.RequestedPickupPoint)
                     && (
                         from rbp in _context.RouteBoardingPoints
                         join bp in _context.BoardingPoints on rbp.BoardingPointId equals bp.BoardingPointId
                         where rbp.RouteId == routeId
                               && bp.BoardingPointName == student.RequestedPickupPoint
                         select rbp
                     ).Any()
                    )
                )
                select parent
            )
            .Distinct()
            .ToListAsync();

            return parents;
        }
        //public async Task<List<string>> GetDeviceIdsForParentsAsync(List<string> parentIds)
        //{
        //    if (parentIds == null || !parentIds.Any())
        //        return new List<string>();

        //    var deviceIds = await _context.ParentDevices
        //        .Where(pd => parentIds.Contains(pd.ParentId) && !string.IsNullOrEmpty(pd.DeviceId))
        //        .Select(pd => pd.DeviceId)
        //        .Distinct()
        //        .ToListAsync();

        //    return deviceIds;
        //}

        public async Task AddBusDelayAsync(Busdelay delay)
        {
            _context.Busdelay.Add(delay);
            await _context.SaveChangesAsync();
        }
    }
}
