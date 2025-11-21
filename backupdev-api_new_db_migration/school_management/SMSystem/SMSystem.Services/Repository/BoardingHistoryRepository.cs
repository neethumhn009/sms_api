using Microsoft.EntityFrameworkCore;
using SMSystem.Entity.DatabaseContext;
using SMSystem.Entity.ModelDTO.BoardingHistoryDTO;
using SMSystem.Entity.Models.Shared;
using SMSystem.Services.Interfaces;
using System.Globalization;

namespace SMSystem.Services.Repository;

public class BoardingHistoryRepository : IBoardingHistory
{
    private readonly ApplicationDbContext _context;
    public BoardingHistoryRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<ApiResponse?> FilterStudentsBoardingHistoryAsync(
        string? name, string? className, string? DivisionName,
        DateTime? travelDate, TimeSpan? checkTime, TimeSpan? checkOutTime,
        string? boardingPoint1, string? boardingPoint2, string? routeCode,
        string? fleetCode, int schoolId, int pageIndex, int pageSize)
    {
        try
        {
            if (pageIndex < 1) pageIndex = 1;
            if (pageSize <= 0) pageSize = 10;

            var studentsQuery = _context.Students
                .Where(s => s.SchoolId == schoolId && s.IsBusFacilityEnabled)
                .Select(s => new
                {
                    s.StudentId,
                    s.FirstName,
                    s.MiddelName,
                    s.LastName,
                    ClassName = s.Class!.Name,
                    DivisionName = s.Division!.Name
                });
            if (!string.IsNullOrEmpty(name))
            
                studentsQuery = studentsQuery.Where(s =>
                    (s.FirstName + " " + (s.MiddelName ?? "") + " " + s.LastName).Trim().Contains(name) ||
                    (s.FirstName + " " + s.LastName).Trim().Contains(name) ||
                    s.FirstName.Contains(name) ||
                    s.LastName.Contains(name)
                );
            
                // Apply class filter if provided
                if (!string.IsNullOrEmpty(className))
                studentsQuery = studentsQuery.Where(s => s.ClassName.Contains(className));

            // Apply division filter if provided
            if (!string.IsNullOrEmpty(DivisionName))
                studentsQuery = studentsQuery.Where(s => s.DivisionName.Contains(DivisionName));


            var students = await studentsQuery.ToListAsync();
            Console.WriteLine($"Total students found: {students.Count}");
            if (!students.Any()) return new ApiResponse(false, "No students found", null);

            var studentIds = students.Select(s => s.StudentId).ToHashSet();

            // Fetch student transport allocations
            var studentBoardingPoints = await _context.StudentTransportAllocations
                .Where(st => studentIds.Contains(st.StudentId) && st.IsActive)
                .Select(st => new
                {
                    st.StudentId,
                    st.BoardingPoint!.BoardingPointName,
                    RouteNo = st.BusRoutes!.RouteNo ?? "Unknown",
                    FleetCode = st.BusRoutes.VehicleManagement!.vehicleNumber ?? "Unknown",
                    FleetNumber = st.BusRoutes.VehicleManagement!.registrationNumber ?? "Unknown",
                    FleetModel = st.BusRoutes.VehicleManagement!.VehicleModel ?? "Unknown",
                })
                .ToDictionaryAsync(st => st.StudentId);

            // Fetch RFID numbers
            var studentRFIDs = await _context.StudentRFIDs
                .Where(srfid => studentIds.Contains(srfid.StudentId))
                .ToDictionaryAsync(srfid => srfid.StudentId, srfid => srfid.StudentRFIDNumber.PadLeft(10, '0'));

            var rfidNumbers = studentRFIDs.Values.ToHashSet();
            if (!rfidNumbers.Any()) return new ApiResponse(false, "No RFID data found", null);

            // Fetch GPS data for students with valid timestamps
            var gpsQuery = _context.GPSDatas
                .Where(gps => rfidNumbers.Contains(gps.RFIDNumber) && gps.IsSwiped);

            var gpsData = await gpsQuery
                .Select(gps => new { gps.RFIDNumber, gps.Timestamp })
                .ToListAsync();

            // Parse and group GPS timestamps by Student ID and Travel Date
            var gpsEntriesByStudent = gpsData
                .Select(gps =>
                {
                    if (!DateTime.TryParseExact(gps.Timestamp, "yyMMddHHmmss", CultureInfo.InvariantCulture, DateTimeStyles.None, out var parsedDate))
                    {
                        // Log or handle parsing errors if necessary
                        return null;
                    }

                    return new { gps.RFIDNumber, ParsedDate = parsedDate };
                })
                .Where(g => g != null).Where(g => !travelDate.HasValue || g!.ParsedDate.Date == travelDate.Value.Date)
                .GroupBy(g => new { g!.RFIDNumber, Date = g.ParsedDate.Date })
                .ToDictionary(
                    g => g.Key,
                    g => new
                    {
                        FirstSwipe = g.MinBy(e => e!.ParsedDate)?.ParsedDate,
                        LastSwipe = g.MaxBy(e => e!.ParsedDate)?.ParsedDate
                    });

            // Generate boarding history
            var boardingHistoryList = students
            .Select(student =>
            {
                if (!studentRFIDs.TryGetValue(student.StudentId, out var studentRFId) ||
                    !studentBoardingPoints.TryGetValue(student.StudentId, out var pickupPoint))
                    return null;

                var studentGPSData = gpsEntriesByStudent
                    .Where(g => g.Key.RFIDNumber == studentRFId)
                    .OrderByDescending(g => g.Key.Date)
                    .Take(7) // Get the last 7 days
                    .Select(g =>
                    {
                        TimeOnly? firstBoardingTime = g.Value.FirstSwipe.HasValue
                            ? TimeOnly.FromDateTime(g.Value.FirstSwipe.Value)
                            : (TimeOnly?)null;

                        TimeOnly? secondBoardingTime = g.Value.LastSwipe.HasValue
                            ? TimeOnly.FromDateTime(g.Value.LastSwipe.Value)
                            : (TimeOnly?)null;

                        return new BoardingHistoryDto(
                            StudentName: $"{student.FirstName} {student.LastName}",
                            className: student.ClassName,
                            divisionName: student.DivisionName!,
                            TravelDate: DateOnly.FromDateTime(g.Key.Date),
                            FirstBoardingTime: firstBoardingTime,
                            FirstBoardingLocation: pickupPoint.BoardingPointName,
                            SecondBoardingTime: secondBoardingTime,
                            SecondBoardingLocation: pickupPoint.BoardingPointName,
                            RouteCode: pickupPoint.RouteNo,
                            VehicleNumber: pickupPoint.FleetCode,
                            VehicleRegistration: pickupPoint.FleetNumber,
                            VehicleModel: pickupPoint.FleetModel
                        );
                    });

                return studentGPSData;
            })
            .Where(x => x != null)
            .SelectMany(x => x!)
            .ToList();

            // Apply additional filters
            if (!string.IsNullOrEmpty(routeCode))
            {
                var routeCodeLower = routeCode.Trim().ToLower();
                boardingHistoryList = boardingHistoryList
                    .Where(bh => !string.IsNullOrEmpty(bh.RouteCode) &&
                                 bh.RouteCode.Trim().ToLower().Contains(routeCodeLower))
                    .ToList();
            }

            if (!string.IsNullOrEmpty(fleetCode))
            {
                var fleetCodeLower = fleetCode.Trim().ToLower();
                boardingHistoryList = boardingHistoryList
                    .Where(bh => !string.IsNullOrEmpty(bh.VehicleNumber) &&
                                 bh.VehicleNumber.Trim().ToLower().Contains(fleetCodeLower))
                    .ToList();
            }

            if (!string.IsNullOrEmpty(boardingPoint1))
            {
                var bp1Lower = boardingPoint1.Trim().ToLower();
                boardingHistoryList = boardingHistoryList
                    .Where(bh => !string.IsNullOrEmpty(bh.FirstBoardingLocation) &&
                                 bh.FirstBoardingLocation.Trim().ToLower().Contains(bp1Lower))
                    .ToList();
            }

            if (!string.IsNullOrEmpty(boardingPoint2))
            {
                var bp2Lower = boardingPoint2.Trim().ToLower();
                boardingHistoryList = boardingHistoryList
                    .Where(bh => !string.IsNullOrEmpty(bh.SecondBoardingLocation) &&
                                 bh.SecondBoardingLocation.Trim().ToLower().Contains(bp2Lower))
                    .ToList();
            }

            if (checkTime.HasValue)
                boardingHistoryList = boardingHistoryList
                    .Where(bh => bh.FirstBoardingTime.HasValue && 
                            bh.FirstBoardingTime.Value.Hour == checkTime.Value.Hours &&
                            bh.FirstBoardingTime.Value.Minute == checkTime.Value.Minutes
                    ).ToList();

            if (checkOutTime.HasValue)
                boardingHistoryList = boardingHistoryList
                    .Where(bh => bh.SecondBoardingTime.HasValue && 
                            bh.SecondBoardingTime.Value.Hour == checkOutTime.Value.Hours &&
                            bh.SecondBoardingTime.Value.Minute == checkOutTime.Value.Minutes
                    ).ToList();

            // Apply pagination
            var totalPages = (int)Math.Ceiling(boardingHistoryList.Count / (double)pageSize);
            totalPages = totalPages > 0 ? totalPages : 1;

            var totalCount = boardingHistoryList.Count;

            var paginatedList = new PaginatedList<BoardingHistoryDto>(
                boardingHistoryList.Skip((pageIndex - 1) * pageSize).Take(pageSize).ToList(),
                pageIndex,
                totalPages,
                totalCount
            );


            return new ApiResponse(true, "Boarding history retrieved successfully", paginatedList);
        }
        catch (Exception ex)
        {
            return new ApiResponse(false, $"An error occurred: {ex.Message}", null);
        }
    }



    public async Task<ApiResponse> GetAllBoardingHistoryAsync(int schoolId, int pageIndex, int pageSize)
    {
        var students = await _context.Students
            .Where(s => s.SchoolId == schoolId && s.IsBusFacilityEnabled)
            .Select(s => new
            {
                s.StudentId,
                s.FirstName,
                s.LastName,
                ClassName = s.Class!.Name,
                DivisionName = s.Division!.Name
            })
            .ToListAsync();

        if (students.Count <= 0) return new ApiResponse(false, "No students found", null);

        var studentIds = students.Select(s => s.StudentId).ToList();

        // Fetch student transport allocations
        var studentBoardingPoints = await _context.StudentTransportAllocations
            .Where(st => studentIds.Contains(st.StudentId) && st.IsActive)
            .Select(st => new
            {
                st.StudentId,
                st.BoardingPoint!.BoardingPointName,
                RouteNo = st.BusRoutes!.RouteNo ?? "Unknown",
                FleetCode = st.BusRoutes.VehicleManagement!.vehicleNumber ?? "Unknown",
                FleetNumber = st.BusRoutes.VehicleManagement!.registrationNumber ?? "Unknown",
                FleetModel = st.BusRoutes.VehicleManagement!.VehicleModel ?? "Unknown",
            })
            .ToDictionaryAsync(st => st.StudentId);

        // Fetch RFID numbers
        var studentRFIDs = await _context.StudentRFIDs
            .Where(srfid => studentIds.Contains(srfid.StudentId))
            .ToDictionaryAsync(srfid => srfid.StudentId, srfid => srfid.StudentRFIDNumber.PadLeft(10, '0'));

        // Fetch GPS data for the last 30 days
        var gpsData = await _context.GPSDatas
            .Where(gps => studentRFIDs.Values.Contains(gps.RFIDNumber) && gps.IsSwiped)
            .Select(gps => new { gps.RFIDNumber, gps.Timestamp })
            .ToListAsync();

        // Parse GPS timestamps & group by Student ID and Travel Date
        var gpsEntriesByStudent = gpsData
            .Select(gps =>
            {
                var dateFormat = "yyMMddHHmmss";
                if (!DateTime.TryParseExact(gps.Timestamp, dateFormat, CultureInfo.InvariantCulture, DateTimeStyles.None, out var parsedDate))
                    return null;

                return new { RFID = gps.RFIDNumber, ParsedDate = parsedDate };
            })
            .Where(g => g != null)
            .GroupBy(g => new { g!.RFID, Date = g.ParsedDate.Date })
            .ToDictionary(
                g => g.Key,
                g => new
                {
                    FirstSwipe = g.MinBy(e => e!.ParsedDate)?.ParsedDate,  // Earliest swipe
                    LastSwipe = g.MaxBy(e => e!.ParsedDate)?.ParsedDate   // Latest swipe
                });

        // Generate boarding history
        var boardingHistoryList = students
            .SelectMany(student =>
            {
                if (!studentRFIDs.TryGetValue(student.StudentId, out var studentRFId) ||
                    !studentBoardingPoints.TryGetValue(student.StudentId, out var pickupPoint))
                    return Enumerable.Empty<BoardingHistoryDto>();

                var studentGPSData = gpsEntriesByStudent
                    .Where(g => g.Key.RFID == studentRFId)
                    .OrderByDescending(g => g.Key.Date)
                    .Take(7) // Get the last 2 days
                    .Select(g =>
                    {
                        TimeOnly? firstBoardingTime = g.Value.FirstSwipe.HasValue
                            ? TimeOnly.FromDateTime(g.Value.FirstSwipe.Value)
                            : (TimeOnly?)null;

                        TimeOnly? secondBoardingTime = g.Value.LastSwipe.HasValue
                            ? TimeOnly.FromDateTime(g.Value.LastSwipe.Value)
                            : (TimeOnly?)null;

                        return new BoardingHistoryDto(
                            StudentName: $"{student.FirstName} {student.LastName}",
                            className: student.ClassName,
                            divisionName: student.DivisionName!,
                            TravelDate: DateOnly.FromDateTime(g.Key.Date),
                            FirstBoardingTime: firstBoardingTime, // Nullable TimeOnly
                            FirstBoardingLocation: pickupPoint.BoardingPointName,
                            SecondBoardingTime: secondBoardingTime, // Nullable TimeOnly
                            SecondBoardingLocation: pickupPoint.BoardingPointName,
                            RouteCode: pickupPoint.RouteNo,
                            VehicleNumber: pickupPoint.FleetCode,
                            VehicleRegistration: pickupPoint.FleetNumber,
                            VehicleModel: pickupPoint.FleetModel
                        );
                    });

                return studentGPSData;
            })
            .ToList();

        //Apply pagination

        var totalPages = (int)Math.Ceiling(boardingHistoryList.Count / (double)pageSize);
        if (totalPages < 0) totalPages = 0;
        var totalCount = boardingHistoryList.Count;

        var paginatedList = new PaginatedList<BoardingHistoryDto>(
            boardingHistoryList.Skip((pageIndex - 1) * pageSize).Take(pageSize).ToList(),
            pageIndex,
            totalPages,
            totalCount
        );

        return new ApiResponse(true, "Boarding history retrieved successfully ", paginatedList);
    }

    public async Task<ApiResponse?> GetStudentBoardingistoryAsync(int studentId, int schoolId, int pageIndex, int pageSize)
    {
        // Fetch student details, pickup points, and routes
        var studentData = await _context.Students
            .Where(s => s.StudentId == studentId && s.SchoolId == schoolId)
            .Select(s => new
            {
                s.FirstName,
                s.LastName,
                ClassName = s.Class!.Name,
                DivisionName = s.Division!.Name,
                PickupPoint = s.StudentTransportAllocations != null && s.StudentTransportAllocations.IsActive
                    ? new
                    {
                        s.StudentTransportAllocations.BoardingPoint!.BoardingPointName,
                        RouteNo = s.StudentTransportAllocations.BusRoutes!.RouteNo ?? "Unknown",
                        FleetCode = s.StudentTransportAllocations.BusRoutes.VehicleManagement!.vehicleNumber ?? "Unknown"
                    }
                    : null,
                RFIDNumber = s.studentRFIDs.Select(rfid => rfid.StudentRFIDNumber).FirstOrDefault()
            })
            .FirstOrDefaultAsync();
        if (studentData is null)
            return new ApiResponse(false, "Student data not found.", null);

        if (studentData.PickupPoint is null)
            return new ApiResponse(false, "No boarding history found for this student.", null);

        if (string.IsNullOrEmpty(studentData.RFIDNumber))
            return new ApiResponse(false, "RFID not found for student.", null);
        string formattedRFID = studentData.RFIDNumber.PadLeft(10, '0');

        // Fetch GPS data for the last 30 days
        var gpsData = await _context.GPSDatas
            .Where(gps => gps.RFIDNumber == formattedRFID && gps.IsSwiped)
            .Select(gps => gps.Timestamp)
            .ToListAsync();

        if (!gpsData.Any())
            return new ApiResponse(false, "No GPS records found.", null);

        // Parse timestamps and group by travel date
        var dateFormat = "yyMMddHHmmss";
        var gpsEntriesByDate = gpsData
            .Select(gps =>
            {
                if (DateTime.TryParseExact(gps, dateFormat, CultureInfo.InvariantCulture, DateTimeStyles.None, out var parsedDate))
                    return parsedDate;
                return (DateTime?)null;
            })
            .Where(g => g.HasValue)
            .Select(g => g!.Value)
            .GroupBy(g => g.Date)
            .Select(g => new
            {
                TravelDate = g.Key,
                FirstSwipe = g.Min(),
                LastSwipe = g.Max()
            })
            .OrderByDescending(g => g.TravelDate)
            .ToList();


        if (!gpsEntriesByDate.Any())
            return new ApiResponse(false, "No valid boarding records found.", null);

        // Create boarding history list
        var boardingHistoryList = gpsEntriesByDate
            .Select(entry => new GetStudentBoardingHistoryDto(
                TravelDate: DateOnly.FromDateTime(entry.TravelDate),
                FirstBoardingTime: TimeOnly.FromDateTime(entry.FirstSwipe),
                FirstBoardingLocation: studentData.PickupPoint.BoardingPointName,
                SecondBoardingTime: entry.FirstSwipe != entry.LastSwipe ? TimeOnly.FromDateTime(entry.LastSwipe) : (TimeOnly?)null,
                SecondBoardingLocation: entry.FirstSwipe != entry.LastSwipe ? studentData.PickupPoint.BoardingPointName : null,
                RouteCode: studentData.PickupPoint.RouteNo,
                FleetCode: studentData.PickupPoint.FleetCode
            ))
            .ToList();

        // Apply pagination
        var totalPages = (int)Math.Ceiling(boardingHistoryList.Count / (double)pageSize);
        var totalCount = boardingHistoryList.Count;

        var paginatedList = new PaginatedList<GetStudentBoardingHistoryDto>(
            boardingHistoryList.Skip((pageIndex - 1) * pageSize).Take(pageSize).ToList(),
            pageIndex,
            totalPages,
            totalCount
        );


        return new ApiResponse(true, "Boarding history retrieved successfully", paginatedList);
    }


}
