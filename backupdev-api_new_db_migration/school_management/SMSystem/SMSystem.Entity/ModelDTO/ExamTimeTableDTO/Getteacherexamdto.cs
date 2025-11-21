using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Entity.ModelDTO.ExamTimeTableDTO
{
    public class Getteacherexamdto
    {

        public string? createdbyid { get; set; }
        public int ExamID { get; set; }
        public int examtypecategoryId { get; set; }
        public string examtypecategoryname { get; set; }
        public int? academicyearId { get; set; }
        public int schoolId { get; set; }
        public string? ExamName { get; set; }




        //public int classId { get; set; }
        //public string className { get; set; }
        public string academicyearName { get; set; }


        public List<teacherDivisionInfoDTO> Divisions { get; set; }

        public List<teacherClassInfoDTO> Class { get; set; }
        public List<teacherSubjectExamDetailsDTO> Subjects { get; set; }


    }
    public class teacherDivisionInfoDTO
    {
        public int examdivisionId { get; set; }
        public int DivisionId { get; set; }
        public string DivisionName { get; set; }
    }

    public class teacherClassInfoDTO
    {
        public int examclassId { get; set; }
        public int ClassId { get; set; }
        public string className { get; set; }
    }

    public class teacherSubjectExamDetailsDTO
    {
        public int Id { get; set; }
        public int? academicyearId { get; set; }
        public string academicyearName { get; set; }
        public int SubjectId { get; set; }
        public string SubjectName { get; set; }
        public DateOnly ExamDate { get; set; }
        public string? ExamStartTime { get; set; }

        public string? TotalDuration { get; set; }

        public string? portions { get; set; }
        public int? ExamTotalMarks { get; set; }
        public int? ExamMinimumMarks { get; set; }


    }
}
