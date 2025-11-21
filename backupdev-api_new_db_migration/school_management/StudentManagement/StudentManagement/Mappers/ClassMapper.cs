using StudentManagement.Models;
using StudentManagement.ModelsDTO.Class;

namespace StudentManagement.Mappers
{
    public static class ClassMapper
    {
        public static GetClassDTO ToClassDTO(this Class classDTO)
        {

            return new GetClassDTO
            {
                Id = classDTO.Id,
                Title = classDTO.Title
            };
        }

        public static Class ToCreateClassDTO(this CreateClassDTO ClassDTO)
        {

            return new Class
            {

                Title = ClassDTO.Title
            };
        }
    }
}
