using SMSystem.Entity.ModelDTO.vehicleDTO;
using SMSystem.Entity.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Services.Mappers
{
    public static class VehicleviewMapper
    {
        public static viewvehiclesDTO ToviewvehiclesDTO(this VehicleManagement vehicles)
        {
            var latestAssignment = vehicles.AssignBuses?.OrderByDescending(a => a.AssignFleetId).FirstOrDefault();

            return new viewvehiclesDTO
            {
                Id = vehicles.Id,
                schoolId = vehicles.schoolId,
                vehicleCode = vehicles.vehicleNumber,
                VehicleImage = vehicles.BusImageName,
                VehicleregistrationNumber = vehicles.registrationNumber,
                type = vehicles.type,
                VehicleModel = vehicles.VehicleModel,
                VehicleMake = vehicles.VehicleMake,
                seatcapacity = vehicles.seatcapacity,
                Status = vehicles.Status,
                DriverId = latestAssignment?.DriverId,
                DriverName = latestAssignment?.Driver != null
    ? string.Join(" ", new[] {
        latestAssignment.Driver.FirstName,
        latestAssignment.Driver.MiddleName,
        latestAssignment.Driver.LastName
    }.Where(n => !string.IsNullOrWhiteSpace(n)))
    : null,

                CaretakerId = latestAssignment?.CaretakerId,
                CaretakerName = latestAssignment?.Caretaker != null
    ? string.Join(" ", new[] {
        latestAssignment.Caretaker.FirstName,
        latestAssignment.Caretaker.MiddleName,
        latestAssignment.Caretaker.LastName
    }.Where(n => !string.IsNullOrWhiteSpace(n)))
    : null
            };
        }

    }
}
