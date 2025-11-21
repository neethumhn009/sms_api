using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using SMSystem.Entity.DatabaseContext;
using SMSystem.Entity.ModelDTO.RouteBoardingPoint;
using SMSystem.Entity.Models;
using SMSystem.Entity.Models.Shared;
using SMSystem.Services.Interfaces;

namespace SMSystem.Services.Repository
{
    public class RouteBoardingPointRepository : IRouteBoardingPointService
    {
        private readonly ApplicationDbContext _context;

        public RouteBoardingPointRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<GetRouteBoardingPointDTO>> GetAllRouteBoardingPointsAsync(int routeId)
        {
            return await _context.RouteBoardingPoints

                .Include(rbp => rbp.Route)
                .Include(rbp => rbp.BoardingPoint)
                .Where(rbp => rbp.RouteId == routeId)
                .Select(rbp => new GetRouteBoardingPointDTO
                {
                    Id = rbp.Id,
                    RouteID=rbp.Route.RouteId,
                    RouteCode = rbp.Route.RouteNo,
                    RouteName = rbp.Route.RouteName,
                    BoardingPointID=rbp.BoardingPoint.BoardingPointId,
                    BoardingPointName = rbp.BoardingPoint.BoardingPointName,
                    Coordinates = rbp.BoardingPoint.Coordinates,
                    location = rbp.BoardingType,

                })
                .ToListAsync();
        }

        public async Task<IEnumerable<GetRouteByBoardingPointDTO>> GetRouteBoardingPointsByBoardingPointIdAsync(int boardingPointId)
        {
            return await _context.RouteBoardingPoints
                .Include(rbp => rbp.Route)
                .Include(rbp => rbp.BoardingPoint)
                .Where(rbp => rbp.BoardingPointId == boardingPointId)
                .Select(rbp => new GetRouteByBoardingPointDTO
                {
                    Id = rbp.Id,
                    RouteID = rbp.Route.RouteId,
                    RouteCode = rbp.Route.RouteNo,
                    RouteName = rbp.Route.RouteName,
                    VehicleId = rbp.Route.VehicleId,
                    VehicleNumber = rbp.Route.VehicleManagement.vehicleNumber,
                    BusRegistrationNo = rbp.Route.VehicleManagement.registrationNumber,
                    BoardingPointID = rbp.BoardingPoint.BoardingPointId,
                    BoardingPointName = rbp.BoardingPoint.BoardingPointName,
                    location = rbp.BoardingType,
                })
                .ToListAsync();
        }

        public async Task<GetRouteBoardingPointDTO> GetRouteBoardingPointByIdAsync(int id)
        {
            var rbp = await _context.RouteBoardingPoints
                .Include(rbp => rbp.Route)
                .Include(rbp => rbp.BoardingPoint)
                .FirstOrDefaultAsync(rbp => rbp.Id == id);

            if (rbp == null) return null;

            return new GetRouteBoardingPointDTO
            {
                Id = rbp.Id,
                RouteID = rbp.Route.RouteId,
                RouteCode =rbp.Route.RouteNo,
                RouteName = rbp.Route.RouteName,
                BoardingPointID = rbp.BoardingPoint.BoardingPointId,
                BoardingPointName = rbp.BoardingPoint.BoardingPointName,
                location = rbp.BoardingType,
            };
        }

        public async Task<GetRouteBoardingPointDTO> CreateRouteBoardingPointAsync(CreateRouteBoardingPointDTO dto)
        {
            var route = await _context.BusRoutes.FindAsync(dto.RouteId);
            if (route == null)
            {
                throw new InvalidOperationException("Invalid RouteId.");
            }

            var boardingPoint = await _context.BoardingPoints.FindAsync(dto.BoardingPointId);
            if (boardingPoint == null)
            {
                throw new InvalidOperationException("Invalid BoardingPointId.");
            }
            var duplicate = await _context.RouteBoardingPoints.AnyAsync(rb => rb.RouteId == dto.RouteId && rb.BoardingPointId == dto.BoardingPointId);
            if (duplicate)
            {
                throw new InvalidOperationException("This boarding point is already assigned to this route");
            }
            // Check if a Start point already exists for the given route
            if (dto.location == BoardingType.Start)
            {
                bool startPointExists = await _context.RouteBoardingPoints
                    .AnyAsync(rbp => rbp.RouteId == dto.RouteId && rbp.BoardingType == BoardingType.Start);

                if (startPointExists)
                    throw new InvalidOperationException("A route can have only one Start point.");
            }

            // Check if a Stop point already exists for the given route
            if (dto.location == BoardingType.Stop)
            {
                bool stopPointExists = await _context.RouteBoardingPoints
                    .AnyAsync(rbp => rbp.RouteId == dto.RouteId && rbp.BoardingType == BoardingType.Stop);

                if (stopPointExists)
                    throw new InvalidOperationException("A route can have only one Stop point.");
            }

            var routeBoardingPoint = new RouteBoardingPoint
            {
                RouteId = dto.RouteId,
                BoardingPointId = dto.BoardingPointId,
                BoardingType = dto.location,
            };

            _context.RouteBoardingPoints.Add(routeBoardingPoint);
            await _context.SaveChangesAsync();

            return new GetRouteBoardingPointDTO
            {
                Id = routeBoardingPoint.Id,
                RouteID = route.RouteId,
                RouteCode = route.RouteNo,
                RouteName = route.RouteName,
                BoardingPointID = boardingPoint.BoardingPointId,
                BoardingPointName = boardingPoint.BoardingPointName,
                location = routeBoardingPoint.BoardingType,
            };
        }







        public async Task<GetRouteBoardingPointDTO> UpdateRouteBoardingPointAsync(int id, CreateRouteBoardingPointDTO dto)
        {
            var routeBoardingPoint = await _context.RouteBoardingPoints.FindAsync(id);
            if (routeBoardingPoint == null)
                throw new InvalidOperationException("RouteBoardingPoint not found.");

            var route = await _context.BusRoutes.FindAsync(dto.RouteId);
            if (route == null)
                throw new InvalidOperationException("Invalid RouteId.");

            var boardingPoint = await _context.BoardingPoints.FindAsync(dto.BoardingPointId);
            if (boardingPoint == null)
                throw new InvalidOperationException("Invalid BoardingPointId.");

            if (dto.location == BoardingType.Start)
            {
                bool startPointExists = await _context.RouteBoardingPoints
                    .AnyAsync(rbp => rbp.RouteId == dto.RouteId && rbp.BoardingType == BoardingType.Start);

                if (startPointExists)
                    throw new InvalidOperationException("A route can have only one Start point.");
            }

            // Check if a Stop point already exists for the given route
            if (dto.location == BoardingType.Stop)
            {
                bool stopPointExists = await _context.RouteBoardingPoints
                    .AnyAsync(rbp => rbp.RouteId == dto.RouteId && rbp.BoardingType == BoardingType.Stop);

                if (stopPointExists)
                    throw new InvalidOperationException("A route can have only one Stop point.");
            }

            // Update the RouteBoardingPoint entity
            routeBoardingPoint.RouteId = dto.RouteId;
            routeBoardingPoint.BoardingPointId = dto.BoardingPointId;
            routeBoardingPoint.BoardingType = dto.location;

            await _context.SaveChangesAsync();

            return new GetRouteBoardingPointDTO
            {
                Id = routeBoardingPoint.Id,
                RouteCode = route.RouteNo,
                RouteName = route.RouteName,
                BoardingPointName = boardingPoint.BoardingPointName,
                location = routeBoardingPoint.BoardingType
            };
        }




        public async Task<bool> DeleteRouteBoardingPointAsync(int id)
        {
            var routeBoardingPoint = await _context.RouteBoardingPoints.FindAsync(id);

            if (routeBoardingPoint == null) return false;

            _context.RouteBoardingPoints.Remove(routeBoardingPoint);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}
