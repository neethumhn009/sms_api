using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SMSystem.Entity.ModelDTO.ResultsDTO;
using SMSystem.Entity.Models.Shared;
using static SMSystem.Entity.Models.Result;

namespace SMSystem.Entity.ModelDTO.ResultsDTO
{
    public class GetresultsDTO
    {
        public int schoolId { get; set; }
        public int classId { get; set; }
        public string? TeacherId { get; set; }
        public int divisionId { get; set; }
        public int academicyearId { get; set; }
        public string SubjectName { get; set; } = null!;
        public int examId { get; set; }
        public int ResultId { get; set; }
        //public PublishExam? publishExam { get; set; }

        public List<GetStudentResultDTO> StudentResults { get; set; }
    }
    public class GetStudentResultDTO
    {
      
        public int studentId { get; set; }
        public string WrittenMarks { get; set; }
        public string? PracticalMarks { get; set; }
        public string? InternalMarks { get; set; }
        public string VivaMarks { get; set; }
        public string? Grade { get; set; } 

        //public int gradeid { get; set; }
        //public Teachercomment? Teachercomment { get; set; }
    }
}
