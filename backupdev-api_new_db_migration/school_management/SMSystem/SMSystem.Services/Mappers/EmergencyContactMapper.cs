using SMSystem.Entity.ModelDTO.ClassDTO;
using SMSystem.Entity.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SMSystem.Entity.ModelDTO.EmergencyContactDTO;
using System.Net;
using Microsoft.VisualStudio.Web.CodeGenerators.Mvc.Templates.BlazorIdentity.Pages.Manage;

namespace SMSystem.Services.Mappers
{
    public static class EmergencyContactMapper
    {
        public static GetEmergencyContactDTO ToGetEmergencyContactDTO(this EmergencyContact emergencyContactmodel)
        {
            if (emergencyContactmodel is null) return null;

            return new GetEmergencyContactDTO
            {
                EmergId = emergencyContactmodel.EmergId,
                Name = emergencyContactmodel.Name,
                Relationship = emergencyContactmodel.Relationship,
                Address = emergencyContactmodel.Address,
                Mobile = emergencyContactmodel.Mobile,
                Email = emergencyContactmodel.Email,
                StudentId = emergencyContactmodel.StudentId,
            };
        }
        public static EmergencyContact ToCreateEmergencyContactDTO(this CreateEmergencyContactDTO emergencyContactmodel)
        {

            return new EmergencyContact
            {

                Name = emergencyContactmodel.Name,
                Relationship = emergencyContactmodel.Relationship,
                Address = emergencyContactmodel.Address,
                Email = emergencyContactmodel.Email,
                Mobile = emergencyContactmodel.Mobile,
                StudentId = emergencyContactmodel.StudentId
            };
        }
    }
}
