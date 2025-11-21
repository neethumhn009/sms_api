using SMSystem.Entity.ModelDTO.ResultsDTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SMSystem.Entity.Models;

namespace SMSystem.Services.Mappers
{
    public static class GetgradeMapper
    {
        public static ExamGradeDTO ToExamGradeDTO(List<GradeMark> gradeMarks)
        {
            if (gradeMarks == null || !gradeMarks.Any()) return null;


            var dto = new ExamGradeDTO
            {
                
                Grading = gradeMarks.Select(gm => new GetgradeDTO
                {
                    PercentageFrom = gm.PercentageFrom,
                    PercentageUpto = gm.PercentageUpto,
                    GradeName = gm.GradeName
                }).ToList()
            };

            return dto;
        }
    }
}
