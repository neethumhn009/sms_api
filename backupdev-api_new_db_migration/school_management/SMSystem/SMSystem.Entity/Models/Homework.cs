using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DocumentFormat.OpenXml.InkML;
using SMSystem.Entity.Security;

namespace SMSystem.Entity.Models
{
    public class Homework :BaseTimeEntry
    {
        [Key]
        public int HomeworkId { get; set; }
        [Required(ErrorMessage = "Due Date")]
        [DataType(DataType.Date)]
        public DateOnly DueDate { get; set; }
        public string DescriptionText { get; set; } = null!;
        public string ?DescriptionFileName { get; set; } = null!;
        [NotMapped]
        public IFormFile? DescriptionFile { get; set; } = null!;
        public int classId { get; set; }
        public Class Class { get; set; } = null!;
        public int DivisionId { get; set; }
        public Division Division { get; set; } = null!;
        public int SubjectId { get; set; }
        public Subject Subject { get; set; } = null!;
        public int? StudentId { get; set; } // Change here to int?
        public Student Student { get; set; } = null!;
        public string? TeacherId { get; set; } 
        public Applicationuser? Teacher { get; set; } = null!;
        [NotMapped]
        public string? StudentName { get; set; }

        [NotMapped]
        public string? TeacherName { get; set; }


        [NotMapped]
        public string ClassName { get; set; } = null!;
        [NotMapped]
        public string DivisionName { get; set; } = null!;
        [NotMapped]
        public string SubjectName { get; set; } = null!;
        public int? schoolId { get; set; }
        public virtual School School { get; set; }
        public int? academicyearId { get; set; }
        public virtual AcademicYear AcademicYear { get; set; }
        public ICollection<HomeworkCorrection> HomeworkCorrection { get; set; } = null!;
        public virtual ICollection<TeacherHomeworkNotification> TeacherHomeworkNotifications { get; set; }
    }
}
    

