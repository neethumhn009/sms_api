using SMSystem.Entity.ModelDTO.ParentCommunicationDTO;
using SMSystem.Entity.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Services.Mappers
{
    public static class ParentCommunicationMapper
    {
        public static GetParentCommunicationDTO ToGetParentCommunication(this ParentCommunication ParentCommunication)
        {

            var TeacherData = ParentCommunication.Teacher != null ? new Teacher
            {
                Id = ParentCommunication.Teacher.Id,
                FirstName = ParentCommunication.Teacher.FirstName
            } : new Teacher { FirstName = "no Class assigned" };


            return new GetParentCommunicationDTO
            {
                CommunicationId = ParentCommunication.CommunicationId,
                Reply = ParentCommunication.Reply,
                ParentId = ParentCommunication.ParentId,
                TeacherId = ParentCommunication.TeacherId,
                Teacher = TeacherData.ToGetTeacher(),
            };
        }

        // Conveting the CreateParentCommunicationDTO data into ParentCommunication to insert into database 
        // DTO came from the request body
        // controling Client to overposting the ParentCommunication data, like ParentCommunication Id , adminssionNumber is autogentrating so there is no need to create by the client
        public static ParentCommunication ToCreateParentCommunication(this CreateParentCommunicationDTO ParentCommunicationDto)
        {
            return new ParentCommunication
            {
                Reply = ParentCommunicationDto.Reply,
                ParentId = ParentCommunicationDto.ParentId,
                TeacherId = ParentCommunicationDto.TeacherId,
            };

        }
    }
}
