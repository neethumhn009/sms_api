using DocumentFormat.OpenXml.InkML;
using Microsoft.EntityFrameworkCore;
using SMSystem.Entity.DatabaseContext;
using SMSystem.Entity.ModelDTO.BusJourneyConfigDto;
using SMSystem.Entity.ModelDTO.GpsDTO;
using SMSystem.Entity.Models.TransportationModels;
using SMSystem.Services.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Services.Repository
{
    public class TransportAttendanceTrackerRepository: TransportAttendanceTrackerInterface
    {
        private readonly IGPS _gpsRepo;
        private readonly BusJourneyConfigInterface _journeyRepo;
        private readonly ApplicationDbContext _context;


        public TransportAttendanceTrackerRepository(ApplicationDbContext context,IGPS gpsRepo, BusJourneyConfigInterface journeyRepo)
        {
            _gpsRepo = gpsRepo;
            _journeyRepo = journeyRepo;
            _context = context;

        }



        public async Task<AttendanceStatusResponseDto> GetAttendanceStatusAsync(string rfid, DateTime date)
        {
            var allConfigs = await _context.BusJourneyConfigs.ToListAsync();
            var todayDayName = date.DayOfWeek.ToString();

            var config = allConfigs
                .Where(cfg => cfg.Days != null && cfg.Days.Split(',').Any(d => d.Trim().Equals(todayDayName, StringComparison.OrdinalIgnoreCase)))
                .OrderByDescending(cfg => cfg.CreatedAt)
                .FirstOrDefault();

            if (config == null)
            {
                return new AttendanceStatusResponseDto
                {
                    RFIDNumber = rfid,
                    StudentName = string.Empty,
                    Date = date,
                    Status = "Not Onboarded"
                };
            }

            var allSwipes = await _gpsRepo.GetSwipedGpsDataAsync();

            var studentSwipes = allSwipes
                .Where(g => g.CardNumber == rfid &&
                            DateTime.TryParse(g.LocalTime, out var parsed) &&
                            parsed.Date == date.Date)
                .Select(g =>
                {
                    DateTime.TryParse(g.LocalTime, out var parsed);
                    return new { Gps = g, ParsedTime = parsed };
                })
                .ToList();

            // Fetch Student Name via RFID
            var studentNameFromDb = await _context.StudentRFIDs
                .Where(s => s.StudentRFIDNumber == rfid)
                .Select(s => s.Student != null
                    ? s.Student.FirstName + " " + s.Student.LastName
                    : "")
                .FirstOrDefaultAsync();

            if (!studentSwipes.Any())
            {
                return new AttendanceStatusResponseDto
                {
                    RFIDNumber = rfid,
                    StudentName = studentNameFromDb,
                    Date = date,
                    Status = "NotOnboarded"
                };
            }

            var morningSwipe = studentSwipes
                .Where(x => x.ParsedTime.TimeOfDay >= config.MorningFromTime &&
                            x.ParsedTime.TimeOfDay <= config.MorningToTime)
                .OrderBy(x => x.ParsedTime)
                .FirstOrDefault();

            var eveningSwipe = studentSwipes
                .Where(x => x.ParsedTime.TimeOfDay >= config.EveningFromTime &&
                            x.ParsedTime.TimeOfDay <= config.EveningToTime)
                .OrderBy(x => x.ParsedTime)
                .FirstOrDefault();

            string status;
            if (morningSwipe != null && eveningSwipe != null)
                status = "Onboarded";
            else if (morningSwipe != null || eveningSwipe != null)
                status = "Partially Present";
            else
                status = "NotOnboarded";

            return new AttendanceStatusResponseDto
            {
                RFIDNumber = rfid,
                StudentName = studentNameFromDb,
                Date = date,
                Status = status,

                MorningTimestamp = morningSwipe?.Gps.Timestamp,
                MorningLatitude = morningSwipe?.Gps.Latitude,
                MorningLongitude = morningSwipe?.Gps.Longitude,
                MorningLocalTime = morningSwipe?.Gps.LocalTime,
                MorningDeviceIMEI = morningSwipe?.Gps.DeviceIMEINumber,
                EveningDeviceIMEI = eveningSwipe?.Gps.DeviceIMEINumber,

                EveningTimestamp = eveningSwipe?.Gps.Timestamp,
                EveningLatitude = eveningSwipe?.Gps.Latitude,
                EveningLocalTime = eveningSwipe?.Gps.LocalTime,
                EveningLongitude = eveningSwipe?.Gps.Longitude,
            };
        }

        public async Task<List<BulkAttendanceStatusDto>> GetAllAttendanceStatusForDateAsync(DateTime date)
        {
            var configs = await _context.BusJourneyConfigs.ToListAsync();
            var todayDayName = date.DayOfWeek.ToString();

            var config = configs
                .Where(cfg => cfg.Days != null && cfg.Days.Split(',').Any(d => d.Trim().Equals(todayDayName, StringComparison.OrdinalIgnoreCase)))
                .OrderByDescending(cfg => cfg.CreatedAt)
                .FirstOrDefault();

            if (config == null)
            {
                return new List<BulkAttendanceStatusDto>(); // No config for the day
            }

            var allSwipes = await _gpsRepo.GetSwipedGpsDataAsync();

            var swipesForDate = allSwipes
                .Where(g =>
                    DateTime.TryParse(g.LocalTime, out var parsed) &&
                    parsed.Date == date.Date)
                .Select(g =>
                {
                    DateTime.TryParse(g.LocalTime, out var parsed);
                    return new { Gps = g, ParsedTime = parsed };
                })
                .ToList();

            var rfids = swipesForDate.Select(x => x.Gps.CardNumber).Distinct().ToList();

            var rfidStudentMap = await _context.StudentRFIDs
                .Where(s => rfids.Contains(s.StudentRFIDNumber))
                .Include(s => s.Student)
                .ToListAsync();

            var resultList = new List<BulkAttendanceStatusDto>();

            foreach (var rfid in rfids)
            {
                var studentSwipeData = swipesForDate.Where(x => x.Gps.CardNumber == rfid).ToList();

                var morningSwipe = studentSwipeData
                    .Where(x => x.ParsedTime.TimeOfDay >= config.MorningFromTime &&
                                x.ParsedTime.TimeOfDay <= config.MorningToTime)
                    .OrderBy(x => x.ParsedTime)
                    .FirstOrDefault();

                var eveningSwipe = studentSwipeData
                    .Where(x => x.ParsedTime.TimeOfDay >= config.EveningFromTime &&
                                x.ParsedTime.TimeOfDay <= config.EveningToTime)
                    .OrderBy(x => x.ParsedTime)
                    .FirstOrDefault();

                var studentName = rfidStudentMap
                    .FirstOrDefault(s => s.StudentRFIDNumber == rfid)?.Student is { } student
                    ? student.FirstName + " " + student.LastName
                    : "";

                var status = (morningSwipe != null && eveningSwipe != null) ? "Onboarded"
                           : (morningSwipe != null || eveningSwipe != null) ? "Partially Present"
                           : "NotOnboarded";

                resultList.Add(new BulkAttendanceStatusDto
                {
                    RFIDNumber = rfid,
                    StudentName = studentName,
                    Date = date,
                    Status = status,

                    MorningTimestamp = morningSwipe?.Gps.Timestamp,
                    MorningLatitude = morningSwipe?.Gps.Latitude,
                    MorningLongitude = morningSwipe?.Gps.Longitude,
                    MorningDeviceIMEI = morningSwipe?.Gps.DeviceIMEINumber,

                    EveningTimestamp = eveningSwipe?.Gps.Timestamp,
                    EveningLatitude = eveningSwipe?.Gps.Latitude,
                    EveningLongitude = eveningSwipe?.Gps.Longitude,
                    EveningDeviceIMEI = eveningSwipe?.Gps.DeviceIMEINumber
                });
            }

            return resultList;
        }


        public async Task<List<AttendanceResponseDto>> GetAttendanceByVehicleAsync(int vehicleId, DateTime date)
        {
            // Step 1: Get the IMEI(s) of the vehicle
            var imeis = await _context.DeviceManagement
                .Where(d => d.VehicleId == vehicleId)
                .Select(d => d.IMEI)
                .ToListAsync();

            if (imeis == null || imeis.Count == 0)
                return new List<AttendanceResponseDto>(); // No devices assigned

            // Step 2: Get Bus Journey Config for the day
            var configs = await _context.BusJourneyConfigs.ToListAsync();
            var dayName = date.DayOfWeek.ToString();

            var config = configs
                .Where(cfg => cfg.Days != null && cfg.Days.Split(',').Any(d => d.Trim().Equals(dayName, StringComparison.OrdinalIgnoreCase)))
                .OrderByDescending(cfg => cfg.CreatedAt)
                .FirstOrDefault();

            if (config == null)
                return new List<AttendanceResponseDto>(); // Not onboarded

            // Step 3: Get GPS Swipes from the IMEIs and date
            var allSwipes = await _gpsRepo.GetSwipedGpsDataAsync();

            var filteredSwipes = allSwipes
                .Where(g => imeis.Contains(g.DeviceIMEINumber) &&
                            DateTime.TryParse(g.LocalTime, out var parsed) &&
                            parsed.Date == date.Date)
                .Select(g =>
                {
                    DateTime.TryParse(g.LocalTime, out var parsed);
                    return new { Gps = g, ParsedTime = parsed };
                })
                .ToList();

            var rfids = filteredSwipes.Select(x => x.Gps.CardNumber).Distinct().ToList();

            // Step 4: Map RFID to Student and include related data
            var rfidStudentMap = await _context.StudentRFIDs
                .Where(s => rfids.Contains(s.StudentRFIDNumber))
                .Include(s => s.Student)
                    .ThenInclude(st => st.Class)
                .Include(s => s.Student)
                    .ThenInclude(st => st.Division)
                .Include(s => s.Student)
                    .ThenInclude(st => st.StudentTransportAllocations)
                    .ThenInclude(p => p.BusRoutes)
                .ToListAsync();

            // Get parent phones using ParentStudent junction
            var studentIds = rfidStudentMap.Select(x => x.StudentId).ToList();

            var parentPhones = await (from ps in _context.ParentStudents
                                      join p in _context.Parents on ps.ParentId equals p.Id
                                      where studentIds.Contains(ps.StudentId)
                                      select new { ps.StudentId, p.PhoneNumber }).ToListAsync();

            // Step 5: Build response
            var resultList = new List<AttendanceResponseDto>();

            foreach (var rfid in rfids)
            {
                var studentRfidData = rfidStudentMap.FirstOrDefault(s => s.StudentRFIDNumber == rfid);
                var student = studentRfidData?.Student;

                if (student == null)
                    continue;

                var studentSwipeData = filteredSwipes.Where(x => x.Gps.CardNumber == rfid).ToList();

                var morningSwipe = studentSwipeData
                    .Where(x => x.ParsedTime.TimeOfDay >= config.MorningFromTime &&
                                x.ParsedTime.TimeOfDay <= config.MorningToTime)
                    .OrderBy(x => x.ParsedTime)
                    .FirstOrDefault();

                var eveningSwipe = studentSwipeData
                    .Where(x => x.ParsedTime.TimeOfDay >= config.EveningFromTime &&
                                x.ParsedTime.TimeOfDay <= config.EveningToTime)
                    .OrderBy(x => x.ParsedTime)
                    .FirstOrDefault();

                var status = (morningSwipe != null && eveningSwipe != null) ? "Onboarded"
                           : (morningSwipe != null || eveningSwipe != null) ? "Partially Present"
                           : "NotOnboarded";

                var parentPhone = parentPhones.FirstOrDefault(p => p.StudentId == student.StudentId)?.PhoneNumber ?? "";

                resultList.Add(new AttendanceResponseDto
                {
                    RFIDNumber = rfid,
                    StudentName = $"{student.FirstName} {student.LastName}",
                    Date = date,
                    Status = status,

                    MorningTimestamp = morningSwipe?.Gps.Timestamp,
                    MorningLatitude = morningSwipe?.Gps.Latitude,
                    MorningLongitude = morningSwipe?.Gps.Longitude,
                    MorningDeviceIMEI = morningSwipe?.Gps.DeviceIMEINumber,

                    EveningTimestamp = eveningSwipe?.Gps.Timestamp,
                    EveningLatitude = eveningSwipe?.Gps.Latitude,
                    EveningLongitude = eveningSwipe?.Gps.Longitude,
                    EveningDeviceIMEI = eveningSwipe?.Gps.DeviceIMEINumber,

                    // Newly added fields
                    ClassName = student.Class?.Name,
                    DivisionName = student.Division?.Name,
                    StudentPic = student.ProfileImageName,
                    RouteName = student.StudentTransportAllocations?.BusRoutes.RouteName,
                    ParentPhone = parentPhone
                });
            }

            return resultList;
        }


        public async Task<List<AttendanceStatusResponseDto>> GetAttendanceByVehicleMonthAsync(int vehicleId, int month, int year)
        {
            var imeis = await _context.DeviceManagement
                .Where(d => d.VehicleId == vehicleId)
                .Select(d => d.IMEI)
                .ToListAsync();

            if (imeis == null || !imeis.Any())
                return new List<AttendanceStatusResponseDto>();

            // Get all days in the month
            var daysInMonth = DateTime.DaysInMonth(year, month);
            var attendanceList = new List<AttendanceStatusResponseDto>();

            // Preload all configs (assuming configs don't change per day)
            var configs = await _context.BusJourneyConfigs.ToListAsync();

            // Preload all GPS swipes once
            var allSwipes = await _gpsRepo.GetSwipedGpsDataAsync();

            // Preload RFID-to-student map
            var allRfids = allSwipes
                .Where(s => imeis.Contains(s.DeviceIMEINumber))
                .Select(s => s.CardNumber)
                .Distinct()
                .ToList();

            var rfidStudentMap = await _context.StudentRFIDs
                .Where(s => allRfids.Contains(s.StudentRFIDNumber))
                .Include(s => s.Student)
                .ToListAsync();

            for (int day = 1; day <= daysInMonth; day++)
            {
                var currentDate = new DateTime(year, month, day);
                var dayName = currentDate.DayOfWeek.ToString();

                var config = configs
                    .Where(cfg => cfg.Days != null && cfg.Days.Split(',').Any(d => d.Trim().Equals(dayName, StringComparison.OrdinalIgnoreCase)))
                    .OrderByDescending(cfg => cfg.CreatedAt)
                    .FirstOrDefault();

                if (config == null) continue;

                var filteredSwipes = allSwipes
                    .Where(g => imeis.Contains(g.DeviceIMEINumber) &&
                                DateTime.TryParse(g.LocalTime, out var parsed) &&
                                parsed.Date == currentDate.Date)
                    .Select(g =>
                    {
                        DateTime.TryParse(g.LocalTime, out var parsed);
                        return new { Gps = g, ParsedTime = parsed };
                    })
                    .ToList();

                var rfids = filteredSwipes.Select(x => x.Gps.CardNumber).Distinct().ToList();

                foreach (var rfid in rfids)
                {
                    var studentSwipeData = filteredSwipes.Where(x => x.Gps.CardNumber == rfid).ToList();

                    var morningSwipe = studentSwipeData
                        .Where(x => x.ParsedTime.TimeOfDay >= config.MorningFromTime &&
                                    x.ParsedTime.TimeOfDay <= config.MorningToTime)
                        .OrderBy(x => x.ParsedTime)
                        .FirstOrDefault();

                    var eveningSwipe = studentSwipeData
                        .Where(x => x.ParsedTime.TimeOfDay >= config.EveningFromTime &&
                                    x.ParsedTime.TimeOfDay <= config.EveningToTime)
                        .OrderBy(x => x.ParsedTime)
                        .FirstOrDefault();

                    var studentName = rfidStudentMap
                        .FirstOrDefault(s => s.StudentRFIDNumber == rfid)?.Student is { } student
                        ? student.FirstName + " " + student.LastName
                        : "";

                    var status = (morningSwipe != null && eveningSwipe != null) ? "Onboarded"
                               : (morningSwipe != null || eveningSwipe != null) ? "Partially Present"
                               : "NotOnboarded";

                    attendanceList.Add(new AttendanceStatusResponseDto
                    {
                        RFIDNumber = rfid,
                        StudentName = studentName,
                        Date = currentDate,
                        Status = status,

                        MorningTimestamp = morningSwipe?.Gps.Timestamp,
                        MorningLatitude = morningSwipe?.Gps.Latitude,
                        MorningLongitude = morningSwipe?.Gps.Longitude,
                        MorningDeviceIMEI = morningSwipe?.Gps.DeviceIMEINumber,
                        EveningDeviceIMEI = eveningSwipe?.Gps.DeviceIMEINumber,

                        EveningTimestamp = eveningSwipe?.Gps.Timestamp,
                        EveningLatitude = eveningSwipe?.Gps.Latitude,
                        EveningLongitude = eveningSwipe?.Gps.Longitude,
                    });
                }
            }

            return attendanceList;
        }

        public async Task<List<AttendanceStatusResponseDto>> GetFilteredAttendanceByVehicleMonthAsync(
    int vehicleId, int? month, int? year, int? classId, int? divisionId)
        {
            var imeis = await _context.DeviceManagement
                .Where(d => d.VehicleId == vehicleId)
                .Select(d => d.IMEI)
                .ToListAsync();

            if (!imeis.Any())
                return new List<AttendanceStatusResponseDto>();

            var allSwipes = await _gpsRepo.GetSwipedGpsDataAsync();

            var filteredSwipesAll = allSwipes
                .Where(s => imeis.Contains(s.DeviceIMEINumber) &&
                            DateTime.TryParse(s.LocalTime, out _))
                .Select(s => new
                {
                    Gps = s,
                    ParsedTime = DateTime.Parse(s.LocalTime)
                })
                .ToList();

            // Apply month/year filter if provided
            if (month.HasValue && year.HasValue)
            {
                filteredSwipesAll = filteredSwipesAll
                    .Where(s => s.ParsedTime.Month == month && s.ParsedTime.Year == year)
                    .ToList();
            }

            var allRfids = filteredSwipesAll
                .Select(s => s.Gps.CardNumber)
                .Distinct()
                .ToList();

            var rfidStudentMapQuery = _context.StudentRFIDs
                .Where(s => allRfids.Contains(s.StudentRFIDNumber))
                .Include(s => s.Student)
                .ThenInclude(st => st.Class)
                .AsQueryable();

            if (classId.HasValue)
                rfidStudentMapQuery = rfidStudentMapQuery.Where(s => s.Student.ClassId == classId.Value);

            if (divisionId.HasValue)
                rfidStudentMapQuery = rfidStudentMapQuery.Where(s => s.Student.DivisionId == divisionId.Value);

            var rfidStudentMap = await rfidStudentMapQuery.ToListAsync();

            var configs = await _context.BusJourneyConfigs.ToListAsync();

            var groupedByDate = filteredSwipesAll
                .GroupBy(s => s.ParsedTime.Date)
                .OrderByDescending(g => g.Key) // latest dates first
                .ToList();

            var attendanceList = new List<AttendanceStatusResponseDto>();

            foreach (var dateGroup in groupedByDate)
            {
                var currentDate = dateGroup.Key;
                var dayName = currentDate.DayOfWeek.ToString();

                var config = configs
                    .Where(cfg => cfg.Days != null && cfg.Days.Split(',').Any(d => d.Trim().Equals(dayName, StringComparison.OrdinalIgnoreCase)))
                    .OrderByDescending(cfg => cfg.CreatedAt)
                    .FirstOrDefault();

                if (config == null) continue;

                var swipesToday = dateGroup.ToList();
                var rfidsToday = swipesToday.Select(x => x.Gps.CardNumber).Distinct().ToList();

                foreach (var studentRfid in rfidStudentMap)
                {
                    var rfid = studentRfid.StudentRFIDNumber;
                    var student = studentRfid.Student;

                    var studentSwipeData = swipesToday
                        .Where(x => x.Gps.CardNumber == rfid)
                        .ToList();

                    var morningSwipe = studentSwipeData
                        .Where(x => x.ParsedTime.TimeOfDay >= config.MorningFromTime &&
                                    x.ParsedTime.TimeOfDay <= config.MorningToTime)
                        .OrderBy(x => x.ParsedTime)
                        .FirstOrDefault();

                    var eveningSwipe = studentSwipeData
                        .Where(x => x.ParsedTime.TimeOfDay >= config.EveningFromTime &&
                                    x.ParsedTime.TimeOfDay <= config.EveningToTime)
                        .OrderBy(x => x.ParsedTime)
                        .FirstOrDefault();

                    string status = (morningSwipe != null && eveningSwipe != null) ? "Onboarded"
                                  : (morningSwipe != null || eveningSwipe != null) ? "Partially Present"
                                  : "NotOnboarded";

                    attendanceList.Add(new AttendanceStatusResponseDto
                    {
                        RFIDNumber = rfid,
                        StudentName = $"{student.FirstName} {student.MiddelName} {student.LastName}".Replace("  ", " ").Trim(),
                        Date = currentDate,
                        Status = status,

                        MorningTimestamp = morningSwipe?.Gps.Timestamp,
                        MorningLocalTime = morningSwipe?.Gps.LocalTime,
                        MorningLatitude = morningSwipe?.Gps.Latitude,
                        MorningLongitude = morningSwipe?.Gps.Longitude,
                        MorningDeviceIMEI = morningSwipe?.Gps.DeviceIMEINumber,

                        EveningTimestamp = eveningSwipe?.Gps.Timestamp,
                        EveningLocalTime = eveningSwipe?.Gps.LocalTime,
                        EveningLatitude = eveningSwipe?.Gps.Latitude,
                        EveningLongitude = eveningSwipe?.Gps.Longitude,
                        EveningDeviceIMEI = eveningSwipe?.Gps.DeviceIMEINumber
                    });
                }

            }

            return attendanceList;
        }





    }
}
