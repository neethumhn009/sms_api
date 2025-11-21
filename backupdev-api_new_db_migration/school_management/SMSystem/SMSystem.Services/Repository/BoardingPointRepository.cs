using Microsoft.EntityFrameworkCore;
using SMSystem.Entity.DatabaseContext;
using SMSystem.Entity.ModelDTO.BoardingDTO;
using SMSystem.Entity.ModelDTO.PickupPointDTO;
using SMSystem.Entity.Models;
using SMSystem.Services.Interfaces;

namespace SMSystem.Services.Repository
{
    public class BoardingPointRepository:BoardingPointInterface
    {
        private readonly ApplicationDbContext _context;
        public BoardingPointRepository(ApplicationDbContext context)
        {
            _context = context;
        }
        public async Task<BoardingPoint> CreatePickupPointAsync(BoardingPoint pickupPoint)
        {
            var school = await _context.Schools.FirstOrDefaultAsync(s => s.Id == pickupPoint.SchoolId);
            if (school == null) return null;

            // Check if a PickupPoint with the same LocationName and BusId already exists
            var duplicateName = await _context.BoardingPoints
        .AnyAsync(p => p.BoardingPointName == pickupPoint.BoardingPointName && p.SchoolId == pickupPoint.SchoolId);
            if (duplicateName)
                throw new KeyNotFoundException("A Boarding Point with the same name already exists for the school.");
            // Check if the LocationName already has a different BusId
            var conflictingPickupPoint = await _context.BoardingPoints
                .FirstOrDefaultAsync(p => p.BoardingPointName == pickupPoint.BoardingPointName);

            if (conflictingPickupPoint != null)
                throw new KeyNotFoundException($"Location '{pickupPoint.BoardingPointName}' is already assigned to a different BusId.");
            var duplicateCoordinates = await _context.BoardingPoints
       .AnyAsync(p => p.Coordinates == pickupPoint.Coordinates);
            if (duplicateCoordinates)
                throw new KeyNotFoundException("A Boarding Point with the same coordinates already exists.");

            await _context.BoardingPoints.AddAsync(pickupPoint);
            await _context.SaveChangesAsync();
            return pickupPoint;
        }

        public async Task<BoardingPoint?> DeletePickupPointAsync(int Id)
        {
            var pickupPoint = await _context.BoardingPoints.FirstOrDefaultAsync(s => s.BoardingPointId == Id);
            if (pickupPoint is null) return null;

            _context.BoardingPoints.Remove(pickupPoint);
            await _context.SaveChangesAsync();
            return pickupPoint;
        }

        public async Task<List<BoardingPoint>> GetAllPickupPointAsync(int schoolId)
        {
            return await _context.BoardingPoints.Where(s => s.SchoolId == schoolId).ToListAsync();
        }

        public async Task<BoardingPoint?> GetPickupPointByIdAsync(int Id)
        {
            var pickupPoint = await _context.BoardingPoints.FirstOrDefaultAsync(s => s.BoardingPointId == Id);
            if (pickupPoint is null) return null;
            return pickupPoint;

        }

        public async Task<BoardingPoint?> UpdatePickupPointAsync(int Id, BoardingPoint pickupPoint)
        {
            var dbPickupPoint = await _context.BoardingPoints.FirstOrDefaultAsync(s => s.BoardingPointId == Id);
            if (dbPickupPoint is null) return null;

            dbPickupPoint.SchoolId = pickupPoint.SchoolId;
            dbPickupPoint.BoardingPointName = pickupPoint.BoardingPointName;
            dbPickupPoint.LocationDescription = pickupPoint.LocationDescription;
            dbPickupPoint.State = pickupPoint.State;
            dbPickupPoint.District = pickupPoint.District;
            dbPickupPoint.Pincode = pickupPoint.Pincode;
            dbPickupPoint.GeoMethod = pickupPoint.GeoMethod;
            dbPickupPoint.Coordinates = pickupPoint.Coordinates;
            await _context.SaveChangesAsync();
            return dbPickupPoint;
        }

        public async Task<IEnumerable<BoardingPoint>> SearchPickupPointAsync(BoardingPointSearchDTO searchDto)
        {
            var query = _context.BoardingPoints.AsQueryable();

            if (!string.IsNullOrEmpty(searchDto.BoardingPointName))
            {
                query = query.Where(t => t.BoardingPointName.Contains(searchDto.BoardingPointName));
            }

            if (!string.IsNullOrEmpty(searchDto.LocationDescription))
            {
                query = query.Where(t => t.LocationDescription.Contains(searchDto.LocationDescription));
            }

            if (!string.IsNullOrEmpty(searchDto.Pincode))
            {
                query = query.Where(t => t.Pincode == searchDto.Pincode);
            }

            return await query.ToListAsync();
        }

    }
}
