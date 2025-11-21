using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Entity.ModelDTO.Homwork
{
    public class GetHomeworkDTO
    {
        
        
            public int HomeworkId { get; set; }
            public int? schoolId { get; set;  }
             public int? academicyearId { get; set; }
            public int ClassId { get; set; }
            public int DivisionId { get; set; }
            public int SubjectId { get; set; }
            public DateOnly DueDate { get; set; }
            public DateTime? AssignedDate { get; set; }
            public string? TeacherId { get; set; }
            public string DescriptionText { get; set; } = null!;
            public string DescriptionFileName { get; set; } = null!;

        // New Fields
          //  public int RollNo { get; set; }
            public string? TeacherName { get; set; } = null!;
            public string? SubjectName { get; set; } = null!;
            public string? ClassName { get; set; } = null!;
            public string? DivisionName { get; set; } = null!;
             public string? AcademicyearName { get; set; }
           
    }

}

