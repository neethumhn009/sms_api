using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using SMSystem.Entity.DatabaseContext;
using SMSystem.Entity.ModelDTO.GpsDTO;
using SMSystem.Entity.Models.TransportationModels;
using SMSystem.Services.Interfaces;

namespace SMSystem.Services.Repository
{
    public class GPSRepository : IGPS
    {

        private readonly ApplicationDbContext _context;
        private readonly ILogger<GPSRepository> _logger;
        public GPSRepository(ApplicationDbContext context, ILogger<GPSRepository> logger)
        {
            _context = context;
            _logger = logger;
        }

        public async Task<List<GetStudentLocationDto>> GetCurrentBusLocationByStudentAsync(int studentId)
        {
            // Efficiently fetch the RFID and related student details in a single query using Join or Include
            var studentLocation = await _context.StudentRFIDs
                .Include(sr => sr.Student.Class)
                .Include(sr => sr.Student.Division)
                .Where(sr => sr.StudentId == studentId)
                .Select(sr => new
                {
                    StudentRfid = sr.StudentRFIDNumber.PadLeft(10, '0'), // Pad RFID number
                    sr.StudentId,
                    sr.Student.FirstName,
                    sr.Student.LastName,
                    sr.Student.RollNo,
                    ClassName = sr.Student.Class.Name,
                    DivisionName = sr.Student.Division.Name
                })
                .FirstOrDefaultAsync();

            if (studentLocation == null)
            {
                throw new Exception("Student has no RFID or Student not found.");
            }

            _logger.LogInformation($"Student RFID: {studentLocation.StudentRfid}");

            // Get all GPS data matching the RFID number
            var gpsData = await _context.GPSDatas
                .Where(g => g.RFIDNumber == studentLocation.StudentRfid)
                .ToListAsync();

            // Get the current date
            var currentDate = new DateTime(2024, 12, 23);

            // Filter GPS data on the client side
            var currentLocations = gpsData
              .Where(g => DateTime.TryParse(g.LocalTime, out var parsedTimestamp) && parsedTimestamp.Date == currentDate.Date)
              .Select(g => new GetStudentLocationDto
              {
                  StudentId = studentLocation.StudentId,
                  FirstName = studentLocation.FirstName,
                  LastName = studentLocation.LastName,
                  RollNo = studentLocation.RollNo,
                  ClassName = studentLocation.ClassName,
                  Division = studentLocation.DivisionName,
                  Latitude = g.Latitude,
                  Longitude = g.Longitude,
                  Timestamp = g.Timestamp,
                  LocalTime = g.LocalTime,
                  BusImie = g.DeviceIMIENumber,
                  IsSwiped = g.IsSwiped,

              })
              .ToList();

            if (!currentLocations.Any())
            {
                throw new Exception("No location data found for the student on the current date.");
            }

            _logger.LogInformation($"Retrieved {currentLocations.Count} location entries for the student.");

            return currentLocations;
        }

        public async Task<GPSData?> GetLatestGpsAsync()
        {
            GPSData? gPSData = await _context.GPSDatas
                .OrderByDescending(g => g.Timestamp)
                .FirstOrDefaultAsync();

            if (gPSData == null)
                return null;

            return gPSData;
        }

        public async Task<IEnumerable<GetSwipedGPSDto>> GetSwipedGpsDataAsync()
        {
            try
            {
                // Fetch swiped GPS data from the database
                var swipedData = await _context.GPSDatas
                    .Where(g => g.IsSwiped)
                    .Select(g => new
                    {
                        g.DeviceIMIENumber,
                        g.RFIDNumber,
                        g.IsSwiped,
                        g.Latitude,
                        g.Longitude,
                        g.ActivityStatus,
                        g.Timestamp,
                        g.LocalTime
                    })
                    .ToListAsync(); // Fetch all data asynchronously

                if (!swipedData.Any()) return Enumerable.Empty<GetSwipedGPSDto>();

                // Extract and normalize RFID numbers in-memory
                var rfidNumbers = swipedData
                    .Where(g => !string.IsNullOrEmpty(g.RFIDNumber))
                    .Select(g => g.RFIDNumber.TrimStart('0'))
                    .ToHashSet(); // Use HashSet for fast lookup

                if (!rfidNumbers.Any()) return Enumerable.Empty<GetSwipedGPSDto>();

                // Fetch StudentRFID data and store in a dictionary
                var studentDataList = await _context.StudentRFIDs
                    .Where(sr => rfidNumbers.Contains(sr.StudentRFIDNumber)) // Keep this within the SQL query
                    .Select(sr => new
                    {
                        sr.StudentRFIDNumber,
                        StudentName = sr.Student != null ? sr.Student.FirstName + " " + sr.Student.LastName : string.Empty,
                        ClassName = sr.Student != null && sr.Student.Class != null ? sr.Student.Class.Name : string.Empty,
                        DivisionName = sr.Student != null && sr.Student.Class != null && sr.Student.Class.Divisions.Any()
                            ? sr.Student.Class.Divisions.FirstOrDefault().Name
                            : string.Empty
                    })
                    .ToListAsync(); // Fetch the list asynchronously

                // Convert list to dictionary in-memory after async operation
                var studentData = studentDataList
                    .ToDictionary(sr => sr.StudentRFIDNumber.TrimStart('0'));

                // Merge GPS data with matching student data
                var result = swipedData
                    .Select(gps => new GetSwipedGPSDto
                    {
                        DeviceIMEINumber = gps.DeviceIMIENumber,
                        CardNumber = gps.RFIDNumber ?? string.Empty, // Ensure non-null RFIDNumber
                        IsSwiped = gps.IsSwiped,
                        Latitude = gps.Latitude,
                        Longitude = gps.Longitude,
                        ActivityStatus = gps.ActivityStatus ?? string.Empty, // Ensure non-null ActivityStatus
                        Timestamp = gps.Timestamp ?? "N/A",
                        LocalTime = gps.LocalTime ?? string.Empty,
                        StudentData = studentData.TryGetValue(gps.RFIDNumber?.TrimStart('0') ?? "", out var student) && student != null
                            ? new GPSStudentData
                            {
                                StudentName = student.StudentName ?? string.Empty,
                                Class = student.ClassName ?? string.Empty,
                                Division = student.DivisionName ?? string.Empty
                            }
                            : null // If no student data found, return null
                    })
                    .OrderByDescending(gps => gps.Timestamp) // Sort properly
                    .ThenByDescending(gps => gps.LocalTime) // Sort by local time if timestamps are equal
                    .ToList();

                return result;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error in GetSwipedGpsDataAsync: {ex.Message}");
                return Enumerable.Empty<GetSwipedGPSDto>();
            }
        }


    }
}
