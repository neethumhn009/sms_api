using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using SMSystem.Entity.DatabaseContext;
using SMSystem.Entity.ModelDTO.RouteSummaryDTO;
using SMSystem.Entity.Models.Shared;
using SMSystem.Services.Interfaces;

namespace SMSystem.Services.Repository
{
    public class RouteSummaryRepository : IRouteSummaryInterface
    {
        private readonly ApplicationDbContext _context;

        public RouteSummaryRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<GetRouteSummaryDTO> GetRouteSummaryAsync(int routeId)
        {
            var route = await _context.BusRoutes
                .Include(r => r.Driver)
                .Include(r => r.Caretaker)
                .AsNoTracking()
                .FirstOrDefaultAsync(r => r.RouteId == routeId);

            if (route == null) return null;

            // Start/End names & coords
            var startPoint = await _context.RouteBoardingPoints
                .Where(x => x.RouteId == routeId && x.BoardingType == BoardingType.Start)
                .Select(x => x.BoardingPoint.BoardingPointName)
                .FirstOrDefaultAsync();

            var startCoordinate = await _context.RouteBoardingPoints
                .Where(x => x.RouteId == routeId && x.BoardingType == BoardingType.Start)
                .Select(x => x.BoardingPoint.Coordinates)
                .FirstOrDefaultAsync();

            var endCoordinate = await _context.RouteBoardingPoints
                .Where(x => x.RouteId == routeId && x.BoardingType == BoardingType.Stop)
                .Select(x => x.BoardingPoint.Coordinates)
                .FirstOrDefaultAsync();

            var boardingPointCount = await _context.RouteBoardingPoints
                .CountAsync(x => x.RouteId == routeId);

            return new GetRouteSummaryDTO
            {
                RouteId = route.RouteId,
                RouteCode = route.RouteNo,
                BusId = route.VehicleId,
                StartPoint = startPoint,
                TotalAssignedStudents = route.TotalAssignedStudents,

                // make sure these names match your entity
                DriverName = route.Driver?.FirstName,
                DriverPhone = route.Driver?.PhoneNumber ?? route.Driver?.Mobile, // pick whichever your model has
                CaretakerName = route.Caretaker?.FirstName,
                CaretakerPhone = route.Caretaker?.PhoneNumber,

                BoardingPointCount = boardingPointCount,
                StartCoordinatePoints = startCoordinate,
                EndCoordinatePoints = endCoordinate,
                DriverProfileImage = "Uploads/profile/" + route.Driver?.ProfileImageName,
                CaretakerProfileImage = "Uploads/profile/" + route.Caretaker?.ProfileImageName
            };
        }
    }
}