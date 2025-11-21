using SMSystem.Entity.Models.Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Entity.ModelDTO.LeaveRequest
{
    public class GetLeaveRequestDto
    {
        public int Id { get; set; }
        public string ParentId { get; set; }
        public int? academicyearId { get; set; }
        public CategoryLeave? CategoryLeave { get; set; }
        public int StudentId { get; set; }
        public string TeacherId { get; set; }
        public int SchoolId {  get; set; }
        public string? SubmittedFileName { get; set; }
        public string FromDate { get; set; }
        public string ToDate { get; set; }
        public string Reason { get; set; }
        public int DaysCount { get; set; }
        public string Status { get; set; }
        public string StudentName { get; set; }

        public string ClassName { get; set; }

        public string DivisionName { get; set; }
    }
    public class StudentLeaveParentDTO
    {
        public int StudentId { get; set; }
        public string? StudentImage { get; set; }
        public Gender? Gender { get; set; }
        public int? RollNo { get; set; }
        public string Name { get; set; } = string.Empty;
        public string? LeaveStatus { get; set; } // "On Leave" or null
        public string? ParentId { get; set; }
        public string? ParentName { get; set; }
        public int? classId { get; set; }
        public string? ClassName { get; set; }
        public int? divisionId { get; set; }
        public string? divisionName { get; set; }
        public int LeaveCount { get; set; }

    }
    public class LeaveRequestDto
    {
        public int Id { get; set; }
        public int StudentId { get; set; }
        public string StudentName { get; set; }
        public string parentId { get; set; }
        public string ClassName { get; set; }
        public string DivisionName { get; set; }
        public CategoryLeave ?CategoryLeave { get; set; }
        public DateTime FromDate { get; set; }
        public DateTime ToDate { get; set; }
        public int DaysCount { get; set; }
        public string Reason { get; set; }
        public string? SubmittedFileName { get; set; }
        public LeaveRequestStatus Status { get; set; }
    }



}
