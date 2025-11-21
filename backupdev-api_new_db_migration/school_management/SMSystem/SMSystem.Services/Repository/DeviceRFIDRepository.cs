using Microsoft.EntityFrameworkCore;
using SMSystem.Entity.DatabaseContext;
using SMSystem.Entity.ModelDTO.DeviceRFIDDTO;
using SMSystem.Entity.Models;
using SMSystem.Entity.Models.Shared;
using SMSystem.Services.Interfaces;
using SMSystem.Services.Mappers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Services.Repository
{
    public class DeviceRFIDRepository: DeviceRFIDInterface
    {
        private readonly ApplicationDbContext _context;

        // Constructor
        public DeviceRFIDRepository(ApplicationDbContext context)
        {
            _context = context;
        }



        public async Task<DeviceRFID> CreateDeviceRFIDAsync(DeviceRFID _DeviceRFID)
        {
            try
            {
          
                await _context.DeviceRFID.AddAsync(_DeviceRFID);
                await _context.SaveChangesAsync();

                return _DeviceRFID;
            }
            catch (Exception ex)
            {
                throw new Exception($"Error: {ex.Message}", ex);
            }
        }


        public async Task<string?> DeleteDeviceRFIDAsync(int id)
        {
            var cls = await _context.DeviceRFID.FirstOrDefaultAsync(c => c.Id == id);

            if (cls is null)
            {
                return "DeviceRFID not found.";
            }

            // Safe to delete the DeviceRFID
            _context.DeviceRFID.Remove(cls);
            await _context.SaveChangesAsync();

            return "DeviceRFID deleted successfully.";
        }


        public async Task<List<DeviceRFID>> GetAllAsync()
        {

            return await _context.DeviceRFID
                                .Include(c => c.DeviceAssignedRFIDs)
                                .Include(c => c.VehicleManagement!)
                                .Include(c => c.DeviceManagement!)
                                .ToListAsync();

        }

        public async Task<DeviceRFID?> GetDeviceRFIDByIdAsync(int id)
        {
            var cls = await _context.DeviceRFID.FirstOrDefaultAsync(c => c.Id == id);

            if (cls == null) return null;

            return cls;

        }

        public async Task<DeviceRFID?> UpdateDeviceRFIDAsync(int id, DeviceRFID _DeviceRFID)
        {
            
            var cls = await _context.DeviceRFID.FirstOrDefaultAsync(c => c.Id == id);
            if (cls is null) return null;
            cls.DeviceId = _DeviceRFID.DeviceId;
            cls.VehicleId = _DeviceRFID.VehicleId;
            await _context.SaveChangesAsync();

            return cls;

        }


        public async Task<AuthorizeRFIDResponseDto> AuthorizeRFIDsAsync(AuthorizeRFIDRequestDto request, List<string> rfidNumbers)
        {
            if (!rfidNumbers.Any())
                throw new ArgumentException("No valid RFID numbers provided.");

            var matchedRFIDs = await _context.StudentRFIDs
                .Where(s => rfidNumbers.Contains(s.StudentRFIDNumber))
                .ToListAsync();

            if (!matchedRFIDs.Any())
                throw new ArgumentException("No matching student RFIDs found.");

            var existingDeviceRFID = await _context.DeviceRFID
                .FirstOrDefaultAsync(d => d.DeviceId == request.DeviceId && d.VehicleId == request.VehicleId);

            DeviceRFID deviceRFID = existingDeviceRFID ?? new DeviceRFID
            {
                DeviceId = request.DeviceId,
                VehicleId = request.VehicleId,
                CreatedAt = DateTime.UtcNow
            };

            if (existingDeviceRFID == null)
            {
                _context.DeviceRFID.Add(deviceRFID);
                await _context.SaveChangesAsync();
            }

            var rfidIdsToAuthorize = matchedRFIDs.Select(r => r.Id).ToList();

            var alreadyAuthorizedInOtherDevice = await _context.DeviceAssignedRFID
                .Where(a =>
                    rfidIdsToAuthorize.Contains(a.StudentRFIDId) &&
                    a.DeviceRFIDId != deviceRFID.Id &&
                    a.DeviceRFIDStatus == DeviceRFIDStatus.Authorize)
                .Select(a => a.StudentRFIDId)
                .ToListAsync();

            var existingAssignments = await _context.DeviceAssignedRFID
                .Where(a => a.DeviceRFIDId == deviceRFID.Id)
                .Select(a => a.StudentRFIDId)
                .ToListAsync();

            var newAssignments = matchedRFIDs
                .Where(r => !existingAssignments.Contains(r.Id) && !alreadyAuthorizedInOtherDevice.Contains(r.Id))
                .ToList();

            var skippedRFIDs = matchedRFIDs
                .Where(r => alreadyAuthorizedInOtherDevice.Contains(r.Id))
                .Select(r => r.StudentRFIDNumber)
                .ToList();

            foreach (var rfid in newAssignments)
            {
                _context.DeviceAssignedRFID.Add(new DeviceAssignedRFID
                {
                    DeviceRFIDId = deviceRFID.Id,
                    DeviceRFIDStatus = DeviceRFIDStatus.Authorize,
                    StudentRFIDId = rfid.Id
                });
            }

            await _context.SaveChangesAsync();

            return new AuthorizeRFIDResponseDto
            {
                Message = newAssignments.Count > 0
                    ? "RFIDs Authorized Successfully"
                    : skippedRFIDs.Any()
                        ? "Some RFIDs were skipped as they are already authorized in other devices."
                        : "All RFIDs were already authorized",
                DeviceRFIDId = deviceRFID.Id,
                AuthorizedCount = newAssignments.Count,
                SkippedRFIDs = skippedRFIDs
            };
        }




        public async Task<object> DeAuthorizeRFIDsAsync(DeAuthorizeRFIDRequestDto request, List<string> rfidNumbers)
        {
            if (!rfidNumbers.Any())
                throw new ArgumentException("No valid RFID numbers provided.");

            var deviceRFID = await _context.DeviceRFID
                .FirstOrDefaultAsync(d => d.DeviceId == request.DeviceId && d.VehicleId == request.VehicleId);

            if (deviceRFID == null)
                throw new ArgumentException("DeviceRFID record not found for the provided device and vehicle.");

            var studentRFIDs = await _context.StudentRFIDs
                .Where(s => rfidNumbers.Contains(s.StudentRFIDNumber))
                .ToListAsync();

            if (!studentRFIDs.Any())
                return new { Message = "No matching student RFIDs found" };

            var assignedRFIDs = await _context.DeviceAssignedRFID
                .Where(a => a.DeviceRFIDId == deviceRFID.Id &&
                            studentRFIDs.Select(s => s.Id).Contains(a.StudentRFIDId))
                .ToListAsync();

            if (!assignedRFIDs.Any())
                return new { Message = "None of the specified RFIDs are authorized on this device" };

            foreach (var assigned in assignedRFIDs)
            {
                assigned.DeviceRFIDStatus = DeviceRFIDStatus.UnAuthorize;
            }

            deviceRFID.UpdatedAt = DateTime.UtcNow;
            await _context.SaveChangesAsync();

            return new
            {
                Message = "RFIDs deauthorized successfully",
                DeAuthorizedCount = assignedRFIDs.Count
            };
        }


        public async Task<object> CheckRFIDStatusAsync(CheckRFIDStatusRequestDto request, List<string> rfidNumbers)
        {
            if (!rfidNumbers.Any())
                throw new ArgumentException("No valid RFID numbers provided.");

            var deviceRFIDs = await _context.DeviceRFID
                .Where(d => d.DeviceId == request.DeviceId && d.VehicleId == request.VehicleId)
                .ToListAsync();

            if (!deviceRFIDs.Any())
                return new { Message = "No DeviceRFID records found for given DeviceId and VehicleId" };

            var deviceRFIDIds = deviceRFIDs.Select(d => d.Id).ToList();

            var studentRFIDs = await _context.StudentRFIDs
                .Where(s => rfidNumbers.Contains(s.StudentRFIDNumber))
                .ToListAsync();

            var assignedRFIDs = await _context.DeviceAssignedRFID
                .Where(a => deviceRFIDIds.Contains(a.DeviceRFIDId))
                .ToListAsync();

            var resultList = new List<object>();
            bool allAuthorized = true;

            foreach (var rfid in rfidNumbers)
            {
                var student = studentRFIDs.FirstOrDefault(s => s.StudentRFIDNumber == rfid);
                var assigned = assignedRFIDs.FirstOrDefault(a => a.StudentRFIDId == student?.Id);

                string status = assigned != null
                    ? assigned.DeviceRFIDStatus.ToString()
                    : "UnAuthorized";

                bool isAuthorized = status == DeviceRFIDStatus.Authorize.ToString();

                if (!isAuthorized)
                    allAuthorized = false;

                resultList.Add(new
                {
                    RFID = rfid,
                    IsAuthorized = isAuthorized,
                    Status = status
                });
            }

            return new
            {
                Status = allAuthorized ? "Authorized" : "UnAuthorized",
                RFIDStatuses = resultList
            };
        }

        public async Task<List<StudentRFIDStatusDto>> GetAllRfidAsync()
        {
            var assignedRFIDs = await _context.DeviceAssignedRFID
                .Include(x => x.DeviceRFID)
                    .ThenInclude(d => d.VehicleManagement)
                .Include(x => x.DeviceRFID)
                    .ThenInclude(d => d.DeviceManagement)
                .Include(x => x.StudentRFID)
                    .ThenInclude(s => s.Student)
                .ToListAsync();

            return assignedRFIDs.Select(StudentRFIDMapper.ToStatusDto).ToList();
        }

    }
}
