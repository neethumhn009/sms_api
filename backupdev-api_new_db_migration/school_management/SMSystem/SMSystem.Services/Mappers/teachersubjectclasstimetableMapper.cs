using SMSystem.Entity.ModelDTO.ClasstimetableDTO;
using SMSystem.Entity.ModelDTO.ResultsDTO;
using SMSystem.Entity.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Services.Mappers
{
    public static class teachersubjectclasstimetableMapper
    {
        public static Teachersubjectsdto ToTeacherSubjectDTO(TeacherSubject teacherSubject)
        {
            return new Teachersubjectsdto
            {
                TeacherId = teacherSubject.Teacher.Id,
                TeacherName = teacherSubject.Teacher.FirstName,
                // Map SubjectName
            };
        }

        public static subjectsofteachers Tosubjectsofteachers(List<TeacherSubject> teacherSubjects)
        {
            if (teacherSubjects == null || !teacherSubjects.Any())
                return null;

            var firstteacher = teacherSubjects.First();
            return new subjectsofteachers
            {
                SubjectName =firstteacher.Subject.Name,
                teachers= teacherSubjects.Select(ToTeacherSubjectDTO).ToList()
            };

        }
    }
}
