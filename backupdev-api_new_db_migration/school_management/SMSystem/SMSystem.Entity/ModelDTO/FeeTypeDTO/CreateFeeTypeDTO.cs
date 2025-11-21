using System.ComponentModel.DataAnnotations;
using SMSystem.Entity.CustomValidations;
using SMSystem.Entity.Models.Shared;

namespace SMSystem.Entity.ModelDTO.FeeTypeDTO
{
    public class CreateFeeTypeDTO
    {

        [Required(ErrorMessage = "FeeName can't be null")]
        public string? FeeName { get; set; }

        [Required(ErrorMessage = "School can't be null")]
        public int SchoolId { get; set; }

        [Required(ErrorMessage = "Academic Year can't be null")]
        public int AcademicYearId { get; set; }
        public FeeTypeTerm FeeTerm { get; set; }

    }
}
