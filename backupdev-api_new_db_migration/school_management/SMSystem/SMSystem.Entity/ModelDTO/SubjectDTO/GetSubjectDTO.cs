using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Entity.ModelDTO.SubjectDTO
{
    public class GetSubjectDTO
    {
        public int SubjectId { get; set; }
        public int SchoolId { get; set; }
        public string? Name { get; set; }
        public string? subjectcode { get; set; }
        public int? academicstageId { get; set; }
        public string academicstagename { get; set; }
        public int? departmentId { get; set; }
        public string departmentname { get; set; }
        public int? SubjectTypeValue { get; set; }
        public int? CategorySubjectValue { get; set; }

        public string SubjectTypeName { get; set; } = string.Empty;
        public string categorysubject { get; set; } = string.Empty;
        public List<int> streamIds { get; set; }
        public List<string> streamNames { get; set; }

    }
    public class SubjectDTO
    {
        public int SubjectId { get; set; }
        public string Name { get; set; }
        public int? SubjectTypeValue { get; set; } // numeric value of enum
        public string? SubjectTypeName { get; set; } //
    }

}
