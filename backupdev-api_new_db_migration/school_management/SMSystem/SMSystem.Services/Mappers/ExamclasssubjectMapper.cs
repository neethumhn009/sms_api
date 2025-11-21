using SMSystem.Entity.ModelDTO.ExamTimeTableDTO;
using SMSystem.Entity.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Services.Mappers
{
    public static class ExamclasssubjectMapper
    {
        public static ExamSubjectsDTO ToExamSubjectsDTO(ExamTimeTable exam, List<ClassAndSubject> classSubjects)
        {
            return new ExamSubjectsDTO
            {
                ExamId = exam.ExamID,
                ExamName = exam.ExamName,
                ClassSubjects = classSubjects
                    .GroupBy(cs => cs.Class)
                    .Select(group => new examClassSubjectsDTO
                    {
                        ClassId = group.Key.ClassId,
                        ClassName = group.Key.Name,
                        Subjects = group.Select(cs => new examSubjectDTO
                        {
                            SubjectId = cs.Subject.SubjectId,
                            SubjectName = cs.Subject.Name
                        }).ToList()
                    }).ToList()
            };
        }
    }
}
