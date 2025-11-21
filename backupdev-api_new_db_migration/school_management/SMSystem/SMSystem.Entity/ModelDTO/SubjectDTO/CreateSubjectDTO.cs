using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;
using SMSystem.Entity.Models.Shared;

namespace SMSystem.Entity.ModelDTO.SubjectDTO
{
    public class CreateSubjectDTO
    {
        [Required(ErrorMessage = "School Id can't be null")]
        public int SchoolId { get; set; }

        [Required(ErrorMessage = "Subject Name is required")]
        [StringLength(100, MinimumLength = 2, ErrorMessage = "Subject Name must be between 2 and 100 characters")]
        [RegularExpression(@"^[A-Za-z0-9\s\-\&\(\)]+$", ErrorMessage = "Subject Name can only contain letters, numbers, spaces, hyphens, ampersands, and parentheses")]
        public string Name { get; set; }

        [Required]
        public string SubjectCode { get; set; }
        [Required]
        public int academicstageId { get; set; }
        
        public int? departmentId { get; set; }

        public SubjectTypeEnum? SubjectType { get; set; }
        public categorysubject categorysubject { get; set; }
        public List<Createstream>? streamadd { get; set; }
    }
    public class Createstream
    {
        
        public int streamId { get; set; }
    }
    public class exportsubjectDTO
    {
        public string subjectcode { get; set; }
        public string subjectname { get; set; }
        public string  subjecttype { get; set; }
        public string subjectcategory { get; set; }
        public string academicstage { get; set; }
        public string department { get; set; }
        public List<getstream> stream { get; set; }
    }
    public class getstream
    {
        public string streamname { get; set; }
    }

}
