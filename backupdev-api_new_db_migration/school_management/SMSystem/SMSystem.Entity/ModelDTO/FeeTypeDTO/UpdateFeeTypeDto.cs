using System.ComponentModel.DataAnnotations;
using SMSystem.Entity.CustomValidations;
using SMSystem.Entity.Models.Shared;

namespace SMSystem.Entity.ModelDTO.FeeTypeDTO
{
    public class UpdateFeeTypeDto
    {
        //[Required(ErrorMessage = "PaymentType can't be null")]
        //public int PaymentTypeId { get; set; }
        [Required(ErrorMessage = "FeeName can't be null")]
        public string? FeeName { get; set; }

        [Required(ErrorMessage = "Academic Year can't be null")]
        public int AcademicYearId { get; set; }
        public FeeTypeTerm FeeTerm { get; set; }


    }
}
