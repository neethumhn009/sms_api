using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Entity.ModelDTO.StreamDTO
{
    public class UpdateStreamDTO
    {
        //[RegularExpression(@"^[A-Za-z]\d{1,3}$", ErrorMessage = "Stream Code must start with a letter followed by 1 to 3 digits (e.g., A1, B01, C123).")]
        [RegularExpression(@"^(?i)ST\d{1,3}$", ErrorMessage = "StreamId must start with 'ST' followed by 1 to 3 digits like ST1, st01, ST123.")]

        public string streamCode { get; set; }

        [Required(ErrorMessage = "Stream Name is required")]
        [RegularExpression(
    @"^(?=.*[A-Za-z])[A-Za-z0-9 ()_\-\[\]\{\}/,]+$",
    ErrorMessage = "Must contain at least one letter; allowed: letters, digits, spaces, (), [], {}, _, -, /, ,")]
        public string streamname { get; set; }



        [Required(ErrorMessage = "Academic Stage ID is required")]
        [Range(1, int.MaxValue, ErrorMessage = "Academic Stage ID must be greater than 0")]
        public int academicstageId { get; set; }
    }
}
