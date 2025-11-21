using System.ComponentModel.DataAnnotations;

namespace SMSystem.Entity.ModelDTO.ExtraCurricularDTO
{
    public class CreateExtraCurricular
    {
        [Required]
        public int schoolId { get; set; }
        [Required]
        [StringLength(255, ErrorMessage = "Extra Curricular cannot be longer than 255 characters.")]
        public string Name { get; set; }

    }
}
