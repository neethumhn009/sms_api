using SMSystem.Entity.ModelDTO.GradebookDTO;
using SMSystem.Entity.ModelDTO.GradeMarkDTO;
using SMSystem.Entity.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Services.Mappers
{
    public static class GradeMarkMapper
    {
        public static GetGradeMarkDTO ToGetGradeMark(this GradeMark grademark)
        {
            return new GetGradeMarkDTO
            {
                GradeId = grademark.GradeId,
                GradeName = grademark.GradeName,
                PercentageFrom = grademark.PercentageFrom,
                PercentageUpto = grademark.PercentageUpto,
                GradePoint = grademark.GradePoint,
                Description = grademark.Description,
                schoolId=grademark.schoolid,



            };
        }

        public static GradeMark ToCreateGradeMark(this CreateGradeMarkDTO GrademarkDto)
        {
            return new GradeMark
            {
                GradeName= GrademarkDto.GradeName,
                PercentageFrom= GrademarkDto.PercentageFrom,
                PercentageUpto= GrademarkDto.PercentageUpto,
                GradePoint= GrademarkDto.GradePoint,
                Description= GrademarkDto.Description,
                schoolid=GrademarkDto.schoolId,


            };

        }
    }
}
