using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using SMSystem.Entity.DatabaseContext;
using SMSystem.Entity.ModelDTO.vehicleDTO;
using SMSystem.Entity.Models;
using SMSystem.Services.Interfaces;

namespace SMSystem.Services.Repository
{
    public class VehicleRepository : VehiclesInterface
    {

        private readonly ApplicationDbContext _context;
        private readonly ISchool _schoolInterface;
        public VehicleRepository(ApplicationDbContext context, ISchool schoolInterface)
        {
            _context = context;
            _schoolInterface = schoolInterface;
        }
        public async Task<VehicleManagement?> CreatevehiclesAsync(VehicleManagement vehicle, string? driverId, string? caretakerId)
        {
            var schoolExists = await _schoolInterface.GetSchoolDetails(vehicle.schoolId) != null;
            if (!schoolExists)
            {
                throw new KeyNotFoundException($"Invalid SchoolId: No school found for SchoolId: {vehicle.schoolId}.");
            }

            // Check for duplicate vehicle number
            bool existingVehicleByNumber = await _context.vehicles.AnyAsync(v => v.vehicleNumber == vehicle.vehicleNumber.Trim());
            if (existingVehicleByNumber)
            {
                throw new KeyNotFoundException("A vehicle with the same vehicle code already exists.");
            }
            bool existingregistrationByNumber = await _context.vehicles.AnyAsync(v => v.registrationNumber == (vehicle.registrationNumber ?? string.Empty).Trim());
            if (existingregistrationByNumber)
            {
                throw new KeyNotFoundException("A vehicle with the same  registrationnumber already exists.");
            }
            // Ensure the vehicle is active before assigning a driver or caretaker
            
            // Check if the driver exists in the database
            if (!string.IsNullOrEmpty(driverId))
            {
                bool driverExists = await _context.Users.AnyAsync(d => d.Id.ToString() == driverId);
                if (!driverExists)
                {
                    throw new KeyNotFoundException($"Driver  does not exist.");
                }
            }

            // Check if the caretaker exists in the database
            if (!string.IsNullOrEmpty(caretakerId))
            {
                bool caretakerExists = await _context.Users.AnyAsync(c => c.Id == caretakerId);
                if (!caretakerExists)
                {
                    throw new KeyNotFoundException($"Caretaker  does not exist.");
                }
            }

            // Check if driver or caretaker is already assigned to another bus
            //if (!string.IsNullOrEmpty(driverId))
            //{
            //    bool driverAssigned = await _context.AssignFleet.AnyAsync(f => f.DriverId == driverId);
            //    if (driverAssigned)
            //    {
            //        throw new KeyNotFoundException($"Driver is already assigned to another bus.");
            //    }
            //}

            if (!string.IsNullOrEmpty(caretakerId))
            {
                bool caretakerAssigned = await _context.AssignFleet.AnyAsync(f => f.CaretakerId == caretakerId);
                if (caretakerAssigned)
                {
                    throw new KeyNotFoundException($"Caretaker is already assigned to another bus.");
                }
            }

            // Using a transaction to save both same time
            using (var transaction = await _context.Database.BeginTransactionAsync())
            {
                try
                {
                    // Step 1: Add the vehicle
                    await _context.vehicles.AddAsync(vehicle);
                    await _context.SaveChangesAsync();  // Save vehicle to get its generated Id

                    // Step 2: Create AssignFleet if driver or caretaker is provided
                    if (!string.IsNullOrEmpty(driverId) || !string.IsNullOrEmpty(caretakerId))
                    {
                        var assignFleet = new AssignFleet
                        {
                            BusId = vehicle.Id,
                            DriverId = driverId,
                            CaretakerId = caretakerId
                        };

                        await _context.AssignFleet.AddAsync(assignFleet);
                        await _context.SaveChangesAsync(); // Save AssignFleet
                    }

                    await transaction.CommitAsync();
                    return vehicle;
                }
                catch (Exception ex)
                {
                    await transaction.RollbackAsync();
                    throw new KeyNotFoundException($"Error occurred while saving the vehicle and assign fleet: {ex.Message}", ex);
                }
            }
        }
        public async Task<List<VehicleManagement>> GetAllVehiclesAsync(int schoolId)
        {
            return await _context.vehicles
                .Where(s => s.schoolId == schoolId)
                .Include(v => v.School)
                .Include(v => v.AssignBuses)
                    .ThenInclude(af => af.Driver)
                .Include(v => v.AssignBuses)
                    .ThenInclude(af => af.Caretaker)
                .ToListAsync();
        }
        public async Task<List<VehicleManagement>> GetAllvehiclesbystatus(int schoolId)
        {
            return await _context.vehicles.Where(s=>s.schoolId==schoolId && s.Status.ToLower() == "active").Include(v=>v.School).ToListAsync();
        }
        public async Task<VehicleManagement?> GetVehicleByIdAsync(int id)
        {
            var vehicle = await _context.vehicles
                .Include(c => c.School)
                               .FirstOrDefaultAsync(c => c.Id == id);

            if (vehicle == null) return null;

            return vehicle;

        }
        public async Task<VehicleManagement?> DeleteVehicleAsync(int vehicleId)
        {
            VehicleManagement? vehicle = await GetVehicleByIdAsync(vehicleId);
            if (vehicle == null) return null;

            // Delete related AssignFleet records first
            var assignedFleets = _context.AssignFleet.Where(f => f.AssignFleetId == vehicleId);
            _context.AssignFleet.RemoveRange(assignedFleets);

            await _context.SaveChangesAsync(); // Save changes before deleting vehicle

            _context.vehicles.Remove(vehicle);
            await _context.SaveChangesAsync();
            return vehicle;
        }
        private string UpdateIfNotNull(string newValue, string existingValue)
        {
            return !string.IsNullOrEmpty(newValue) ? newValue : existingValue;
        }
        public async Task<VehicleDocumentStatusDTO?> GetVehicleDocumentStatusAsync(int vehicleId)
        {
            var vehicle = await _context.vehicles
                .Include(v => v.DriverManagement)
                .FirstOrDefaultAsync(v => v.Id == vehicleId);

            if (vehicle == null) return null;
            //var driverLicense = vehicle.DriverManagement?.FirstOrDefault()?.licenseDocuments;

            return new VehicleDocumentStatusDTO
            {
                VehicleCode = vehicle.vehicleNumber,
                //DrivingLicense = !string.IsNullOrEmpty(driverLicense) ? 1 : 0,
                VehicleRegistrationdocuments = !string.IsNullOrEmpty(vehicle.vehicleRegistrationDoc) ? 1 : 0,
                VehiclePollutioncontroldocuments = !string.IsNullOrEmpty(vehicle.PUCcertificates) ? 1 : 0,
                Vehiclefitnesscertificates= !string.IsNullOrEmpty(vehicle.fitnesscertificate) ? 1 : 0,
                VehicleInsurance = !string.IsNullOrEmpty(vehicle.insuranceDocument) ? 1 : 0,
                VehicleImage = !string.IsNullOrEmpty(vehicle.BusImageName) ? 1 : 0
            };
        }
        public async Task<List<VehicleDocumentStatusDTO>> SearchVehiclesAsync(string? vehicleCode, int? seatCapacity)
        {
            var query = _context.vehicles.AsQueryable();

            if (!string.IsNullOrEmpty(vehicleCode))
            {
                query = query.Where(v => v.vehicleNumber.Contains(vehicleCode));
            }

            if (seatCapacity.HasValue)
            {
                query = query.Where(v => v.seatcapacity == seatCapacity);
            }

            var vehicles = await query.ToListAsync();

            return vehicles.Select(v => new VehicleDocumentStatusDTO
            {
                VehicleCode = v.vehicleNumber,
                DrivingLicense = !string.IsNullOrEmpty(v.driversLicense) ? 1 : 0,
                VehicleInsurance = !string.IsNullOrEmpty(v.insuranceDocument) ? 1 : 0,
                VehicleImage = !string.IsNullOrEmpty(v.BusImageName) ? 1 : 0
            }).ToList();
        }
        public async Task<VehicleManagement?> UpdateVehicleAsync(int vehicleId, VehicleManagement updatedVehicle, string? driverId, string? caretakerId)
        {
            var vehicle = await _context.vehicles
                .Include(v => v.AssignBuses) // Ensure AssignFleet data is loaded
                .FirstOrDefaultAsync(s => s.Id == vehicleId);

            if (vehicle is null) return null;

            // Check if the school exists
            var schoolExists = await _schoolInterface.GetSchoolDetails(updatedVehicle.schoolId) != null;
            if (!schoolExists)
            {
                throw new KeyNotFoundException($"Invalid SchoolId: No school found for SchoolId: {updatedVehicle.schoolId}.");
            }

            // Check for duplicate vehicle number
            bool existingVehicleByNumber = await _context.vehicles
                .AnyAsync(v => v.vehicleNumber == updatedVehicle.vehicleNumber.Trim() && v.Id != vehicleId);
            if (existingVehicleByNumber)
            {
                throw new KeyNotFoundException("A vehicle with the same vehicle number already exists.");
            }

            // Update vehicle fields
            vehicle.vehicleNumber = updatedVehicle.vehicleNumber;
            vehicle.registrationNumber = updatedVehicle.registrationNumber;
            vehicle.type = updatedVehicle.type;
            vehicle.VehicleModel = updatedVehicle.VehicleModel;
            vehicle.seatcapacity = updatedVehicle.seatcapacity;
            vehicle.VehicleMake = updatedVehicle.VehicleMake;
            vehicle.schoolId = updatedVehicle.schoolId;
            vehicle.Status = updatedVehicle.Status;

            // Update documents if provided
            // Retain old documents if new ones are not provided
            vehicle.vehicleRegistrationDoc = !string.IsNullOrEmpty(updatedVehicle.vehicleRegistrationDoc)
                                              ? updatedVehicle.vehicleRegistrationDoc
                                              : vehicle.vehicleRegistrationDoc;

            vehicle.insuranceDocument = !string.IsNullOrEmpty(updatedVehicle.insuranceDocument)
                                        ? updatedVehicle.insuranceDocument
                                        : vehicle.insuranceDocument;

            vehicle.PUCcertificates = !string.IsNullOrEmpty(updatedVehicle.PUCcertificates)
                                      ? updatedVehicle.PUCcertificates
                                      : vehicle.PUCcertificates;

            vehicle.fitnesscertificate = !string.IsNullOrEmpty(updatedVehicle.fitnesscertificate)
                                         ? updatedVehicle.fitnesscertificate
                                         : vehicle.fitnesscertificate;

            if (!string.IsNullOrEmpty(updatedVehicle.BusImageName))
            {
                vehicle.BusImageName = updatedVehicle.BusImageName;
            }

           
            // Check if the driver exists in the database
            if (!string.IsNullOrEmpty(driverId))
            {
                bool driverExists = await _context.Users.AnyAsync(d => d.Id == driverId);
                if (!driverExists)
                {
                    throw new KeyNotFoundException($"Driver  does not exist.");
                }
            }

            // Check if the caretaker exists in the database
            if (!string.IsNullOrEmpty(caretakerId))
            {
                // Fix: CaretakerId is string in AssignFleet, so check by string
                bool caretakerExists = await _context.Users.AnyAsync(c => c.Id == caretakerId);
                if (!caretakerExists)
                {
                    throw new KeyNotFoundException($"Caretaker  does not exist.");
                }
            }
            // Update or Remove AssignFleet (Driver and Caretaker)
            var existingFleetAssignment = await _context.AssignFleet.FirstOrDefaultAsync(f => f.BusId == vehicleId);

            if (existingFleetAssignment != null)
            {
                if (string.IsNullOrEmpty(driverId) && string.IsNullOrEmpty(caretakerId))
                {
                    // If both driverId and caretakerId are null, remove the row completely
                    _context.AssignFleet.Remove(existingFleetAssignment);
                }
                else
                {
                    // If driverId is provided, validate and update it
                    if (!string.IsNullOrEmpty(driverId))
                    {
                        bool driverAssigned = await _context.AssignFleet.AnyAsync(f => f.DriverId == driverId && f.BusId != vehicleId);
                        if (driverAssigned)
                        {
                            throw new KeyNotFoundException("Driver is already assigned to another bus.");
                        }
                        existingFleetAssignment.DriverId = driverId;
                    }
                    else
                    {
                        existingFleetAssignment.DriverId = null;
                    }

                    // If caretakerId is provided, validate and update it
                    if (!string.IsNullOrEmpty(caretakerId))
                    {
                        bool caretakerAssigned = await _context.AssignFleet.AnyAsync(f => f.CaretakerId == caretakerId && f.BusId != vehicleId);
                        if (caretakerAssigned)
                        {
                            throw new KeyNotFoundException("Caretaker is already assigned to another bus.");
                        }
                        existingFleetAssignment.CaretakerId = caretakerId;
                    }
                    else
                    {
                        existingFleetAssignment.CaretakerId = null; //  null
                    }
                }
            }
            else
            {
                if (!string.IsNullOrEmpty(driverId) || !string.IsNullOrEmpty(caretakerId))
                {
                    if (!string.IsNullOrEmpty(driverId))
                    {
                        bool driverAssigned = await _context.AssignFleet.AnyAsync(f => f.DriverId == driverId);
                        if (driverAssigned)
                        {
                            throw new KeyNotFoundException("Driver is already assigned to another bus.");
                        }
                    }

                    if (!string.IsNullOrEmpty(caretakerId))
                    {
                        bool caretakerAssigned = await _context.AssignFleet.AnyAsync(f => f.CaretakerId == caretakerId);
                        if (caretakerAssigned)
                        {
                            throw new KeyNotFoundException("Caretaker is already assigned to another bus.");
                        }
                    }

                    var newAssignment = new AssignFleet
                    {
                        BusId = vehicleId,
                        DriverId = !string.IsNullOrEmpty(driverId) ? driverId : null,
                        CaretakerId = !string.IsNullOrEmpty(caretakerId) ? caretakerId: null
                    };

                    await _context.AssignFleet.AddAsync(newAssignment);
                }
            }

            // Save changes to the database
            await _context.SaveChangesAsync();

            return vehicle;
        }

        public class NotFoundException : Exception
        {
            public NotFoundException(string message) : base(message)
            {
            }
        }

        public async Task<VehicleDetailsDTO> GetVehicleDetailsByStudentIdAsync(int studentId)
        {
            var student = await _context.Students
                .Include(s => s.StudentTransportAllocations)
                .ThenInclude(sta => sta.BusRoutes)
                .ThenInclude(br => br.VehicleManagement)
                .FirstOrDefaultAsync(s => s.StudentId == studentId && s.IsBusFacilityEnabled);

            if (student == null)
            {
                throw new NotFoundException($"Student not found or bus facility not enabled for student ID: {studentId}");
            }

            if (student.StudentTransportAllocations == null)
            {
                throw new NotFoundException($"No transport allocation found for student ID: {studentId}");
            }

            var busRoute = student.StudentTransportAllocations.BusRoutes;
            if (busRoute == null)
            {
                throw new NotFoundException($"No bus route found for student ID: {studentId}");
            }

            var vehicle = busRoute.VehicleManagement;
            if (vehicle == null)
            {
                throw new NotFoundException($"No vehicle found for student ID: {studentId}");
            }

            return new VehicleDetailsDTO
            {
                VehicleId = vehicle.Id,
                VehicleNumber = vehicle.vehicleNumber,
                VehicleModel = vehicle.VehicleModel ?? string.Empty,
                Type = vehicle.type,
                RegistrationNumber = vehicle.registrationNumber ?? string.Empty,
                SeatCapacity = vehicle.seatcapacity,
                Status = vehicle.Status,
                BusImageName = vehicle.BusImageName ?? string.Empty,
                VehicleMake = vehicle.VehicleMake,
                LastServiceDate = vehicle.lastServiceDate,
                NextServiceDueDate = vehicle.nextServiceDueDate,
                InsuranceNo = vehicle.insuranceNO ?? string.Empty,
                InsuranceExpiryDate = vehicle.insuranceExpiryDate,
                PollutionControlCertificateNo = vehicle.pollutionControlCertificateNO ?? string.Empty,
                PUCExpiryDate = vehicle.PUCExpiryDate,
                FuelType = vehicle.fueltype,
                OdometerReading = vehicle.odometerReading ?? string.Empty
            };
        }
    }
}
