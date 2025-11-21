using SMSystem.Entity.ModelDTO.TeacherfilterDTO;
using SMSystem.Entity.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Services.Mappers
{
    public static class TeacherfilterMapper
    {
        public static filterresponsedto ToTeacherDTO(this Teacher teacher)

        {
            // Check if the teacher is assigned to any class and division
            var classTeacherAssignment = teacher.Assignteachers
                .FirstOrDefault(); // Assuming a teacher can be class teacher if assigned to any class/division

            return new filterresponsedto
            {
                Name = $"{teacher.FirstName} {teacher.MiddleName} {teacher.LastName}".Trim(),
                
                DateOfJoin = teacher.DateOfJoin,
                SubjectName = string.Join(", ", teacher.TeacherSubject.Select(ts => ts.Subject.Name)),
                // If the teacher is assigned to a class and division, consider them the class teacher
                ClassTeacherOf = classTeacherAssignment != null
            ? $"{classTeacherAssignment.Class.Name} - {classTeacherAssignment.division.Name}"
            : null
            };
        }

    }
}
