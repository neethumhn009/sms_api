using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;
using SMSystem.Entity.Models.Shared;

namespace SMSystem.Entity.Models
{

    public class HomeworkCorrection
    {
        [Key]
        public int HWCorectionId { get; set; }

        public string? SubmittedFileName { get; set; } = null!;

        [NotMapped]
        public IFormFile? SubmittedFile { get; set; } = null!;

        public DateTime SubmittedAt { get; set; }
        public HWStatusEnum Status { get; set; }
        public Reviewstatus? Reviewstatus { get; set; }
        public string Description { get; set; } = null!;

        [StringLength(255, ErrorMessage = "Remarks cannot be longer than 255 characters.")]
        public string? Remarks { get; set; }

        public string? TeacherId { get; set; }
        public Teacher Teacher { get; set; } = null!;   

        public int HomeworkId { get; set; }
        public Homework Homework { get; set; } = null!;

        public int? SubjectId { get; set; }
        public Subject Subject { get; set; } = null!;

        public int? StudentId { get; set; }
        public Student Student { get; set; } = null!;
        public submitmode? submitmode { get; set; }

      
        public string? StudentName => Student != null ?
            $"{Student.FirstName?.Trim()} {Student.MiddelName?.Trim()} {Student.LastName?.Trim()}".Trim() : "Unknown";

        public string? SubjectName => Subject?.Name;
      
        public string? TeacherName => Teacher !=null ?
           $"{Teacher.FirstName?.Trim()} {Teacher.MiddleName?.Trim()} {Teacher.LastName?.Trim()}".Trim() : "Unknown";

    }

}


