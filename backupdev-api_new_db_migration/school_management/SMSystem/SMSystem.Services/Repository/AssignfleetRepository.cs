using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using SMSystem.Entity.DatabaseContext;
using SMSystem.Entity.ModelDTO.vehicleDTO;
using SMSystem.Entity.Models;
using SMSystem.Services.Interfaces;

namespace SMSystem.Services.Repository
{
    public class AssignfleetRepository : AssignFleetInterface
    {
        private readonly ApplicationDbContext _context;

        public AssignfleetRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<AssignFleet> AssignDriverAndCaretakerAsync(AssignVehiclesDTO dto)
        {
            // Check if bus exists
            var busExists = await _context.vehicles.AnyAsync(b => b.Id == dto.VehicleId);
            if (!busExists)
            {
                throw new Exception($"Bus  does not exist.");
            }

            // Validate driver
            var driverExists = await _context.Users.AnyAsync(d => d.Id == dto.DriverId);
            if (!driverExists)
            {
                throw new Exception($"Driver with ID  does not exist.");
            }

            var driverAssigned = await _context.AssignFleet.AnyAsync(a => a.DriverId == dto.DriverId && a.BusId != dto.VehicleId);
            if (driverAssigned)
            {
                throw new Exception($"Driver  is already assigned to another bus.");
            }

            // Validate caretaker
            var caretakerExists = await _context.Users.AnyAsync(c => c.Id == dto.CaretakerId);
            if (!caretakerExists)
            {
                throw new Exception($"Caretaker with ID does not exist.");
            }

            var caretakerAssigned = await _context.AssignFleet.AnyAsync(a => a.CaretakerId == dto.CaretakerId && a.BusId != dto.VehicleId);
            if (caretakerAssigned)
            {
                throw new Exception($"Caretaker  is already assigned to another bus.");
            }

            // Check if an assignment already exists for the bus
            var existingAssignment = await _context.AssignFleet.FirstOrDefaultAsync(a => a.BusId == dto.VehicleId);

            if (existingAssignment != null)
            {
                // Update existing row
                existingAssignment.DriverId = dto.DriverId;
                existingAssignment.CaretakerId = dto.CaretakerId;
            }
            else
            {
                // Create new assignment if none exists
                var newAssignment = new AssignFleet
                {
                    BusId = dto.VehicleId,
                    DriverId = dto.DriverId,
                    CaretakerId = dto.CaretakerId
                };

                await _context.AssignFleet.AddAsync(newAssignment);
                existingAssignment = newAssignment;
            }

            await _context.SaveChangesAsync();
            return existingAssignment;
        }


        public async Task<List<AssignFleet>> GetAllBusAssignmentsAsync()
        {
            return await _context.AssignFleet
                .Include(ab => ab.Bus)
                .Include(ab => ab.Driver)
                .Include(ab => ab.Caretaker)
                .ToListAsync();
        }

        public async Task<AssignFleet> GetAssignmentByIdAsync(int id)
        {
            return await _context.AssignFleet
                .Include(ab => ab.Bus)
                .Include(ab => ab.Driver)
                .Include(ab => ab.Caretaker)
                .FirstOrDefaultAsync(ab => ab.AssignFleetId == id);
        }

        public async Task<bool> RemoveAssignmentAsync(int id)
        {
            var assignment = await _context.AssignFleet.FindAsync(id);

            if (assignment == null) return false;
            _context.AssignFleet.Remove(assignment);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<AssignFleet> UpdateAssignmentAsync(int id, AssignVehiclesDTO dto)
        {
            // Validate if the bus exists
            var busExists = await _context.vehicles.AnyAsync(b => b.Id == dto.VehicleId);
            if (!busExists)
            {
                throw new Exception($"Bus with ID {dto.VehicleId} does not exist.");
            }

            // Validate if the driver exists
            var driverExists = await _context.Users.AnyAsync(d => d.Id == dto.DriverId);
            if (!driverExists)
            {
                throw new Exception($"Driver with ID {dto.DriverId} does not exist.");
            }

            // Validate if the caretaker exists
            var caretakerExists = await _context.Users.AnyAsync(c => c.Id == dto.CaretakerId);
            if (!caretakerExists)
            {
                throw new Exception($"Caretaker with ID {dto.CaretakerId} does not exist.");
            }

            // Check if the vehicle is already assigned to another driver/caretaker
            var vehicleAssignment = await _context.AssignFleet
                .FirstOrDefaultAsync(a => a.BusId == dto.VehicleId && a.AssignFleetId != id);
            if (vehicleAssignment != null)
            {
                throw new Exception($"Vehicle {dto.VehicleId} is already assigned to Driver {vehicleAssignment.DriverId} and Caretaker {vehicleAssignment.CaretakerId}.");
            }

            // Check if the driver is already assigned to another vehicle
            var driverAssignment = await _context.AssignFleet
                .FirstOrDefaultAsync(a => a.DriverId == dto.DriverId && a.AssignFleetId != id);
            if (driverAssignment != null)
            {
                throw new Exception($"Driver {dto.DriverId} is already assigned to Vehicle {driverAssignment.BusId}.");
            }

            // Check if the caretaker is already assigned to another vehicle
            var caretakerAssignment = await _context.AssignFleet
                .FirstOrDefaultAsync(a => a.CaretakerId == dto.CaretakerId && a.AssignFleetId != id);
            if (caretakerAssignment != null)
            {
                throw new Exception($"Caretaker {dto.CaretakerId} is already assigned to Vehicle {caretakerAssignment.BusId}.");
            }

            // Check if the assignment exists
            var assignment = await _context.AssignFleet.FirstOrDefaultAsync(a => a.AssignFleetId == id);
            if (assignment == null)
            {
                throw new Exception($"Assignment with ID {id} does not exist.");
            }

            // Update the assignment
            assignment.BusId = dto.VehicleId;
            assignment.DriverId = dto.DriverId;
            assignment.CaretakerId = dto.CaretakerId;


            _context.AssignFleet.Update(assignment);
            await _context.SaveChangesAsync();

            return assignment;
        }





    }
}
