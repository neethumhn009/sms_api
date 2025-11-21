using SMSystem.Entity.DatabaseContext;
using SMSystem.Entity.Models;
using SMSystem.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace SMSystem.Services.Repository
{
    public class DeviceManagementRepository : DeviceManagementInterface
    {
        private readonly ApplicationDbContext _context;

        // Constructor
        public DeviceManagementRepository(ApplicationDbContext context)
        {
            _context = context;
        }



        public async Task<DeviceManagement> CreateDeviceManagementAsync(DeviceManagement _DeviceManagement)
        {
            School? school = await _context.Schools.FindAsync(_DeviceManagement.SchoolId);
            if (school == null) throw new KeyNotFoundException("School Not found");

            // Check if the Device ID already exists for the school
            var DeviceManagementExists = await _context.DeviceManagement
                .AnyAsync(c => c.DeviceId == _DeviceManagement.DeviceId && c.SchoolId == _DeviceManagement.SchoolId);

            if (DeviceManagementExists)
            {
                throw new KeyNotFoundException($"DeviceManagement '{_DeviceManagement.DeviceId}' already exists for this school.");
            }

            // Check if the vehicle is already assigned to a device
            var existingVehicle = await _context.DeviceManagement
                .AnyAsync(c => c.VehicleId == _DeviceManagement.VehicleId);

            if (existingVehicle)
            {
                throw new InvalidOperationException("This vehicle is already assigned to another device.");
            }
            if (!string.IsNullOrWhiteSpace(_DeviceManagement.IMEI))
            {
                bool imeiExists = await _context.DeviceManagement
                    .AnyAsync(c => c.IMEI == _DeviceManagement.IMEI);
                if (imeiExists)
                    throw new InvalidOperationException("This IMEI is already assigned to another device.");
            }
            if (_DeviceManagement.SlNo.HasValue)
            {
                bool serialExists = await _context.DeviceManagement
                    .AnyAsync(c => c.SlNo == _DeviceManagement.SlNo);
                if (serialExists)
                    throw new InvalidOperationException("This Sl No is already taken.");
            }


            // Check Sim Number only if provided
            if (!string.IsNullOrWhiteSpace(_DeviceManagement.SimNumber))
            {
                bool simExists = await _context.DeviceManagement
                    .AnyAsync(c => c.SimNumber == _DeviceManagement.SimNumber);
                if (simExists)
                    throw new InvalidOperationException("This Sim Number is already assigned to another device.");
            } //if (string.IsNullOrWhiteSpace(_DeviceManagement.IMEI) || !_DeviceManagement.IMEI.All(char.IsDigit))
            //{
            //    throw new ArgumentException("IMEI must be a numeric value.");
            //}
            //if (string.IsNullOrWhiteSpace(_DeviceManagement.SimNumber) || !_DeviceManagement.SimNumber.All(char.IsDigit))
            //{
            //    throw new ArgumentException("SimNumber must be a numeric value.");
            //}

            await _context.DeviceManagement.AddAsync(_DeviceManagement);
            await _context.SaveChangesAsync();
            return _DeviceManagement;
        }


        public async Task<string?> DeleteDeviceManagementAsync(int id)
        {
            var cls = await _context.DeviceManagement.FirstOrDefaultAsync(c => c.Id == id);

            if (cls is null)
            {
                return "DeviceManagement not found.";
            }

            // Safe to delete the DeviceManagement
            _context.DeviceManagement.Remove(cls);
            await _context.SaveChangesAsync();

            return "DeviceManagement deleted successfully.";
        }


        public async Task<List<DeviceManagement>> GetAllAsync(int schoolId)
        {

            return await _context.DeviceManagement

                                .Include(c => c.vehicles!)
                                .Include(c => c.School!)
                                .Where(c => c.SchoolId == schoolId)
                                .ToListAsync();

        }

        public async Task<DeviceManagement?> GetDeviceManagementByIdAsync(int id)
        {
            return await _context.DeviceManagement
        .Include(c => c.vehicles) // Ensure vehicle data is loaded
        .FirstOrDefaultAsync(c => c.Id == id);

        }

        public async Task<DeviceManagement?> UpdateDeviceManagementAsync(int id, DeviceManagement _DeviceManagement)
        {

        //    var existingIMEI = await _context.DeviceManagement
        //.AnyAsync(c => c.IMEI == _DeviceManagement.IMEI && c.Id != id);

        //    if (existingIMEI)
        //    {
        //        throw new InvalidOperationException("This IMEI is already assigned to another device.");
        //    }

            // Check if SimNumber is already assigned to another device
            //var existingSimNumber = await _context.DeviceManagement
            //    .AnyAsync(c => c.SimNumber == _DeviceManagement.SimNumber && c.Id != id);

            //if (existingSimNumber)
            //{
            //    throw new InvalidOperationException("This SimNumber is already assigned to another device.");
            //}
            School? school = await _context.Schools.FindAsync(_DeviceManagement.SchoolId);
            if (school == null) throw new KeyNotFoundException("School Not found");

            var cls = await _context.DeviceManagement.Include(d => d.vehicles).FirstOrDefaultAsync(c => c.Id == id);
            if (cls is null) return null;

            // Check if another device is already assigned to this vehicle (excluding the current record)
            var existingVehicle = await _context.DeviceManagement
                .AnyAsync(c => c.VehicleId == _DeviceManagement.VehicleId && c.Id != id);

            if (existingVehicle)
            {
                throw new InvalidOperationException("This vehicle is already assigned to another device.");
            }
           
            // IMEI
            var existingDevice = await _context.DeviceManagement
               .Include(d => d.vehicles)
               .FirstOrDefaultAsync(c => c.Id == id);

            if (existingDevice == null)
                return null;
            // ✅ Optional fields — check & update only if provided

            // ---- IMEI ----
            if (!string.IsNullOrWhiteSpace(_DeviceManagement.IMEI))
            {
                if (!_DeviceManagement.IMEI.All(char.IsDigit))
                    throw new ArgumentException("IMEI must be numeric.");

                bool duplicateIMEI = await _context.DeviceManagement
                    .AnyAsync(c => c.IMEI == _DeviceManagement.IMEI && c.Id != id);

                if (duplicateIMEI)
                    throw new InvalidOperationException("This IMEI is already assigned to another device.");

                existingDevice.IMEI = _DeviceManagement.IMEI;
            }

            // ---- SimNumber ----
            if (!string.IsNullOrWhiteSpace(_DeviceManagement.SimNumber))
            {
                if (!_DeviceManagement.SimNumber.All(char.IsDigit))
                    throw new ArgumentException("SimNumber must be numeric.");

                bool duplicateSim = await _context.DeviceManagement
                    .AnyAsync(c => c.SimNumber == _DeviceManagement.SimNumber && c.Id != id);

                if (duplicateSim)
                    throw new InvalidOperationException("This SimNumber is already assigned to another device.");

                existingDevice.SimNumber = _DeviceManagement.SimNumber;
            }

            // ---- Model ----
            if (!string.IsNullOrWhiteSpace(_DeviceManagement.Model))
            {
                existingDevice.Model = _DeviceManagement.Model;
            }

            // ---- Serial Number (SlNo) ----
            if (_DeviceManagement.SlNo != null && _DeviceManagement.SlNo != 0)
            {
                bool duplicateSl = await _context.DeviceManagement
                    .AnyAsync(c => c.SlNo == _DeviceManagement.SlNo && c.Id != id);

                if (duplicateSl)
                    throw new InvalidOperationException("This Sl No is already taken.");

                existingDevice.SlNo = _DeviceManagement.SlNo;
            }


            cls.DeviceId = _DeviceManagement.DeviceId;
            cls.VehicleId = _DeviceManagement.VehicleId;
            cls.SchoolId = _DeviceManagement.SchoolId;
            //cls.SimNumber = _DeviceManagement.SimNumber;
            //cls.IMEI = _DeviceManagement.IMEI;
            //cls.Model = _DeviceManagement.Model;
            //cls.SlNo = _DeviceManagement.SlNo;

            await _context.SaveChangesAsync();

            return cls;
        }

    }
}
