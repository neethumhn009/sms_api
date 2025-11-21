using SMSystem.Entity.ModelDTO.TeacherCommunicationDTO;
using SMSystem.Entity.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Services.Mappers
{
    public static class TeacherCommunicationMapper
    {
        public static GetTeacherCommunicationDTO ToGetTeacherCommunication(this TeacherCommunication TeacherCommunication)
        {

            var ParentData = TeacherCommunication.Parent != null ? new Parent
            {
                Id = TeacherCommunication.Parent.Id,
                FirstName = TeacherCommunication.Parent.FirstName
            } : new Parent { FirstName = "no Class assigned" };


            return new GetTeacherCommunicationDTO
            {
                CommunicationId = TeacherCommunication.CommunicationId,
                Reply = TeacherCommunication.Reply,
                ParentId = TeacherCommunication.ParentId,
                TeacherId = TeacherCommunication.TeacherId,
                Parent = ParentData.ToGetParentDTO(),
            };
        }

        // Conveting the CreateTeacherCommunicationDTO data into TeacherCommunication to insert into database 
        // DTO came from the request body
        // controling Client to overposting the TeacherCommunication data, like TeacherCommunication Id , adminssionNumber is autogentrating so there is no need to create by the client
        public static TeacherCommunication ToCreateTeacherCommunication(this CreateTeacherCommunicationDTO TeacherCommunicationDto)
        {
            return new TeacherCommunication
            {
                Reply = TeacherCommunicationDto.Reply,
                ParentId = TeacherCommunicationDto.ParentId,
                TeacherId = TeacherCommunicationDto.TeacherId,
            };

        }
    }
}
