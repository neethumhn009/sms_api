using SMSystem.Entity.ModelDTO.DesignationDTO;
using SMSystem.Entity.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace SMSystem.Services.Mappers
{
    public static class DesignationMapper
    {
        
        
            public static GetdesignationDTO ToGetdesignationDTO(this Designation designationDTO)
            {
                return new GetdesignationDTO
                {
                    DesignationId = designationDTO.DesignationId,
                    Name = designationDTO.Name,
                    

                };
            }
            public static Designation ToCreatedesignationDTO(this CreatedesignationDTO desDTO)
            {
                return new Designation
                {

                    Name = desDTO.Name,
                    schoolid=desDTO.schoolid,

                };

            }
        }
    }

