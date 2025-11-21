using System.ComponentModel.DataAnnotations;

namespace SMSystem.Entity.ModelDTO.AcademicYearDTO
{
    public class GetStudentListByAcademicYearResponseDTO
    {
        public string? Number { get; set; }
        public string Name { get; set; }
        public string? Class { get; set; }
        public string? Division { get; set; }
        public int StudentId { get; set; }

    }
}
