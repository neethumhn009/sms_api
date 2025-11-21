using Microsoft.EntityFrameworkCore;
using SMSystem.Entity.DatabaseContext;
using SMSystem.Entity.ModelDTO.TransportAttendanceDTO;
using SMSystem.Entity.Models;
using SMSystem.Services.Interfaces;

namespace SMSystem.Services.Repository
{
    public class TransportAttendanceRepository:TransportAttendanceInterface
    {
        private readonly ApplicationDbContext _context;
        public TransportAttendanceRepository(ApplicationDbContext context)
        {
            _context = context;
        }
        public async Task<TransportAttendance> CreateTransportAttendanceAsync(TransportAttendance TransportAttendance)
        {
            await _context.TransportAttendance.AddAsync(TransportAttendance);
            await _context.SaveChangesAsync();
            return TransportAttendance;
        }

        public async Task<List<TransportAttendance>> GetTransportAttendanceAsync()
        {
            return await _context.TransportAttendance
                .Include(c => c.students)
                .Include(c => c.Classes)
                .ThenInclude(d=> d.Divisions)
                .Include(c => c.BusRoutes)
                .Include(c => c.PickupPoint)
                .Include(c => c.VehicleManagement)
                .ToListAsync();
        }

        public async Task<TransportAttendance?> GetTransportAttendanceByIdAsync(int attendanceId)
        {
            var des = await _context.TransportAttendance
                .Include(c => c.students)
                .Include(c => c.Classes)
                .ThenInclude(d => d.Divisions)
                .Include(c => c.BusRoutes)
                .Include(c => c.PickupPoint)
                .Include(c => c.VehicleManagement)
                .FirstOrDefaultAsync(d => d.AttendanceId == attendanceId);
            if (des == null) return null;

            return des;

        }

        public async Task<TransportAttendance?> DeleteTransportAttendanceAsync(int id)
        {
            var des = await _context.TransportAttendance.FirstOrDefaultAsync(d => d.AttendanceId == id);
            if (des == null) return null;
            _context.TransportAttendance.Remove(des);
            await _context.SaveChangesAsync();
            return des;

        }
        public async Task<TransportAttendance?> UpdateTransportAttendanceAsync(int id, TransportAttendance _des)
        {
            var des = await _context.TransportAttendance.FirstOrDefaultAsync(d => d.AttendanceId == id);
            if (des is null) return null;
            des.Attendancedate = _des.Attendancedate;
            des.Attendance = _des.Attendance;
            des.studentid = _des.studentid;
            des.classid = _des.classid;
            des.divisionid = _des.divisionid;
            des.BusId = _des.BusId;
            des.RouteId = _des.RouteId;
            des.PickupId = _des.PickupId;



            await _context.SaveChangesAsync();

            return _des;
        }
        
        public async Task<bool> IsDuplicateAttendanceAsync(DateOnly attendancedate, int studentid, int classid, int divisionid, int BusId, int RouteId, int PickupId, int currentId)
        {
            // Check if there’s an existing record with the same details (excluding the current record being updated)
            var existingRecord = await _context.TransportAttendance
                .Where(t => t.Attendancedate == attendancedate
                            && t.studentid == studentid
                            && t.classid == classid
                            && t.divisionid == divisionid
                            && t.BusId == BusId
                            && t.RouteId == RouteId
                            && t.PickupId == PickupId
                            && t.AttendanceId != currentId)  // Ensure we don't check for the current record being updated
                .FirstOrDefaultAsync();

            return existingRecord != null;  // If a matching record is found, it's a duplicate
        }

        public async Task<List<TransportAttendance>> GetFilteredAttendanceAsync(
    int? classId, int? divisionId, DateTime? date, string? vehicleNumber)
        {
            var query = _context.TransportAttendance.AsQueryable();

            if (classId.HasValue)
            {
                query = query.Where(a => a.classid == classId.Value);
            }

            if (divisionId.HasValue)
            {
                query = query.Where(a => a.divisionid == divisionId.Value);
            }

            if (date.HasValue)
            {
                DateOnly dateOnlyFilter = DateOnly.FromDateTime(date.Value);
                query = query.Where(a => a.Attendancedate == dateOnlyFilter);
            }

            if (!string.IsNullOrEmpty(vehicleNumber))
            {
                query = query.Where(a => a.VehicleManagement.vehicleNumber == vehicleNumber);
            }

            return await query.ToListAsync();
        }

    }
}
