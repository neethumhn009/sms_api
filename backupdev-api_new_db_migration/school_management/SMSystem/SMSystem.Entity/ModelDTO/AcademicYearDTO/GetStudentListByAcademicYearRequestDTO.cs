using System.ComponentModel.DataAnnotations;

namespace SMSystem.Entity.ModelDTO.AcademicYearDTO
{
    public class GetStudentListByAcademicYearRequestDTO
    {
        //[Required(ErrorMessage = "Class Id can't be null")]
        public int? ClassId { get; set; }

        //[Required(ErrorMessage = "Divison Id can't be null")]
        public int? DivisionId { get; set; }
    }
}
