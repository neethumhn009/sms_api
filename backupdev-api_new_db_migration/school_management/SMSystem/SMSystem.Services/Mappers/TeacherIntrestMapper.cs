using SMSystem.Entity.ModelDTO.TeacherIntrestDTO;
using SMSystem.Entity.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Services.Mappers
{
    public static class TeacherIntrestMapper
    {
        public static GetTeacherInterstDto ToGetTeacherIntrestDTO(this TeacherIntrest TIModel)
        {
            return new GetTeacherInterstDto
            {
                Id = TIModel.Id,
                Name = TIModel.Name
            };
        }
    }
}
