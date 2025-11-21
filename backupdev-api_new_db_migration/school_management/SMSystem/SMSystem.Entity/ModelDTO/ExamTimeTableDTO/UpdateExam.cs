using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;

using SMSystem.Entity.Models.Shared;


namespace SMSystem.Entity.ModelDTO.ExamTimeTableDTO
{
    public class UpdateExam
    {
        public string? createdbyid { get; set; }
        [Required(ErrorMessage = "Exam Name is required.")]
        public string? ExamName { get; set; }
        [Required(ErrorMessage = "Exam category is  required.")]

        //public int classId { get; set; }
       
        public int schoolId { get; set; }

        [Required]
        public List<int> classId { get; set; }
        //public List<CreateSubjectsExamDTO> Subjects { get; set; }
    }

}

