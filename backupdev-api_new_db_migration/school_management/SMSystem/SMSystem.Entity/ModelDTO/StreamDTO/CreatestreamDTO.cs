using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Entity.ModelDTO.StreamDTO
{
   public class CreatestreamDTO
    {
        [Required(ErrorMessage = "StreamId is required")]
        //[RegularExpression(@"^ST\d{1,3}$", ErrorMessage = "StreamId must start with 'ST' followed by 1 to 3 digits like S1, S01, S123.")]
        [RegularExpression(@"^(?i)ST\d{1,3}$", ErrorMessage = "StreamId must start with 'ST' followed by 1 to 3 digits like ST1, st01, ST123.")]

        public string streamId { get; set; }
        [Required(ErrorMessage = "Stream Name is required")]
        [RegularExpression(
    @"^(?=.*[A-Za-z])[A-Za-z0-9 ()_\-/,]+$",
    ErrorMessage = "Must contain at least one letter; allowed: letters, digits, space, (), _, -, /, ,")]
        public string streamname { get; set; }

        [Required(ErrorMessage = "AcademicstageId must present")]
        public int AcademicstageId { get; set; }
        [Required(ErrorMessage = "SchoolId must present")]
        public int SchoolId { get; set; }
    }
}
