using SMSystem.Entity.ModelDTO.ExamTimeTableDTO;
using SMSystem.Entity.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Services.Mappers
{
    public static class ExamstudentnameMapper
    {
        public static List<Examsnamestudent> ToExamsnamestudentList(this List<ExamTimeTable> exames)
        {
            return exames.Select(exam => new Examsnamestudent
            {
                ExamID = exam.ExamID,
                ExamName = exam.ExamName,
                // Safely get the minimum date or use a default value
                ExamDate = exam.examsubjects.Any()
                    ? exam.examsubjects.Min(sub => sub.ExamDate)
                    : (DateOnly?)null // Use null or a default value
            }).ToList();
        }
    }

}
