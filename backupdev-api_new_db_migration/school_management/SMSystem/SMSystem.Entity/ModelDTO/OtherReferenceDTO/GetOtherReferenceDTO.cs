using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static SMSystem.Entity.Models.OtherReference;

namespace SMSystem.Entity.ModelDTO.OtherReferenceDTO
{
    public class GetOtherReferenceDTO
    {
        public int ReferenceId { get; set; }
        public string ReferenceTitle { get; set; }
        public string Author { get; set; }
        public int ClassId { get; set; }
        public string? ClassName { get; set; }
        public int DivisionId { get; set; }
        public string? DivisionName { get; set; }
        public string? SubjectName { get; set; }
        public string? SubjectTypeName { get; set; }
        public int SubjectId { get; set; }
        public int SchoolId { get; set; }
        public string? FileType { get; set; }
        public string Thumbnail { get; set; }
        public string? Link { get; set; }
        public string File { get; set; }
    }
}
