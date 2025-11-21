using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SMSystem.Entity.Models;
using SMSystem.Entity.Models.Shared;

namespace SMSystem.Entity.ModelDTO.LeaveRequest
{
    public class GetTeacherLeaveRequestDto
    {
        public int Id { get; set; }
        public string ParentId { get; set; }
        public int StudentId { get; set; }
        public int? RollNumber { get; set; }
        public CategoryLeave? CategoryLeave { get; set; }
        public string TeacherId { get; set; }
        public int SchoolId { get; set; }
        public string? SubmittedFileName { get; set; }
        public string FromDate { get; set; }
        public string ToDate { get; set; }
        public string Reason { get; set; }
        public int DaysCount { get; set; }
        public LeaveRequestStatus Status { get; set; }
        public string StudentName { get; set; }

        public string ClassName { get; set; }

        public string DivisionName { get; set; }
        public int? academicyearId { get; set; }
        public DateTime?AppliedOn{ get; set; }
    }
}
