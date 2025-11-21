using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Entity.Models
{
    public class Gradebook
    {
        [Key]
        public int GradebookId {  get; set; }
        public string CertificateName { get; set; }
        [Range(1, int.MaxValue, ErrorMessage = "Exam ID must be a positive integer.")]
        public int ExamId { get; set; }
        public ExamTimeTable ExamTimeTable { get; set; }
        public int SchoolId { get; set; }
        public School School { get; set; }
        public string ExamCenter { get; set; }
        public string BodyText { get; set; }
        public string FooterText { get; set; }
        public DateOnly PrintingDate { get; set; }
        public DateOnly ResultDate { get; set; }
        public string BackgroundImage { get; set; }
        public enum PublishGradebook
        {
            NotPublished,
            Published,
        }
        public PublishGradebook? publishGradebook { get; set; }
    }
}
