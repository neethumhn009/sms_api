using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Logging;
using SMSystem.Entity.Common;
using SMSystem.Entity.DatabaseContext;
using SMSystem.Entity.ModelDTO.LiveTrackingDTO;
using SMSystem.Services.Interfaces;

namespace SMSystem.Services.Repository;

// DTO to avoid entity type casting issues with SocketPushEvent
internal class SwipeDataDto
{
    public string Rfid { get; set; } = string.Empty;
    public DateTime Timestamp { get; set; }
    public bool IsSwiped { get; set; }
    public decimal Latitude { get; set; }
    public decimal Longitude { get; set; }
    public decimal Speed { get; set; }
    public bool HasValidLocation { get; set; }
    public string UniqueId { get; set; } = string.Empty;
    public long DeviceId { get; set; }
}

public class LiveTrackingRepository : ILiveTracking
{
    private readonly ApplicationDbContext _context;
    private readonly IMemoryCache _cache;
    private readonly ILogger<LiveTrackingRepository> _logger;
    private const string ProfilePrefix = "Uploads/profile/";
    private const int CacheExpirationMinutes = 10;

    public LiveTrackingRepository(ApplicationDbContext context, IMemoryCache cache, ILogger<LiveTrackingRepository> logger)
    {
        _context = context;
        _cache = cache;
        _logger = logger;
    }


    public async Task<object> GetStudentsInVehicleAsync(int busId)
    {
        var vehicle = await _context.vehicles
            .Where(v => v.Id == busId)
            .Select(v => new
            {
                v.vehicleNumber,
                v.BusRoutes
            })
            .FirstOrDefaultAsync();

        if (vehicle is null) throw new Exception("Vehicle not found");

        var students = await _context.StudentTransportAllocations
            .Include(sta => sta.Student)
                .ThenInclude(ps => ps.ParentStudents!)
                    .ThenInclude(p => p.Parent)
            .Where(sta => vehicle.BusRoutes != null && vehicle.BusRoutes.Any() && sta.BusRouteId == vehicle.BusRoutes.FirstOrDefault()!.RouteId)
            .Select(sta => new
            {
                sta.Student.StudentId,
                sta.Student.FirstName,
                sta.Student.MiddelName,
                sta.Student.LastName,
                sta.Student.ProfileImageName,
                sta.Student.RollNo,
                sta.Student.Class!.Name,
                DivisionName = sta.Student.Division!.Name,
                contactNumber = sta.Student.ParentStudents!.FirstOrDefault()!.Parent!.PhoneNumber
            })
            .ToListAsync();

        var studentIds = students.Select(s => s.StudentId).ToList();

        var studentRfids = await _context.StudentRFIDs
            .Where(sr => studentIds.Contains(sr.StudentId))
            .ToDictionaryAsync(sr => sr.StudentId, sr => sr.StudentRFIDNumber.PadLeft(10, '0'));

        var latestSwipes = await _context.GPSDatas
            .Where(gps => studentRfids.Values.Contains(gps.RFIDNumber) && !string.IsNullOrEmpty(gps.RFIDNumber))
            .GroupBy(gps => gps.RFIDNumber)
            .Select(group => group.OrderByDescending(gps => gps.Timestamp).FirstOrDefault())
            .Where(gps => gps != null)
            .ToDictionaryAsync(gps => gps.RFIDNumber!, gps => gps);

        var result = students.Select(student => new
        {
            student.StudentId,
            student.FirstName,
            student.MiddelName,
            student.LastName,
            student.ProfileImageName,
            student.RollNo,
            student.Name,
            student.DivisionName,
            student.contactNumber,
            SwipedData = new
            {
                LastSwipeTime = studentRfids.ContainsKey(student.StudentId)
                    && latestSwipes.ContainsKey(studentRfids[student.StudentId])
                    ? DateTime.TryParse(
                        latestSwipes[studentRfids[student.StudentId]]!.LocalTime,
                        out DateTime parsedDate
                      )
                        ? (DateTime?)parsedDate
                        : null
                    : null,
                IsSwiped = studentRfids.ContainsKey(student.StudentId) && latestSwipes.ContainsKey(studentRfids[student.StudentId]),
                Latitude = studentRfids.ContainsKey(student.StudentId) && latestSwipes.ContainsKey(studentRfids[student.StudentId]) ? latestSwipes[studentRfids[student.StudentId]]!.Latitude : null,
                Longitude = studentRfids.ContainsKey(student.StudentId) && latestSwipes.ContainsKey(studentRfids[student.StudentId]) ? latestSwipes[studentRfids[student.StudentId]]!.Longitude : null
            }
        }).ToList();

        return result;
    }


    public async Task<object> GetVehicleStaffAsync(int busId)
    {
        var staff = await _context.AssignFleet
            .AsNoTracking()
            .Where(ab => ab.BusId == busId)
            .Include(ab => ab.Caretaker)
            .Include(ab => ab.Driver)
            .Select(ab => new
            {
                Driver = ab.Driver != null ? new
                {
                    ab.Driver.Id,
                    EmpId = ab.Driver.StaffId,
                    ab.Driver.FirstName,
                    ab.Driver.MiddleName,
                    ab.Driver.LastName,
                    ab.Driver.PhoneNumber,
                    // ?? prefix when not null
                    ProfileImageName = ab.Driver.ProfileImageName == null
            ? null
            : ProfilePrefix + ab.Driver.ProfileImageName,
                    ab.Driver.DOB
                } : null,
                Caretaker = ab.Caretaker != null ? new
                {
                    ab.CaretakerId,
                    EmpId = ab.Caretaker.StaffId,
                    FirstName = ab.Caretaker.FirstName,
                    ab.Caretaker.MiddleName,
                    ab.Caretaker.LastName,
                    // ?? prefix when not null
                    ProfileImageName = ab.Caretaker.ProfileImageName == null
            ? null
            : ProfilePrefix + ab.Caretaker.ProfileImageName,
                    ab.Caretaker.PhoneNumber,
                    ab.Caretaker.DOB
                } : null
            })

            .ToListAsync();

        return staff;
    }


    public async Task<object> GetVehicleRoutesAsync(int busId)
    {
        var vehicle = await _context.vehicles
           .Where(v => v.Id == busId)
           .Select(v => new
           {
               v.vehicleNumber,
               v.BusRoutes
           })
           .FirstOrDefaultAsync();

        if (vehicle is null || vehicle.BusRoutes == null || !vehicle.BusRoutes.Any())
            throw new Exception("Vehicle or associated routes not found");

        // Get the first BusRouteId assigned to the vehicle
        var busRouteId = vehicle.BusRoutes.FirstOrDefault()!.RouteId;

        var busRoutes = await _context.BusRoutes
            .Where(br => br.RouteId == busRouteId)
            .Select(br => new
            {
                BusId = busId,
                br.VehicleManagement.vehicleNumber,
                // ?? prefix when not null
                ProfileImageName = br.Driver.ProfileImageName == null
        ? null
        : ProfilePrefix + br.Driver.ProfileImageName,
                br.RouteName,
                br.RouteNo,
                RouteBoardingPoints = br.RouteBoardingPoints != null ? br.RouteBoardingPoints
                    .Where(rbp => rbp.BoardingPoint != null)
                    .Select(rbp => new
                    {
                        BoardingPointName = rbp.BoardingPoint!.BoardingPointName,
                        Coordinates = rbp.BoardingPoint.Coordinates,
                        BoardingType = (int)rbp.BoardingType == 0 ? "start" :
                                       (int)rbp.BoardingType == 1 ? "boarding" :
                                       "stop",
                        Students = rbp.BoardingPoint.TransportAllocation!
                            .Where(a => a.IsActive && a.BusRouteId == br.RouteId)
                            .Select(a => a.Student != null ? a.Student.FirstName + " " + a.Student.LastName : null)
                            .Where(name => name != null)
                            .ToList()
                    }).Cast<object>().ToList() : new List<object>()
            })
            .ToListAsync();

        return busRoutes;
    }


    public async Task<object> GetSelectedVehicleCurrentLocationAsync(int vehicleId)
    {
        string cacheKey = $"VehicleDetails_{vehicleId}";

        // Check if the vehicle details are cached
        var vehicleDetails = _cache.Get(cacheKey) as VehicleDetailsCacheModelDto;

        // If not cached, fetch vehicle details from the database
        if (vehicleDetails == null)
        {
            Console.WriteLine("Cache not hit");
            // Fetch the vehicle and its DeviceId in one optimized query
            var vehicle = await _context.vehicles
                .Where(v => v.Id == vehicleId)
                .Select(v => new VehicleDetailsCacheModelDto
                {
                    Id = v.Id,
                    vehicleNumber = v.vehicleNumber,
                    DeviceId = v.BusRoutes
                        .Select(br => br.VehicleManagement) // Access VehicleManagement
                        .Where(vm => vm != null)
                        .Select(vm => vm.DeviceManagement) // Access DeviceManagement
                        .Where(dm => dm != null && dm.Any()) // Ensure that DeviceManagement exists and has at least one item
                        .Select(dm => dm.FirstOrDefault().IMEI) // Get the IMEI from the first DeviceManagement
                        .FirstOrDefault() // Get the first available IMEI
                })
                .FirstOrDefaultAsync();

            if (vehicle == null)
                throw new Exception("Vehicle not found");

            if (string.IsNullOrEmpty(vehicle.DeviceId))
                throw new Exception("No valid device ID found for this vehicle");

            // Cache the vehicle details (use vehicle object instead of vehicleDetails for caching)
            _cache.Set(cacheKey, vehicle, new MemoryCacheEntryOptions
            {
                AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(10) // Set cache expiration time
            });

            // Use the `vehicle` variable here to ensure it is cached correctly
            vehicleDetails = vehicle;
        }

        Console.WriteLine("Cache  hit");
        // Fetch the latest GPS data asynchronously, filtered by the cached DeviceId
        var currentLocation = await _context.GPSDatas
            .Where(gps => gps.DeviceIMIENumber == vehicleDetails.DeviceId)
            .OrderByDescending(gps => gps.Timestamp) // Ensure we are fetching the latest record
            .Select(gps => new
            {
                gps.Latitude,
                gps.Longitude,
                gps.Timestamp
            })
            .FirstOrDefaultAsync();

        if (currentLocation == null)
            throw new Exception("No GPS data available for this vehicle");

        // Return the current location
        return currentLocation;
    }


    public async Task<object> GetVehiclesDetailsAsync(int schoolId)
    {
        // Fetch vehicle details without coordinates first (no coordinates in the cache)
        var vehicles = await _context.vehicles
            .AsNoTracking()
            .Where(v => v.schoolId == schoolId)
            .Select(v => new
            {
                v.Id,
                v.vehicleNumber,
                v.registrationNumber,
                v.schoolId,
                DeviceImei = v.DeviceManagement != null && v.DeviceManagement.FirstOrDefault() != null ? v.DeviceManagement.FirstOrDefault()!.IMEI : string.Empty,
                BusRoutes = v.BusRoutes.Select(br => new
                {
                    br.RouteId,
                    br.RouteName,
                    br.RouteNo,
                    RouteBoardingPoints = br.RouteBoardingPoints.Select(rbp => new
                    {
                        BoardingPointName = rbp.BoardingPoint != null ? rbp.BoardingPoint.BoardingPointName : string.Empty,
                        Coordinates = rbp.BoardingPoint != null ? rbp.BoardingPoint.Coordinates : string.Empty,
                        rbp.BoardingType
                    })
                })
            })
            .ToListAsync();

        // Cache the vehicles without coordinates
        var vehicleDetailsWithoutCoordinates = vehicles.Select(v => new
        {
            v.Id,
            v.vehicleNumber,
            v.registrationNumber,
            v.schoolId,
            v.BusRoutes,
            v.DeviceImei
        }).ToList();


        // Fetch the latest GPS data for each device
        var deviceImeis = vehicles
            .Select(v => v.DeviceImei)
            .Where(imei => !string.IsNullOrEmpty(imei))
            .ToList();

        var latestGpsData = await _context.GPSDatas
            .Where(gps => deviceImeis.Contains(gps.DeviceIMIENumber))
            .GroupBy(gps => gps.DeviceIMIENumber)
            .Select(g => g.OrderByDescending(gps => gps.Timestamp).First())
            .ToDictionaryAsync(gps => gps.DeviceIMIENumber);

        // Combine the vehicle details with the latest GPS coordinates dynamically (on each request)
        var vehicleDetailsWithCoordinates = vehicleDetailsWithoutCoordinates.Select(v => new
        {
            v.Id,
            v.vehicleNumber,
            v.registrationNumber,
            v.schoolId,
            v.BusRoutes,
            v.DeviceImei,
            Latitude = !string.IsNullOrEmpty(v.DeviceImei) && latestGpsData.TryGetValue(v.DeviceImei, out var gpsDataLatitude)
                ? gpsDataLatitude.Latitude
                : 0m,
            Longitude = !string.IsNullOrEmpty(v.DeviceImei) && latestGpsData.TryGetValue(v.DeviceImei, out var gpsDataLongitude)
                ? gpsDataLongitude.Longitude
                : 0m
        }).ToList();

        return vehicleDetailsWithCoordinates;
    }



    public async Task<object> GetVehiclesWithLocation(int schoolId)
    {
        var vehicles = await _context.vehicles
                        .Include(v => v.DeviceManagement)
                        .Where(v => v.schoolId == schoolId).ToListAsync();

        var deviceIds = vehicles.SelectMany(dm => dm.DeviceManagement!)
            .Select(dm => dm.IMEI);

        var gpsData = await _context.GPSDatas.Where(gps => deviceIds.Contains(gps.DeviceIMIENumber))
            .GroupBy(gps => gps.DeviceIMIENumber)
            .Select(group => group.OrderByDescending(gps => gps.Timestamp).FirstOrDefault())
            .ToListAsync();

        var result = from v in vehicles
                     from dm in v.DeviceManagement!
                     join gps in gpsData on dm.IMEI equals gps.DeviceIMIENumber
                     select new
                     {
                         VehicleId = v.Id,
                         RegistrationNumber = v.registrationNumber,
                         VehicleNumber = v.vehicleNumber,
                         Latitude = gps.Latitude,
                         Longitude = gps.Longitude,
                         DeviceIMEINumber = dm.IMEI
                     };

        return result.ToList();
    }

    /// <summary>
    /// Gets the current location of a vehicle with proper error handling
    /// Returns real-time GPS data from SocketPushEvents table
    /// </summary>
    /// <param name="vehicleId">Vehicle ID to get location for</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>Vehicle current location with GPS coordinates and timestamp</returns>
    public async Task<ApiResult<GetVehicleCurrentLocationResponse>> GetSelectedVehicleCurrentLocationV2Async(int vehicleId, CancellationToken cancellationToken)
    {
        var stopwatch = System.Diagnostics.Stopwatch.StartNew();
        _logger.LogInformation("Starting GetSelectedVehicleCurrentLocationV2Async for VehicleId: {VehicleId}", vehicleId);

        try
        {
            if (vehicleId <= 0)
            {
                _logger.LogWarning("Invalid vehicleId provided: {VehicleId}", vehicleId);
                return new ApiResult<GetVehicleCurrentLocationResponse>
                {
                    Success = false,
                    Message = "Invalid vehicle ID provided",
                    StatusCode = "400"
                };
            }

            // Fetch vehicle details directly from database
            var vehicle = await _context.vehicles
                .AsNoTracking()
                .Where(v => v.Id == vehicleId)
                .Select(v => new
                {
                    v.Id,
                    v.vehicleNumber,
                    DeviceId = v.DeviceManagement != null && v.DeviceManagement.Any()
                        ? v.DeviceManagement.FirstOrDefault()!.IMEI
                        : null
                })
                .FirstOrDefaultAsync(cancellationToken);

            if (vehicle == null)
            {
                _logger.LogWarning("Vehicle not found for VehicleId: {VehicleId}", vehicleId);
                return new ApiResult<GetVehicleCurrentLocationResponse>
                {
                    Success = false,
                    Message = "Vehicle not found",
                    StatusCode = "404"
                };
            }

            if (string.IsNullOrEmpty(vehicle.DeviceId))
            {
                _logger.LogWarning("No device ID found for VehicleId: {VehicleId}", vehicleId);
                return new ApiResult<GetVehicleCurrentLocationResponse>
                {
                    Success = false,
                    Message = "No tracking device assigned to this vehicle",
                    StatusCode = "404"
                };
            }

            _logger.LogDebug("Retrieved vehicle details for VehicleId: {VehicleId}, VehicleNumber: {VehicleNumber}",
                vehicleId, vehicle.vehicleNumber);

            // Get latest GPS data from SocketPushEvents (real-time tracking data)
            var currentLocation = await _context.SocketPushEvents
                .AsNoTracking()
                .Where(gps => gps.DeviceId == long.Parse(vehicle.DeviceId))
                .OrderByDescending(gps => gps.Timestamp)
                .Select(gps => new GetVehicleCurrentLocationResponse
                {
                    Latitude = gps.Latitude,
                    Longitude = gps.Longitude,
                    Timestamp = gps.Timestamp,
                    Speed = gps.Speed,
                    Heading = gps.Heading,
                    HasValidLocation = gps.Latitude != 0 && gps.Longitude != 0
                })
                .FirstOrDefaultAsync(cancellationToken);

            if (currentLocation == null)
            {
                _logger.LogWarning("No GPS tracking data found for VehicleId: {VehicleId}, VehicleNumber: {VehicleNumber}",
                    vehicleId, vehicle.vehicleNumber);

                return new ApiResult<GetVehicleCurrentLocationResponse>
                {
                    Success = false,
                    Message = "No GPS tracking data available for this vehicle",
                    StatusCode = "404"
                };
            }

            // Validate location data
            if (!currentLocation.HasValidLocation)
            {
                _logger.LogWarning("Invalid GPS coordinates (0,0) for VehicleId: {VehicleId}", vehicleId);
                return new ApiResult<GetVehicleCurrentLocationResponse>
                {
                    Success = false,
                    Message = "Vehicle location data is invalid",
                    StatusCode = "422"
                };
            }

            // Check if location data is recent (within last 30 minutes)
            var locationAge = DateTime.UtcNow - currentLocation.Timestamp;
            if (locationAge.TotalMinutes > 30)
            {
                _logger.LogWarning("Stale GPS data for VehicleId: {VehicleId}. Last update: {LastUpdate}, Age: {AgeMinutes} minutes",
                    vehicleId, currentLocation.Timestamp, locationAge.TotalMinutes);
            }

            stopwatch.Stop();
            _logger.LogInformation("Successfully retrieved vehicle location for VehicleId: {VehicleId} in {ElapsedMs}ms. " +
                "Lat: {Latitude}, Lng: {Longitude}, Speed: {Speed}, LastUpdate: {LastUpdate}",
                vehicleId, stopwatch.ElapsedMilliseconds, currentLocation.Latitude,
                currentLocation.Longitude, currentLocation.Speed, currentLocation.Timestamp);

            return new ApiResult<GetVehicleCurrentLocationResponse>
            {
                Success = true,
                Message = "Vehicle location retrieved successfully",
                Data = currentLocation,
                StatusCode = "200"
            };
        }
        catch (OperationCanceledException)
        {
            stopwatch.Stop();
            _logger.LogWarning("Request cancelled for VehicleId: {VehicleId} after {ElapsedMs}ms",
                vehicleId, stopwatch.ElapsedMilliseconds);

            return new ApiResult<GetVehicleCurrentLocationResponse>
            {
                Success = false,
                Message = "Request was cancelled",
                StatusCode = "499"
            };
        }
        catch (Exception ex)
        {
            stopwatch.Stop();
            _logger.LogError(ex, "Error retrieving vehicle location for VehicleId: {VehicleId} after {ElapsedMs}ms",
                vehicleId, stopwatch.ElapsedMilliseconds);

            return new ApiResult<GetVehicleCurrentLocationResponse>
            {
                Success = false,
                Message = "An error occurred while retrieving vehicle location",
                Errors = new[] { ex.Message },
                StatusCode = "500"
            };
        }
    }

    /// <summary>
    /// Gets students assigned to a vehicle with their RFID swipe data from real-time tracking
    /// Uses SocketPushEvents for current swipe status and location data
    /// </summary>
    /// <param name="busId">Vehicle/Bus ID to get students for</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>List of students with swipe data and current location</returns>
    public async Task<ApiResult<List<StudentInVehicleDto>>> GetStudentsInVehicleV2Async(int busId, CancellationToken cancellationToken)
    {
        var stopwatch = System.Diagnostics.Stopwatch.StartNew();
        _logger.LogInformation("Starting GetStudentsInVehicleV2Async for BusId: {BusId}", busId);

        try
        {
            // Input validation
            if (busId <= 0)
            {
                _logger.LogWarning("Invalid busId provided: {BusId}", busId);
                return new ApiResult<List<StudentInVehicleDto>>
                {
                    Success = false,
                    Message = "Invalid bus ID provided",
                    StatusCode = "400"
                };
            }

            // Get vehicle details with route information
            var vehicle = await _context.vehicles
                .AsNoTracking()
                .Where(v => v.Id == busId)
                .Select(v => new
                {
                    v.vehicleNumber,
                    RouteId = v.BusRoutes != null && v.BusRoutes.Any()
                        ? v.BusRoutes.FirstOrDefault()!.RouteId
                        : (int?)null
                })
                .FirstOrDefaultAsync(cancellationToken);

            if (vehicle == null)
            {
                _logger.LogWarning("Vehicle not found for BusId: {BusId}", busId);
                return new ApiResult<List<StudentInVehicleDto>>
                {
                    Success = false,
                    Message = "Vehicle not found",
                    StatusCode = "404"
                };
            }

            if (!vehicle.RouteId.HasValue)
            {
                _logger.LogWarning("No route assigned to vehicle. BusId: {BusId}, VehicleNumber: {VehicleNumber}",
                    busId, vehicle.vehicleNumber);

                return new ApiResult<List<StudentInVehicleDto>>
                {
                    Success = true,
                    Message = "No route assigned to this vehicle",
                    Data = new List<StudentInVehicleDto>(),
                    StatusCode = "200"
                };
            }

            // Get students assigned to this vehicle's route
            var students = await _context.StudentTransportAllocations
                .AsNoTracking()
                .Include(sta => sta.Student)
                    .ThenInclude(s => s.ParentStudents!)
                        .ThenInclude(ps => ps.Parent)
                .Include(sta => sta.Student.Class)
                .Include(sta => sta.Student.Division)
                .Where(sta => sta.BusRouteId == vehicle.RouteId.Value && sta.IsActive)
                .Select(sta => new
                {
                    sta.Student.StudentId,
                    sta.Student.FirstName,
                    sta.Student.MiddelName,
                    sta.Student.LastName,
                    sta.Student.ProfileImageName,
                    sta.Student.RollNo,
                    ClassName = sta.Student.Class!.Name,
                    DivisionName = sta.Student.Division!.Name,
                    ContactNumber = sta.Student.ParentStudents!.FirstOrDefault()!.Parent!.PhoneNumber
                })
                .ToListAsync(cancellationToken);

            if (!students.Any())
            {
                _logger.LogInformation("No students found for BusId: {BusId}, RouteId: {RouteId}",
                    busId, vehicle.RouteId);

                return new ApiResult<List<StudentInVehicleDto>>
                {
                    Success = true,
                    Message = "No students assigned to this vehicle route",
                    Data = new List<StudentInVehicleDto>(),
                    StatusCode = "200"
                };
            }

            var studentIds = students.Select(s => s.StudentId).ToList();
            _logger.LogDebug("Found {StudentCount} students for BusId: {BusId}", students.Count, busId);

            // Get student RFID mappings
            var studentRfids = await _context.StudentRFIDs
                .AsNoTracking()
                .Where(sr => studentIds.Contains(sr.StudentId))
                .ToDictionaryAsync(sr => sr.StudentId, sr => sr.StudentRFIDNumber.PadLeft(10, '0'), cancellationToken);

            _logger.LogDebug("Found {RfidCount} RFID mappings for {StudentCount} students",
                studentRfids.Count, students.Count);

            // Get latest swipe data from SocketPushEvents for students with RFID cards
            var rfidNumbers = studentRfids.Values.ToList();
            var latestSwipes = new Dictionary<string, SwipeDataDto>();

            if (rfidNumbers.Any())
            {
                // Get current date range for filtering
                var currentDate = DateTime.UtcNow.Date;
                var startOfDay = currentDate;
                var endOfDay = currentDate.AddDays(1);
                var allSwipes = await _context.SocketPushEvents
                    .AsNoTracking()
                    .Where(spe => rfidNumbers.Contains(spe.Rfid) && 
                                 spe.IsSwiped && 
                                 spe.Timestamp >= startOfDay && 
                                 spe.Timestamp < endOfDay)
                    .OrderByDescending(spe => spe.Timestamp)
                    .Select(spe => new SwipeDataDto
                    {
                        Rfid = spe.Rfid!,
                        Timestamp = spe.Timestamp.DateTime,
                        IsSwiped = spe.IsSwiped,
                        Latitude = decimal.Parse(spe.Latitude.ToString()),
                        Longitude = decimal.Parse(spe.Longitude.ToString()),
                        Speed = spe.Speed,
                        HasValidLocation = decimal.Parse(spe.Latitude.ToString()) != 0 && decimal.Parse(spe.Longitude.ToString()) != 0,
                        UniqueId = spe.UniqueId,
                        DeviceId = long.Parse(spe.DeviceId.ToString())
                    })
                    .ToListAsync(cancellationToken);

                // Group in memory to get latest swipe per RFID
                latestSwipes = allSwipes
                    .GroupBy(spe => spe.Rfid)
                    .Select(g => g.First()) // Already ordered by Timestamp descending
                    .ToDictionary(spe => spe.Rfid, spe => spe);

                _logger.LogDebug("Found {SwipeCount} recent swipes for {RfidCount} RFID cards on {CurrentDate}",
                    latestSwipes.Count, rfidNumbers.Count, currentDate.ToString("yyyy-MM-dd"));
            }

            // Build result with swipe data
            var result = students.Select(student =>
            {
                var hasRfid = studentRfids.TryGetValue(student.StudentId, out var rfidNumber);
                SwipeDataDto? swipeData = null;
                var hasSwipeData = hasRfid && !string.IsNullOrEmpty(rfidNumber) && latestSwipes.TryGetValue(rfidNumber, out swipeData);

                return new StudentInVehicleDto
                {
                    StudentId = student.StudentId,
                    FirstName = student.FirstName,
                    MiddleName = student.MiddelName ?? string.Empty,
                    LastName = student.LastName,
                    ProfileImageName = !string.IsNullOrEmpty(student.ProfileImageName)
                        ? student.ProfileImageName
                        : null,
                    RollNo = student.RollNo,
                    ClassName = student.ClassName,
                    DivisionName = student.DivisionName,
                    ContactNumber = student.ContactNumber ?? string.Empty,
                    RfidNumber = rfidNumber ?? string.Empty,
                    SwipedData = hasSwipeData && swipeData != null ? new StudentSwipeDataDto
                    {
                        LastSwipeTime = swipeData.Timestamp,
                        IsSwiped = swipeData.IsSwiped,
                        Latitude = swipeData.HasValidLocation ? swipeData.Latitude : null,
                        Longitude = swipeData.HasValidLocation ? swipeData.Longitude : null,
                        Speed = swipeData.Speed,
                        UniqueId = swipeData.UniqueId,
                        DeviceId = swipeData.DeviceId
                    } : new StudentSwipeDataDto
                    {
                        LastSwipeTime = null,
                        IsSwiped = false,
                        Latitude = null,
                        Longitude = null,
                        Speed = 0,
                        UniqueId = string.Empty,
                        DeviceId = 0
                    }
                };
            }).ToList();

            stopwatch.Stop();

            var swipedCount = result.Count(r => r.SwipedData.IsSwiped);
            var notSwipedCount = result.Count - swipedCount;

            _logger.LogInformation("Successfully retrieved {TotalStudents} students for BusId: {BusId} in {ElapsedMs}ms. " +
                "Swiped: {SwipedCount}, Not Swiped: {NotSwipedCount}, Vehicle: {VehicleNumber}",
                result.Count, busId, stopwatch.ElapsedMilliseconds, swipedCount, notSwipedCount, vehicle.vehicleNumber);

            return new ApiResult<List<StudentInVehicleDto>>
            {
                Success = true,
                Message = $"Retrieved {result.Count} students for vehicle {vehicle.vehicleNumber}",
                Data = result,
                StatusCode = "200"
            };
        }
        catch (OperationCanceledException)
        {
            stopwatch.Stop();
            _logger.LogWarning("Request cancelled for BusId: {BusId} after {ElapsedMs}ms",
                busId, stopwatch.ElapsedMilliseconds);

            return new ApiResult<List<StudentInVehicleDto>>
            {
                Success = false,
                Message = "Request was cancelled",
                StatusCode = "499"
            };
        }
        catch (Exception ex)
        {
            stopwatch.Stop();
            _logger.LogError(ex, "Error retrieving students for BusId: {BusId} after {ElapsedMs}ms",
                busId, stopwatch.ElapsedMilliseconds);

            return new ApiResult<List<StudentInVehicleDto>>
            {
                Success = false,
                Message = "An error occurred while retrieving students",
                Errors = new[] { ex.Message },
                StatusCode = "500"
            };
        }
    }
}
