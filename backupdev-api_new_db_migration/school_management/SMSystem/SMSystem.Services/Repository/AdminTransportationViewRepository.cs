using System;
using Microsoft.EntityFrameworkCore;
using SMSystem.Entity.DatabaseContext;
using SMSystem.Entity.ModelDTO.AdminTransportationViewDTO;
using SMSystem.Entity.Models;
using SMSystem.Services.Interfaces;

namespace SMSystem.Services.Repository;

public class AdminTransportationViewRepository : IAdminTransportationView
{

    private readonly ApplicationDbContext _context;
    public AdminTransportationViewRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<GetAdminTransportViewCountDto> GetAdminTransportViewCountAsync(int schoolId)
    {
        var schoolExists = await _context.Schools.AnyAsync(s => s.Id == schoolId);
        if (!schoolExists)
        {
            throw new Exception("School not found");
        }

        var driversCount = await _context.Users.CountAsync(d => d.SchoolId == schoolId);
        var caretakersCount = await _context.Users.CountAsync(c => c.SchoolId == schoolId);
        var studentsCount = await _context.Students.CountAsync(s => s.SchoolId == schoolId && !s.IsDeleted && s.IsBusFacilityEnabled);
        var vehiclesCount = await _context.vehicles.CountAsync(v => v.schoolId == schoolId);

        var response = new GetAdminTransportViewCountDto(
            driversCount,
            caretakersCount,
            vehiclesCount,
            studentsCount
        );
        return response;
    }

    public async Task<IEnumerable<GetAdminTransportationViewSummaryDto>> GetVehiclesAsync(int schoolId)
    {
        var vehicles = await _context.vehicles
                                    .Include(v => v.BusRoutes)
                                    .Include(v => v.AssignBuses)
                                    .ThenInclude(f => f.Driver)
                                    .Include(v => v.AssignBuses)
                                    .ThenInclude(f => f.Caretaker)
                                    .Include(v => v.AssignBuses)
                                    .Where(x => x.schoolId == schoolId)
                                    .ToListAsync();

        var response = vehicles.Select(v => new GetAdminTransportationViewSummaryDto(
            v.Id,
            v.BusRoutes.Select(br=> br?.RouteName).ToList(),
            v.vehicleNumber,
            $"{v.AssignBuses?.FirstOrDefault()?.Driver?.FirstName ?? "N/A"} {v.AssignBuses?.FirstOrDefault()?.Driver?.LastName ?? "N/A"}",
            $"{v.AssignBuses?.FirstOrDefault()?.Caretaker?.FirstName ?? "N/A"} {v.AssignBuses?.FirstOrDefault()?.Caretaker?.LastName ?? "N/A"}",
            TimeOnly.Parse("10:00:00"),
            TimeOnly.Parse("16:00:00"),
            v.seatcapacity,
            "Status"
        )).ToList();

        return response ?? new List<GetAdminTransportationViewSummaryDto>();
    }

    public async Task<GetAdminTransportationVehicleDetailsDto?> GetVehiclesDetailsAsync(int schoolId, int vehicleId)
    {
        var vehicle = await _context.vehicles
                        .Include(v => v.BusRoutes)
                        .Include(v => v.AssignBuses)
                        .ThenInclude(ab => ab.Driver)
                        .Include(v => v.AssignBuses)
                         .ThenInclude(f => f.Caretaker)
                        .Include(v => v.AssignBuses)
                        .SingleOrDefaultAsync(v => v.schoolId == schoolId && v.Id == vehicleId);

        if (vehicle is null)
        {
            throw new Exception("Vehicle not found");
        }

        var driver = vehicle.AssignBuses?.FirstOrDefault()?.Driver;
        var caretaker = vehicle.AssignBuses?.FirstOrDefault()?.Caretaker;

        var response = new GetAdminTransportationVehicleDetailsDto(
            driver?.Id ?? "N/A",
            $"{driver?.FirstName ?? "N/A"} {driver?.LastName ?? "N/A"}",
            "https://placehold.co/400",
            DateOnly.Parse("2022-01-01"),
            //driver?.LicenseNumber ?? "N/A",
            DateOnly.Parse("2022-01-01"),
            $"{caretaker?.FirstName ?? "N/A"} {caretaker?.LastName ?? "N/A"}",
            // caretaker?.PhoneNumber ?? "N/A",
            "Route",
            "Present",
            vehicle.vehicleNumber,
            vehicle.VehicleModel,
            vehicle.seatcapacity,
            vehicle.BusRoutes.Select(r => r.RouteName ?? "No Route is assigned").ToList(),
            new List<AdminTransportViewStudentInBusDto>()
        );

        return response;
    }
}
