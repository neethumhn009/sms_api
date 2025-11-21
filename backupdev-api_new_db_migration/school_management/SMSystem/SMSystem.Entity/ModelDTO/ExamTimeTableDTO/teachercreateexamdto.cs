using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;

namespace SMSystem.Entity.ModelDTO.ExamTimeTableDTO
{
    public class teachercreateexamdto
    {
        public string? createdbyid { get; set; }
        [Required(ErrorMessage = "Exam Name is required.")]
        public string? ExamName { get; set; }
        public int academicyearId { get; set; }
        public int schoolId { get; set; }
        public int examtypecategoryId { get; set; }

        //public int classId { get; set; }
        public List<int> classId { get; set; }

        public List<int> DivisionId { get; set; }
        public List<CreateteacherSubjectExamDTO> Subjects { get; set; }
    }
    public class CreateteacherSubjectExamDTO
    {
        public int SubjectId { get; set; } // ID of the subject
        [Required(ErrorMessage = "Exam Date is required.")]
        public DateOnly ExamDate { get; set; } // Date of the exam for this subject
        [Required(ErrorMessage = "ExamStartTime  required.")]
        [RegularExpression(@"^(0?[1-9]|1[0-2]):[0-5][0-9]\s?(AM|PM)$", ErrorMessage = "Exam Start Time must be in the format hh:mm AM/PM.")]
        public string ExamStartTime { get; set; } // Start time of the exam
        [Required(ErrorMessage = "ExamEndTime  required.")]
        [RegularExpression(@"^(0?[1-9]|1[0-2]):[0-5][0-9]\s?(AM|PM)$", ErrorMessage = "Exam End Time must be in the format hh:mm AM/PM.")]
        public string ExamEndTime { get; set; } // End time of the exam
        [Required(ErrorMessage = "Total Duration  required.")]

        public string TotalDuration { get; set; }
        [Required(ErrorMessage = "ExamTotalQuestion is required.")]
        [Range(1, int.MaxValue, ErrorMessage = "Exam Total Questions must be greater than zero.")]
        public int ExamTotalQuestions { get; set; }



        [Required(ErrorMessage = "ExamTotalMark is required.")]
        [Range(1, int.MaxValue, ErrorMessage = "Exam Total Marks must be greater than zero.")]
        public int ExamTotalMarks { get; set; }
        [Required(ErrorMessage = "Minimum Mark required.")]
        [Range(1, int.MaxValue, ErrorMessage = "Exam Minimum Marks must be zero or greater.")]
        public int ExamMinimumMarks { get; set; }
        public string? portions { get; set; }
    }
}
