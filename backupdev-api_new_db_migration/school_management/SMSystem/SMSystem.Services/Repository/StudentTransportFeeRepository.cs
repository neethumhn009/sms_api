using Microsoft.EntityFrameworkCore;
using SMSystem.Entity.DatabaseContext;
using SMSystem.Entity.ModelDTO.StudentTransportFeeDTO;
using SMSystem.Entity.Models.Shared;

using SMSystem.Services.Interfaces;

namespace SMSystem.Services.Repository;

public class StudentTransportFeeRepository : IStudentTransportFee
{

    private readonly ApplicationDbContext _context;
    public StudentTransportFeeRepository(ApplicationDbContext context)
    {
        _context = context;
    }
    public async Task<IEnumerable<GetStudentsTransportFeeDto>> GetStudentTransportFeeAsync(int schoolId, int academicYearId)
    {
        // Fetch school details first
        var school = await _context.Schools
                                   .Where(s => s.Id == schoolId)
                                   .Select(s => new { s.Id, s.Latitude, s.Longitude })
                                   .FirstOrDefaultAsync();

        if (school is null) throw new Exception("School details not found");

        if (school.Latitude == null || school.Longitude == null)
            throw new Exception("Make sure the school has latitude and longitude added in the settings");

        // Fetch fee catalogs and fee adjustments efficiently, handling duplicates
        var feeCatalogDict = await _context.FeeCatalogs
            .Where(fc => fc.SchoolId == schoolId)
            .GroupBy(fc => new { fc.MinimumDistanceRange, fc.MaximumDistanceRange })
            .ToDictionaryAsync(g => g.Key, g => g.FirstOrDefault()?.Fee);

        var feeAdjustmentsDict = await _context.FeeAdjustments
            .Where(fa => fa.SchoolId == schoolId)
            .GroupBy(fa => fa.RouteId)
            .ToDictionaryAsync(g => g.Key, g => g.FirstOrDefault());

        // Fetch students with only necessary data
        var students = await _context.Students
            .Where(s => s.SchoolId == schoolId && s.IsBusFacilityEnabled && s.AcademicYearId == academicYearId)
            .Include(s => s.StudentTransportAllocations)
                .ThenInclude(st => st!.BusRoutes)
            .Include(s => s.StudentTransportAllocations)
                .ThenInclude(st => st!.BoardingPoint)
            .Include(s => s.ParentStudents!)
                .ThenInclude(ps => ps.Parent)
            .Select(s => new
            {
                s.StudentId,
                s.AdmissionPrefix,
                s.AdmissionNumber,
                s.FirstName,
                s.MiddelName,
                s.LastName,
                ClassName = s.Class!.Name,
                DivisionName = s.Division!.Name,
                s.StudentTransportAllocations,
                s.ParentStudents,
            })
            .ToListAsync();

        // Process students concurrently and return results
        var studentFees = students.Select(s =>
        {
            var studentTransport = s.StudentTransportAllocations;
            var studentDistanceTravel = studentTransport?.TravelDistance ?? 0;
            var studentUpdatedDistanceTravel = studentTransport?.AssignedTravelDistance ?? 0;

            // Choose updated travel distance if available, otherwise fall back to the original
            var applicableDistanceTravel = studentUpdatedDistanceTravel > 0 ? studentUpdatedDistanceTravel : studentDistanceTravel;

            // Find the applicable fee catalog based on the selected distance
            var applicableFeeCatalog = feeCatalogDict
                .FirstOrDefault(fc => applicableDistanceTravel >= fc.Key.MinimumDistanceRange && applicableDistanceTravel <= fc.Key.MaximumDistanceRange)
                .Value;

            var baseFee = applicableFeeCatalog;

            // Get route and fee adjustment details
            var route = studentTransport?.BusRoutes;
            decimal feeAdjustmentPercentage = 0m;

            if (route != null && feeAdjustmentsDict.TryGetValue(route.RouteId, out var adjustment))
            {
                feeAdjustmentPercentage = adjustment!.AdjustmentValue;
                if (adjustment.AdjustmentType == FeeAdjustmentType.Decrement)
                {
                    feeAdjustmentPercentage *= -1; // Deduction
                }
            }

            // Calculate final fee
            var feeAdjustment = (baseFee * feeAdjustmentPercentage) / 100;
            var finalFee = baseFee + feeAdjustment;

            // Boarding point coordinates extraction
            var boardingPoint = studentTransport?.BoardingPoint;
            string boardingPointLatitude = "0";
            string boardingPointLongitude = "0";
            if (!string.IsNullOrEmpty(boardingPoint?.Coordinates))
            {
                var coordinates = boardingPoint.Coordinates.Split(',');
                if (coordinates.Length == 2)
                {
                    boardingPointLatitude = coordinates[0].Trim();
                    boardingPointLongitude = coordinates[1].Trim();
                }
            }

            // Parent info (optimized by accessing only first entry)
            var parentInfo = s.ParentStudents!.FirstOrDefault()?.Parent;
            string parentFirstName = parentInfo?.FirstName ?? "N/A";
            string parentMiddleName = parentInfo?.MiddleName ?? "N/A";
            string parentLastName = parentInfo?.LastName ?? "N/A";
            string parentContact = parentInfo?.PhoneNumber ?? "N/A";

            return new GetStudentsTransportFeeDto
            {
                StudentId = s.StudentId,
                AdmissionPrefix = s.AdmissionPrefix ?? "N/A",
                AdmissionNumber = s.AdmissionNumber ?? "N/A",
                FirstName = s.FirstName,
                MiddleName = s.MiddelName ?? "N/A",
                LastName = s.LastName,
                ClassName = s.ClassName ?? "N/A",
                DivisionName = s.DivisionName ?? "N/A",
                ParentFirstName = parentFirstName,
                ParentMiddleName = parentMiddleName,
                ParentLastName = parentLastName,
                ParentContactNumber = parentContact,
                RouteCode = route?.RouteNo ?? "N/A",
                RouteName = route?.RouteName ?? "N/A",
                AllocationId = studentTransport?.AllocationId ?? 0,
                AssignedBoardingPoint = boardingPoint?.BoardingPointName ?? "Not Assigned",
                StudentDistanceTravel = studentDistanceTravel,
                AssignedTravelDistance = studentUpdatedDistanceTravel,
                SlabFee = baseFee,
                FeeAdjustmentPercentage = feeAdjustmentPercentage,
                AdjustedFee = feeAdjustment,
                FinalFee = finalFee ?? 0m
            };
        }).ToList();
        return studentFees;
    }


    public async Task<string> UpdateTravelDistanceAsync(int studentId, int allocationId, decimal NewTravelDistance)
    {
        var transportAllocation = await _context.StudentTransportAllocations.FirstOrDefaultAsync(st => st.AllocationId == allocationId && st.StudentId == studentId);

        if (transportAllocation is null) return "Data not found, try again";

        transportAllocation.AssignedTravelDistance = NewTravelDistance;

        await _context.SaveChangesAsync();

        return "Student Travel Distance is updated";
    }
}
