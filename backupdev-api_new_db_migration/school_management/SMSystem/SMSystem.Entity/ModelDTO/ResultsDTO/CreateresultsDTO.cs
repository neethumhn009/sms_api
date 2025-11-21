using SMSystem.Entity.Models.Shared;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static SMSystem.Entity.Models.Result;

namespace SMSystem.Entity.ModelDTO.ResultsDTO
{
    public class CreateresultsDTO
    {   public int schoolId { get; set; }   
        public int classId { get; set; }
        public int divisionId { get; set; }
        public string? TeacherId { get; set; }
        public int academicyearId { get; set; }
        public int academicstageId { get; set; }
        public string SubjectName { get; set; } = null!;
        public int examId { get; set; }
        public List<CreateStudentResultDTO> StudentResults { get; set; }
    }
    public class CreateStudentResultDTO
    {
       
        public int studentId { get; set; }
        [Required]
        public string? WrittenMarks { get; set; }
        //public int gradeid { get; set; }
        public string? PracticalMarks { get; set; }
        public string? InternalMarks { get; set; }
        public string? VivaMarks { get; set; }

    }

}
