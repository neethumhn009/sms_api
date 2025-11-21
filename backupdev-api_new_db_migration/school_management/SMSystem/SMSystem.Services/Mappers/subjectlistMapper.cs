using SMSystem.Entity.ModelDTO.ExamTimeTableDTO;
using SMSystem.Entity.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Services.Mappers
{
    public static class subjectlistMapper
    {
        public static class ClassTimetableMapper
        {
            public static ClassSubjectsDTO ToClassSubjectsDTO(List<ClassTimetable> timetables)
            {
                // Group by ClassId and ClassName
                var groupedData = timetables
                    .GroupBy(ct => new { ct.Class.ClassId, ct.Class.Name })
                    .Select(g => new ClassSubjectsDTO
                    {
                        ClassId = g.Key.ClassId,
                        ClassName = g.Key.Name,
                        Subjects = g
                            .Select(ct => new SubjectDTO
                            {
                                SubjectId = ct.subject.SubjectId,
                                SubjectName = ct.subject.Name
                            })
                            .DistinctBy(subject => subject.SubjectId) // Ensure no duplicate subjects
                            .ToList()
                    })
                    .FirstOrDefault(); // Expect only one group as ClassId is unique

                return groupedData;
            }
        }
    }
    }
    


