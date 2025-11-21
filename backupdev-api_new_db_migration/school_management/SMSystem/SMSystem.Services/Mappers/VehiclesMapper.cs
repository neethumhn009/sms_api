
using SMSystem.Entity.ModelDTO.vehicleDTO;
using SMSystem.Entity.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Services.Mappers
{
    public static class VehiclesMapper
    {
        public static GetvehiclesDTO TOGetvehiclesDTO(this VehicleManagement vehicles, AssignFleet assignFleet)
        {
            var vehicleDTO = new GetvehiclesDTO
            {
                Id = vehicles.Id,
                schoolId = vehicles.schoolId,
                vehicleCode = vehicles.vehicleNumber,
                vehicleRegistrationNumber=vehicles.registrationNumber,
                type = vehicles.type,
                VehicleModel = vehicles.VehicleModel,
                VehicleMake = vehicles.VehicleMake,
                seatcapacity = vehicles.seatcapacity,
                vehicleRegistrationDoc = vehicles.vehicleRegistrationDoc,
                insuranceDocument = vehicles.insuranceDocument,
                PUCcertificates = vehicles.PUCcertificates,
                fitnesscertificate = vehicles.fitnesscertificate,
                busimage=vehicles.BusImageName,
                Status = vehicles.Status,
            };

            // Check if AssignFleet is present and add the driver and caretaker information
            // Check if AssignFleet is present and add the driver and caretaker information
            if (assignFleet != null)
            {
                // Add driver details if available
                vehicleDTO.DriverId = assignFleet.DriverId;
                if (assignFleet.Driver != null)
                {
                    vehicleDTO.DriverName = $"{assignFleet.Driver.FirstName} {assignFleet.Driver.MiddleName} {assignFleet.Driver.LastName}".Trim();
                }

                // Add caretaker details if available
                vehicleDTO.CaretakerId = assignFleet.CaretakerId;
                if (assignFleet.Caretaker != null)
                {
                    vehicleDTO.CaretakerName = $"{assignFleet.Caretaker.FirstName} {assignFleet.Caretaker.MiddleName} {assignFleet.Caretaker.LastName}".Trim();
                }
            }

            return vehicleDTO;
        }

        public static VehicleManagement ToAddvehiclesDTO(this AddvehiclesDTO addvehiclesDTO)
        {
            return new VehicleManagement
            {
                schoolId = addvehiclesDTO.schoolId,
                vehicleNumber = addvehiclesDTO.vehicleCode,
                type = addvehiclesDTO.type,
                registrationNumber = addvehiclesDTO.vehicleRegistrationNumber,
                VehicleMake = addvehiclesDTO.VehicleMake,
                VehicleModel = addvehiclesDTO.VehicleModel,
                seatcapacity = addvehiclesDTO.seatcapacity,
                Status = addvehiclesDTO.Status



            };
        }
        public static VehicleManagement ToUpatevehicleDTO(this UpdatevehicleDTO DTO)
        {
            return new VehicleManagement
            {
                schoolId = DTO.schoolId,
                vehicleNumber = DTO.vehicleCode,
                type = DTO.type,
                registrationNumber = DTO.vehicleRegistrationNumber,
                VehicleMake = DTO.VehicleMake,
                VehicleModel = DTO.VehicleModel,
                seatcapacity = DTO.seatcapacity,
                Status = DTO.Status


            };
        }
        public static GetvehiclesstatusDTO TOGetvehiclesstatusDTO(this VehicleManagement vehicles)
        {
            var vehicleDTO = new GetvehiclesstatusDTO
            {
                Id = vehicles.Id,
                schoolId = vehicles.schoolId,
                vehicleNumber = vehicles.vehicleNumber,
                type = vehicles.type,
                VehicleModel = vehicles.VehicleModel,
                VehicleMake = vehicles.VehicleMake,
                seatcapacity = vehicles.seatcapacity,
                vehicleRegistrationDoc = vehicles.vehicleRegistrationDoc,
                insuranceDocument = vehicles.insuranceDocument,
                PUCcertificates = vehicles.PUCcertificates,
                fitnesscertificate = vehicles.fitnesscertificate,
                Status = vehicles.Status,
            };
            return vehicleDTO;
        }
    }
}
