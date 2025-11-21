using SMSystem.Entity.Models.Shared;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Entity.ModelDTO.SubjectDTO
{
    public class UpdateSubjectDTO
    {
        public int SchoolId { get; set; }

        [Required(ErrorMessage = "Subject Name is required")]
        [StringLength(100, MinimumLength = 2, ErrorMessage = "Subject Name must be between 2 and 100 characters")]
        [RegularExpression(@"^[A-Za-z0-9\s\-\&\(\)]+$", ErrorMessage = "Subject Name can only contain letters, numbers, spaces, hyphens, ampersands, and parentheses")]
        public string Name{ get; set; }
 
        public string SubjectCode { get; set; }
        public int academicstageId { get; set; }
        public int? departmentId { get; set; }
        public SubjectTypeEnum? SubjectType { get; set; }
        public categorysubject? categorysubject { get; set; }
        public List<Updatestream>? streamupdate { get; set; }
    }
    public class Updatestream
    {

        public int streamId { get; set; }
    }

}
