using Microsoft.AspNetCore.Http;
using SMSystem.Entity.Models;
using SMSystem.Entity.Models.Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Entity.ModelDTO.Homwork
{
    public class StudentHomeworkDTO
    {
        public int HomeworkId { get; set; }
        public int? academicyearId { get; set; }
        public string? academicyearName { get; set; }
        public string StudentName { get; set; } = null!;
        public int? StudentId { get; set; }
        public int? RollNo { get; set; }
        public string TeacherId { get; set; } = null!;
        public string TeacherName { get; set; } = null!;
        public int classId { get; set; }
        public string ClassName { get; set; } = null!;
        public int DivisionId { get; set; }
        public string DivisionName { get; set; } = null!;
        public int SubjectId { get; set; }
        public string SubjectName { get; set; } = null!;
        public string SubjectTypeName { get; set; } = null!;
        public DateOnly DueDate { get; set; }
        public DateTime? AssignedDate { get; set; }
        public string DescriptionText { get; set; } = null!;
        public string DescriptionFileName { get; set; } = null!;
        public HWStatusEnum Status { get; set; }
        public submitmode? submitmode { get; set; }
       
       
    }
}
