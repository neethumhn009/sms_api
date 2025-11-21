using SMSystem.Entity.DatabaseContext;
using SMSystem.Entity.ModelDTO.AssignTeacherDTO;
using SMSystem.Entity.Models;
using SMSystem.Entity.Security;

namespace SMSystem.Services.Mappers
{
    public static class AssignTeacherMapper
    {
        public static GetAssignDTO ToGetAssignTeacherResponse(this List<AssignTeacher> assignments)
        {
            if (assignments == null || !assignments.Any())
                return null;

            var firstAssignment = assignments.First();
            return new GetAssignDTO
            {
                SchoolId = firstAssignment.SchoolId,
                TeacherId = firstAssignment.teacher_id,
                TeacherName = firstAssignment.teacher != null
                    ? $"{firstAssignment.teacher.FirstName} " +
                      $"{(string.IsNullOrWhiteSpace(firstAssignment.teacher.MiddleName) ? "" : firstAssignment.teacher.MiddleName + " ")}" +
                      $"{firstAssignment.teacher.LastName}"
                    : null,
                Assignments = assignments.Select(a => new AssignClassDivisionDTO
                {
                    AssignTeacherId = a.assign_teacherId,
                    ClassId = a.class_id,
                    ClassName = a.Class != null ? a.Class.Name : null,
                    DivisionId = a.div_id,
                    DivisionName = a.division != null ? a.division.Name : null,
                }).ToList()
            };
        }


        public static GetStudentClassTeacherDto ToGetStudentClassTeacher(this Applicationuser teacher)
        {
            string fullName = string.Join(" ", new[]
    {
        teacher.FirstName,
        string.IsNullOrWhiteSpace(teacher.MiddleName) ? null : teacher.MiddleName,
        teacher.LastName
    }.Where(name => !string.IsNullOrWhiteSpace(name)));
            return new GetStudentClassTeacherDto
            {
                Id = teacher.Id,
                ClassTeacherName = fullName,
                Email = teacher.Email,
              
                PhoneNumber = teacher.PhoneNumber
            };
        }

        public static List<AssignTeacher> ToAssignTeacherEntities(this CreateAssignDTO createAssignDTO)
        {
            var assignTeacherEntities = new List<AssignTeacher>();

            foreach (var classWithDivisions in createAssignDTO.Classes)
            {
                foreach (var divisionId in classWithDivisions.DivisionIds)
                {
                    var assignTeacher = new AssignTeacher
                    {
                        SchoolId = createAssignDTO.schoolId,
                        class_id = classWithDivisions.ClassId,
                        div_id = divisionId,
                        teacher_id = createAssignDTO.teacher_id
                    };

                    assignTeacherEntities.Add(assignTeacher);
                }
            }

            return assignTeacherEntities;
        }

        public static GetAssignTeacherClassDto ToGetAssignTeacherClass(this AssignTeacher teacher)
        {
            return new GetAssignTeacherClassDto
            {
                ClassId = teacher.class_id,
                ClassName = teacher.Class?.Name ?? string.Empty,
                DivisionId = teacher.div_id,
                DivisionName = teacher.division?.Name ?? string.Empty
            };
        }
        public static List<ClassDivisionDTO> ToClassDivisionDTOs(this IEnumerable<Class> classes)
        {
            return classes.Select(c => new ClassDivisionDTO
            {
                ClassId = c.ClassId,
                ClassName = c.Name,
                Divisions = c.Divisions.Select(d => new DivisionDTO
                {
                    DivisionId = d.DivisionId,
                    DivisionName = d.Name ?? string.Empty
                }).ToList()
            }).ToList();
        }
        public static GetAssignTeacherDTO ToGetAssignTeacherDTO(Applicationuser teacher, List<AssignTeacher> assignments)
        {
            return new GetAssignTeacherDTO
            {
                SchoolId = assignments.First().SchoolId,
                TeacherId = teacher.Id,
                TeacherName = $"{teacher.FirstName} {teacher.MiddleName} {teacher.LastName}".Trim(),
                Assignments = assignments.Select(a => new AssignmentDTO
                {
                    AssignTeacherId = a.assign_teacherId,
                    ClassId = a.class_id,
                    ClassName = a.Class.Name,
                    DivisionId = a.div_id,
                    DivisionName = a.division.Name
                }).ToList()
            };
        }
      }

}




