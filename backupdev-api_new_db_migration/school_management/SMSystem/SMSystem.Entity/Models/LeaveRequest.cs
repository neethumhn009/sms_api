using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using SMSystem.Entity.Models.Shared;

namespace SMSystem.Entity.Models
{
    public class LeaveRequest : BaseTimeEntry
    {
        public int Id { get; set; }
        public CategoryLeave? CategoryLeave { get; set; }
        [ForeignKey("parent")]
        public string ParentId { get; set; }
        public virtual Parent parent { get; set; }
        public int StudentId { get; set; }
        public int SchoolId { get; set; }
        public string TeacherId { get; set; }
        public DateTime FromDate { get; set; }
        public DateTime ToDate { get; set; }
        public string Reason { get; set; }
        public string? SubmittedFileName { get; set; }

        [NotMapped]
        public IFormFile? SubmittedFile { get; set; }
        public int DaysCount { get; set; }
        //public int? ClassId { get; set; }
        public LeaveRequestStatus Status { get; set; } = LeaveRequestStatus.Applied;
        [ForeignKey("AcademicYear")]
        public int? AcademicyearId { get; set; }
        public Student? Student { get; set; }
        public Division? Divisions { get; set; }
        public Class? Class { get; set; }
        public virtual AcademicYear? AcademicYear { get; set; }
    }
}
