using Microsoft.EntityFrameworkCore;
using SMSystem.Entity.DatabaseContext;
using SMSystem.Entity.ModelDTO.BusMaintainsDTO;
using SMSystem.Entity.Models;
using SMSystem.Services.Interfaces;
using System.Globalization;

namespace SMSystem.Services.Repository;

public class BusMaintainsRepository : IBusMaintains
{
    private readonly ApplicationDbContext _context;
    public BusMaintainsRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<BusMaintains> AddBusMaintainsAsync(int schoolId, BusMaintains busMaintains)
    {

        School? school = await _context.Schools.FindAsync(schoolId);
        if (school == null) throw new Exception("School details not found");

        VehicleManagement? bus = await _context.vehicles.FindAsync(busMaintains.BusId);
        if (bus == null) throw new Exception("Bus details not found");
        busMaintains.SchoolId = school.Id;

        AcademicYear? academicYear = await _context.AcademicYear.FindAsync(busMaintains.AcademicYearId);
        if (academicYear == null) throw new Exception("AcademicYear details not found");

        await _context.BusMaintainces.AddAsync(busMaintains);
        await _context.SaveChangesAsync();

        return (await _context.BusMaintainces
            .Include(bm => bm.Bus)
            .Include(bs => bs.AcademicYear)
            .FirstOrDefaultAsync(bm => bm.Id == busMaintains.Id))!;

    }

    public async Task<(string? result, bool isError)> DeleteBusMaintainsAsync(int maintainsId)
    {
        BusMaintains? busMaintains = await _context.BusMaintainces.FirstOrDefaultAsync(bm=> bm.Id == maintainsId);
        if (busMaintains == null) return ("Bus Maintains details not found", true);

        _context.Remove(busMaintains);
        await _context.SaveChangesAsync();
        return ("Bus Maintaince details removed", false);
    }

    public async Task<List<BusMaintains>> GetAllBusMaintainsAsync(int schoolId, int? busId)
    {
        var query = _context.BusMaintainces
            .Include(bs => bs.Bus)
            .Include(bs => bs.AcademicYear)
            .Where(bm => bm.SchoolId == schoolId);

        if (busId.HasValue)
        {
            query = query.Where(bm => bm.BusId == busId.Value);
        }

        var busMaintenances = await query
            .OrderByDescending(bm => bm.Id)
            .ToListAsync();

        return busMaintenances;
    }


    public async Task<BusMaintains> GetBusMaintainsDetailsAsync(int maintainsId)
    {
        BusMaintains? busMaintains = await _context.BusMaintainces
                                                        .Include(bs => bs.Bus)
                                                        .Include(bs => bs.AcademicYear)
                                                        .FirstOrDefaultAsync(bs => bs.Id == maintainsId);

        if (busMaintains == null) throw new Exception("Bus Maintains details not found");

        return busMaintains;
    }

    public async Task<BusMaintains> UpdateBusMaintainsAsync(int schoolId, int maintainsId, BusMaintains busMaintains)
    {
        BusMaintains? existingBusMaintains = await _context.BusMaintainces
                                                        .Include(bs => bs.Bus)
                                                        .Include(bs => bs.AcademicYear)
                                                        .FirstOrDefaultAsync(bs => bs.Id == maintainsId);

        if (existingBusMaintains == null) throw new Exception("Bus Maintains details not found");

        VehicleManagement? bus = await _context.vehicles.FindAsync(busMaintains.BusId);
        if (bus == null) throw new Exception("Bus details not found");
        AcademicYear? AcademicYear = await _context.AcademicYear.FindAsync(busMaintains.AcademicYearId);
        if (AcademicYear == null) throw new Exception("AcademicYear details not found");
        // Keep existing file path if no new file is provided
        string existingFilePath = existingBusMaintains.FileNameString;
        existingBusMaintains.FileNameString = string.IsNullOrEmpty(busMaintains.FileNameString)
            ? existingFilePath
            : busMaintains.FileNameString;
        existingBusMaintains.BusId = bus.Id;
        existingBusMaintains.ServiceDate = busMaintains.ServiceDate;
        existingBusMaintains.ServiceTime = busMaintains.ServiceTime;
        existingBusMaintains.ServiceTitle = busMaintains.ServiceTitle;
        existingBusMaintains.Price = busMaintains.Price;
        existingBusMaintains.Category = busMaintains.Category;
        existingBusMaintains.AcademicYearId = busMaintains.AcademicYearId;
        //existingBusMaintains.FileNameString = busMaintains.FileNameString;
        existingBusMaintains.SchoolId = schoolId;
        await _context.SaveChangesAsync();
        return existingBusMaintains;
    }
    public async Task<List<MonthlyBusExpenseDto>> GetMaintenanceAndFuelGraphData(int academicYearId, int busId)
    {
        var result = new List<MonthlyBusExpenseDto>();

        // Get academic year
        var academicYear = await _context.AcademicYear
            .FirstOrDefaultAsync(a => a.AcademicYearId == academicYearId);

        if (academicYear == null)
            throw new Exception("Invalid academic year ID.");

        var startDate = academicYear.StartDate.ToDateTime(TimeOnly.MinValue);
        var endDate = academicYear.EndDate.ToDateTime(TimeOnly.MaxValue);

        // Fetch all matching records first (excluding date filtering that uses .ToDateTime)
        var allRecords = await _context.BusMaintainces
            .Where(b =>
                b.AcademicYearId == academicYearId &&
                b.BusId == busId &&
                (b.Category == "Service" || b.Category == "Fuel"))
            .ToListAsync(); // Fetch to memory

        // Now filter by date range in memory
        var filteredRecords = allRecords
            .Where(b =>
                b.ServiceDate.ToDateTime(TimeOnly.MinValue) >= startDate &&
                b.ServiceDate.ToDateTime(TimeOnly.MinValue) <= endDate)
            .ToList();

        // Group Service by Year-Month
        var maintenanceByMonth = filteredRecords
            .Where(b => b.Category == "Service")
            .GroupBy(b => new { b.ServiceDate.Year, b.ServiceDate.Month })
            .ToDictionary(
                g => $"{g.Key.Year}-{g.Key.Month:D2}",
                g => g.Sum(x => x.Price ?? 0)
            );

        // Group Fuel by Year-Month
        var fuelByMonth = filteredRecords
            .Where(b => b.Category == "Fuel")
            .GroupBy(b => new { b.ServiceDate.Year, b.ServiceDate.Month })
            .ToDictionary(
                g => $"{g.Key.Year}-{g.Key.Month:D2}",
                g => g.Sum(x => x.Price ?? 0)
            );

        // Generate list of all months between start and end
        var current = new DateTime(startDate.Year, startDate.Month, 1);
        var end = new DateTime(endDate.Year, endDate.Month, 1);

        while (current <= end)
        {
            string key = $"{current.Year}-{current.Month:D2}";
            string label = $"{CultureInfo.CurrentCulture.DateTimeFormat.GetAbbreviatedMonthName(current.Month)} {current.Year}";

            result.Add(new MonthlyBusExpenseDto
            {
                Month = label,
                Maintenance = maintenanceByMonth.TryGetValue(key, out var maint) ? maint : 0,
                Fuel = fuelByMonth.TryGetValue(key, out var fuel) ? fuel : 0
            });

            current = current.AddMonths(1);
        }

        return result;
    }


}
