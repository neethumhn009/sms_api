using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;

namespace SMSystem.Entity.ModelDTO.DesignationDTO
{
    public class CreatedesignationDTO
    {
        [Required(ErrorMessage = "School Id can't be null")]
        public int schoolid { get; set; }
        [RegularExpression(@"^(?=.*[A-Za-z])[A-Za-z0-9\s\-_]*$",
        ErrorMessage = "DesignationName must contain at least one letter and cannot be only numbers or special characters.")]
        public required string Name { get; set; }
    }
    public class exportdesignationDTO
    {
        public string designationname { get; set; }
    }
}
