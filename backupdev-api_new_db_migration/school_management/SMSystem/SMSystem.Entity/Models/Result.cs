using Microsoft.EntityFrameworkCore.Metadata.Internal;
using SMSystem.Entity.Security;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Entity.Models
{
    public class Result {

        [Key]
        public int ResultId { get; set; }
        public int SchoolId { get; set; }
        public int classId { get; set; }
        public int divisionId { get; set; }
        [ForeignKey("Teacher")]
        public string? TeacherId { get; set; }
        public virtual Applicationuser? Teacher { get; set; }
        public int subjectId { get; set; }
        public int examtypeId { get; set; }
        public int academicYearId { get; set; }
        public int? ExamScore { get; set; }  // Add this property
        public int? AssignmentScore { get; set; }
        public string? OverallGrade { get; set; }

        //public enum PublishExam
        //{
        //    NotPublished,
        //    Published,
        //}
        //public PublishExam? publishExam { get; set; }
        //Navigation Property
        public Class Class { get; set; }
        public Division divisions { get; set; }
        public School School { get; set; }
        public AcademicYear AcademicYear { get; set; }
        public Subject subjects { get; set; }

        public ExamTimeTable examTimeTable { get; set; }
        public ICollection<Studentresults> studentsresults { get; set; }


    }
}
