using SMSystem.Entity.ModelDTO.DeviceRFIDDTO;
using SMSystem.Entity.ModelDTO.StudentRFIDDTO;
using SMSystem.Entity.Models;
using SMSystem.Entity.Models.TransportationModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Services.Mappers
{
    public static class StudentRFIDMapper
    {
        public static GetStudentRFIDDTO ToGetStudentRFIDDTO(this StudentRFID rfidDTO)
        {

            return new GetStudentRFIDDTO
            {
                Id = rfidDTO.Id,
                SchoolId = rfidDTO.SchoolId,
                StudentId = rfidDTO.StudentId,
                StudentRFIDNumber = rfidDTO.StudentRFIDNumber,
            };
        }
        public static StudentRFID ToCreateStudentRFIDDTO(this CreateStudentRFIDDTO RfidDTO)
        {

            return new StudentRFID
            {   SchoolId = RfidDTO.SchoolId,
                StudentId = RfidDTO.StudentId,
                StudentRFIDNumber = RfidDTO.StudentRFIDNumber,
            };
        }
        public static StudentRFIDStatusDto ToStatusDto(DeviceAssignedRFID entity)
        {
            return new StudentRFIDStatusDto
            {
                VehicleCode = entity.DeviceRFID.VehicleManagement?.vehicleNumber,
                DeviceId = entity.DeviceRFID.DeviceId,
                IMEI = entity.DeviceRFID.DeviceManagement?.IMEI,
                CardId = entity.StudentRFID.StudentRFIDNumber,
                StudentName = entity.StudentRFID.Student?.FirstName + " " +
                              entity.StudentRFID.Student?.MiddelName + " " +
                              entity.StudentRFID.Student?.LastName ?? "N/A",
                Status = entity.DeviceRFIDStatus.ToString()
            };
        }
    }
}
