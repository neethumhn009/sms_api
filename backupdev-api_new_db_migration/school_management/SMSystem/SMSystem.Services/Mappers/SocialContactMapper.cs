using SMSystem.Entity.ModelDTO.SocialContactDTO;
using SMSystem.Entity.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Services.Mappers
{
    public static class SocialContactMapper
    {
        public static GetSocialContactDTO ToGetSocialContactDTO(this SocialContact rfidDTO)
        {

            return new GetSocialContactDTO
            {
                Id = rfidDTO.Id,
                ContactName = rfidDTO.ContactName,
                Description = rfidDTO.Description,
                MobileNumber = rfidDTO.MobileNumber,
                SchoolId = rfidDTO.SchoolId,
                StudentId = rfidDTO.StudentId,
            };
        }
        public static SocialContact ToCreateSocialContactDTO(this CreateSocialContactDTO RfidDTO)
        {

            return new SocialContact
            {
                ContactName = RfidDTO.ContactName,
                Description = RfidDTO.Description,
                MobileNumber = RfidDTO.MobileNumber,
                SchoolId = RfidDTO.SchoolId,
                StudentId = RfidDTO.StudentId,
            };
        }
    }
}
