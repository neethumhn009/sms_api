using SMSystem.Entity.ModelDTO.ClassDTO;
using SMSystem.Entity.ModelDTO.TeacherDTO;
using SMSystem.Entity.Models;

namespace SMSystem.Mappers
{
    public static class ClassMapper
    {
        public static GetClassDTO ToGetClassesDTO(this Class classDTO)
        {

            return new GetClassDTO
            {
                ClassId = classDTO.ClassId,
                Name = classDTO.Name,
            };
        }
        public static Class ToCreateClassesDTO(this CreateClassDTO ClassDTO)
        {

            return new Class
            {
                Name = ClassDTO.Name,
                SchoolId = ClassDTO.schoolId
            };
        }


        public static GetClassWithDivision ToGetClassWithDivision(this Class modelDto)
        {
            if (modelDto == null) throw new ArgumentNullException(nameof(modelDto));
            var academicStage = modelDto.Academicclasses?
        .Select(ac => ac.AcademicsStage)
        .FirstOrDefault();

            return new GetClassWithDivision
            {
                ClassId = modelDto.ClassId,
                Id= academicStage?.Id,
                AcademicStageName = academicStage?.levelName,

                Name = modelDto.Name,
                Stream = modelDto.Stream,
                LevelId = academicStage?.levelId,
                LevelName = academicStage?.levelName,
                Divisions = modelDto.Divisions?.Select(d => new GetDivisionWithClassTeacher(
                    d.DivisionId,
                    d.Name,
                    d.Location,
                    d.Capacity,
                    d.RoomNumber,
                    d.Assignteachers?
                        .Select(at => new TeacherInfoDto { TeacherId = at.teacher.Id,
                            Name = string.Join(" ", new[] {
                        at.teacher?.FirstName,
                        at.teacher?.MiddleName,
                        at.teacher?.LastName
                    }.Where(s => !string.IsNullOrWhiteSpace(s)))
                        })
                .Where(t => !string.IsNullOrWhiteSpace(t.Name)) // Avoid null or empty teacher names
                .ToList()
                )).ToList()
            };
        }

    }
}
