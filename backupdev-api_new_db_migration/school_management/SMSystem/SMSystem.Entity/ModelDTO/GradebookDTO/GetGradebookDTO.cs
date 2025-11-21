using SMSystem.Entity.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static SMSystem.Entity.Models.Gradebook;

namespace SMSystem.Entity.ModelDTO.GradebookDTO
{
    public class GetGradebookDTO
    {
        public int GradebookId { get; set; }
        public string CertificateName { get; set; }
        public int ExamId { get; set; }
        public int SchoolId { get; set; }
        public string ExamCenter { get; set; }
        public string ExamName { get; set; }
        public string BodyText { get; set; }
        public string FooterText { get; set; }
        public DateOnly PrintingDate { get; set; }
        public DateOnly ResultDate { get; set; }
        public string BackgroundImage { get; set; }
        public PublishGradebook? publishGradebook { get; set; }

    }
}
