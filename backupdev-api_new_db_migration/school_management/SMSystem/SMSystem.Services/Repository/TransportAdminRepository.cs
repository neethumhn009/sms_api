using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using SMSystem.Entity.DatabaseContext;
using SMSystem.Entity.ModelDTO.TransportationAdminDTO;
using SMSystem.Entity.Models;
using SMSystem.Entity.Models.Shared;
using SMSystem.Entity.Models.TransportationModels;
using SMSystem.Entity.Security;
using SMSystem.Services.Interfaces;

namespace SMSystem.Services.Repository
{
    public class TransportAdminRepository : ITransportAdmin
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<Applicationuser> _userManager;
        public TransportAdminRepository(ApplicationDbContext context, UserManager<Applicationuser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        public async Task<TransportAdmin> RegisterTransportationAdminAsync(RegisterTranspotationAdminDto modelDto)
        {
            var school = await _context.Schools
                 .Include(s => s.AcademicYear)
                 .FirstOrDefaultAsync(s => s.Id == modelDto.SchoolId);
            if (school == null) throw new Exception("School details not found");

            var userName = modelDto.Email.Split("@")[0].Trim() + Guid.NewGuid().ToString();

            var user = new TransportAdmin
            {
                FirstName = modelDto.FirstName,
                MiddleName = modelDto.MiddleName,
                LastName = modelDto.LastName,
                PhoneNumber = modelDto.PhoneNumber,
                Email = modelDto.Email,
                UserName = userName,
                SchoolId = school.Id
            };

            var createdResult = await _userManager.CreateAsync(user, modelDto.Password);
            if (createdResult.Succeeded)
            {
                var roleResult = await _userManager.AddToRoleAsync(user, "TransportAdmin");
                if (roleResult.Succeeded)
                {
                    var activeAcademicYear = school.AcademicYear
                        .FirstOrDefault(ay => ay.SchoolId == school.Id && ay.IsCurrentlyActive);

                    if (activeAcademicYear == null)
                        throw new Exception("There is no active academic year for the school");

                    var createdUser = new TransportAdmin
                    {
                        Id = user.Id,
                        Email = user.Email,
                        Mobile = user.PhoneNumber,
                        SchoolId = user.SchoolId,
                        AcademicYearId = activeAcademicYear?.AcademicYearId
                    };

                    return createdUser;
                }

                // Convert role errors to a readable string
                var roleErrors = string.Join(", ", roleResult.Errors.Select(e => e.Description));
                throw new Exception($"Failed to assign role: {roleErrors}");
            }

            // Convert creation errors to a readable string
            var creationErrors = string.Join(", ", createdResult.Errors.Select(e => e.Description));
            throw new Exception($"User creation failed: {creationErrors}");
        }



        public async Task<int> TransportDriversAsync(int schoolId)
        {
            var driverCount = await _context.Users
                           .Where(dm => dm.SchoolId == schoolId)
                           .CountAsync();

            return driverCount;
        }

        public async Task<int> TransportRouteAsync(int schoolId)
        {
            var routeCount = await _context.BusRoutes
                           .Where(br => br.schoolId == schoolId)
                           .CountAsync();

            return routeCount;
        }

        public async Task<int> TransportStudentAsync(int schoolId)
        {
            var studentsCount = await _context.Students
                           .Where(s => s.IsBusFacilityEnabled && s.SchoolId == schoolId)
                           .CountAsync();

            return studentsCount;
        }

        public async Task<int> TransportTodayPresentStudentsAsync(int schoolId)
        {
            var today = DateTime.Today;

            var todayPresentStudentsCount = await _context.AttendanceTrackers
                           .Where(s => s.Student.IsBusFacilityEnabled && s.Student.SchoolId == schoolId 
                           && s.AttendanceDate == today && s.CheckInTime.HasValue && s.CheckOutTime.HasValue)
                           .CountAsync();

            return todayPresentStudentsCount;
        }

        public async Task<int> TransportVehicleAsync(int schoolId)
        {
            var vehicleCount = await _context.vehicles
                           .Where(v => v.schoolId == schoolId)
                           .CountAsync();

            return vehicleCount;
        }

        public async Task<int> TransportActiveVehicleAsync(int schoolId)
        {
            var vehicleCount = await _context.vehicles
                           .Where(v => v.schoolId == schoolId && v.Status == "Active")
                           .CountAsync();

            return vehicleCount;
        }

        public async Task<int> TransportInActiveVehicleAsync(int schoolId)
        {
            var vehicleCount = await _context.vehicles
                           .Where(v => v.schoolId == schoolId && v.Status == "Inactive")
                           .CountAsync();

            return vehicleCount;
        }

        public async Task<int> TransportStudentBoysAsync(int schoolId)
        {
            var boysCount = await _context.Students
                           .Where(s => s.IsBusFacilityEnabled && s.SchoolId == schoolId && s.Gender == Gender.Male)
                           .CountAsync();

            return boysCount;
        }

        public async Task<int> TransportStudentGirlsAsync(int schoolId)
        {

            var girlsCount = await _context.Students
                           .Where(s => s.IsBusFacilityEnabled && s.SchoolId == schoolId && s.Gender == Gender.Female)
                           .CountAsync();

            return girlsCount;
        }

        public async Task<int> TransportPresentDriversCountAsync(int schoolId)
        {

            var presentDriversCount = await _context.Users
                           .Where(d => d.SchoolId == schoolId)
                           .CountAsync();

            return presentDriversCount;
        }

        public async Task<int> TransportPresentActiveDriversCountAsync(int schoolId)
        {

            var presentDriversCount = await _context.Users
                           .Where(d => d.SchoolId == schoolId && d.Status == UserStatus.Active)
                           .CountAsync();

            return presentDriversCount;
        }

        public async Task<int> TransportPresentInActiveDriversCountAsync(int schoolId)
        {

            var presentDriversCount = await _context.Users
                           .Where(d => d.SchoolId == schoolId && d.Status == UserStatus.Inactive)
                           .CountAsync();

            return presentDriversCount;
        }

        public async Task<int> TransportPresentCaretakersCountAsync(int schoolId)
        {
            var today = DateOnly.FromDateTime(DateTime.Today);

            var presentCaretakersCount = await _context.Users
                           .Where(c => c.SchoolId == schoolId)
                           .CountAsync();

            return presentCaretakersCount;
        }

        public async Task<int> TransportPresentActiveCaretakersCountAsync(int schoolId)
        {
            var today = DateOnly.FromDateTime(DateTime.Today);

            var presentCaretakersCount = await _context.Users
                           .Where(c => c.SchoolId == schoolId && c.Status == UserStatus.Active)
                           .CountAsync();

            return presentCaretakersCount;
        }

        public async Task<int> TransportPresentInActiveCaretakersCountAsync(int schoolId)
        {
            var today = DateOnly.FromDateTime(DateTime.Today);

            var presentCaretakersCount = await _context.Users
                           .Where(c => c.SchoolId == schoolId && c.Status == UserStatus.Inactive)
                           .CountAsync();

            return presentCaretakersCount;
        }

        public async Task<ApiResponse> TransportWeekDaysPresentStudentsAsync(int schoolId, int selectedTrip)
        {
            var startOfWeek = DateTime.Today.AddDays(-(int)DateTime.Today.DayOfWeek + 1);
            var endOfWeek = startOfWeek.AddDays(6);

            var query = _context.AttendanceTrackers
                .Where(s => s.Student.IsBusFacilityEnabled &&
                            s.Student.SchoolId == schoolId &&
                            s.AttendanceDate >= startOfWeek &&
                            s.AttendanceDate <= endOfWeek);

            if (selectedTrip == 1)
            {
                query = query.Where(s => s.CheckInTime.HasValue);
            }
            else if (selectedTrip == 2)
            {
                query = query.Where(s => s.CheckOutTime.HasValue);
            }

            var weekPresentStudents = await query
                .GroupBy(s => s.AttendanceDate.Date)
                .Select(g => new
                {
                    Day = g.Key.ToString("ddd"),
                    Count = g.Count()
                })
                .ToListAsync();

            var weekData = Enumerable.Range(0, 7)
                .Select(offset => startOfWeek.AddDays(offset).ToString("ddd"))
                .ToDictionary(day => day, _ => 0);

            foreach (var entry in weekPresentStudents)
            {
                weekData[entry.Day] = entry.Count;
            }

            return new ApiResponse(true, "Weekdays data retrieved successfully", new
            {
                Data = weekData
            });
        }

        public async Task<ApiResponse> TransportRouteOccupancyAsync(int schoolId)
        {
            var today = DateTime.Today;

            var routeOccupancy = await _context.BusRoutes
                .Where(b => b.VehicleManagement.schoolId == schoolId)
                .Select(r => new
                {
                    RouteName = r.RouteName,
                    TotalSeats = r.VehicleManagement.seatcapacity,
                    OccupiedSeats = r.TotalAssignedStudents,
                    FreeSeats = r.RemainingCapacity
                }).ToListAsync();

            return new ApiResponse(true, "Transport route occupancy retrieved successfully", new
            {
                Data = routeOccupancy
            });
        }

    }
}
