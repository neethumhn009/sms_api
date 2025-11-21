using DocumentFormat.OpenXml.VariantTypes;
using Microsoft.AspNetCore.Http;
using SMSystem.Entity.Models.Shared;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Entity.ModelDTO.Homwork
{
    public class StudentStausDTO
    {
        public string? TeacherId { get; set; }
        public int HWCorectionId { get; set; }
       
        public int? StudentId { get; set; }
        public int SubjectId { get; set; }

        public string SubmittedFileName { get; set; } = null!;

        public HWStatusEnum Status { get; set; }

        [StringLength(255, ErrorMessage = "Remarks cannot be longer than 255 characters.")]
        public string? Remarks { get; set; }
        public string StudentName { get; set; } = null!;
        public int? RollNo { get; set; }
        public string? SubjectName { get; set; }
        public string? TeacherName { get; set; } = null!;
        public int classId { get; set; }
        public string ClassName { get; set; } = null!;
        public int DivisionId { get; set; }
        public string DivisionName { get; set; } = null!;

    }
    public class HomeworkStatsDTO
    {
        public int HomeworkId { get; set; }
        public string DescriptionText { get; set; }
        public string? Decriptionfile { get; set; }

        public DateOnly DueDate { get; set; }
        public string Status { get; set; } // "Active", "Overdue", or "Completed"
        public int TotalStudents { get; set; }
        public int StudentsSubmitted { get; set; }
        public int subjectId { get; set; }
        public string subjectName { get; set; }
        public int classid {get;set;}
        public string classname { get;set; }
        public int divisionid { get; set; }
        public string divisionname { get; set; }
        public DateTime? assigneddate { get; set; }

        public double CompletionRate { get; set; } // In percentage
    }
    public class HomeworkSummaryResponseDTO
    {
        public int TotalHomework { get; set; }
        public double AverageCompletionRate { get; set; }
        public List<HomeworkStatsDTO> Homeworks { get; set; } = new();
    }

    public class HomeworkDetailDTO
    {
        public int HomeworkId { get; set; }
        public string DescriptionText { get; set; }
        public string submittedfile { get; set; }
        public string SubjectName { get; set; }
        public int classid { get; set; }
        public string classname { get; set; }
        public int divisionid { get; set; }
        public string divisionname { get; set; }
        public DateTime? AssignedDate { get; set; }
        public DateOnly DueDate { get; set; }
        public int TotalStudents { get; set; }
        public int StudentsSubmitted { get; set; }
        public double CompletionRate { get; set; }
        public string Status { get; set; }
        public List<StudentHomeworkStatusDTO> Students { get; set; }
    }

    public class StudentHomeworkStatusDTO
    {
        public int StudentId { get; set; }
        public string StudentName { get; set; }
        public string? StudentProfileImage { get; set; }
        public string Status { get; set; } // Submitted / Not Submitted
        public string submitmode { get; set; }
        public DateTime? SubmittedDate { get; set; }
        public string submittedfile { get; set; }// Nullable, only present if submitted
    }

}
