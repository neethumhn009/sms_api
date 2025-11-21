using SMSystem.Entity.ModelDTO.LeaveDTO;
using SMSystem.Entity.ModelDTO.LeaveRequest;
using SMSystem.Entity.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Services.Mappers
{
    public static class leavestudentMapper
    {
        public static GetstudentleaveDTO ToGetstudentleaveDTO(this Leave leave)
        {
            var student = leave.student;

            // Handle null middle name safely
            var fullName = string.Join(" ",
                new[] { student.FirstName, student.MiddelName, student.LastName }
                    .Where(name => !string.IsNullOrWhiteSpace(name)));

            return new GetstudentleaveDTO
            {   
                StudentId = leave.student.StudentId,
                StudentName= $"{leave.student.FirstName} {(string.IsNullOrEmpty(leave.student.MiddelName) ? "" : leave.student.MiddelName + " ")}{leave.student.LastName}".Trim(),
                RollNo=leave.student.RollNo,
                LeaveId = leave.LeaveId,
                Leavetype = leave.Leavetype,
                LeaveCategory = leave.LeaveCategory,
                StartDate = leave.StartDate,
                EndDate = leave.EndDate,
                other=leave.other,

                leaveStatus = leave.leaveStatus,
               
            };
        }
        public static Leavestudentdto ToLeavestudentdto(List<Leave> leaves)
        {
            if (leaves == null || !leaves.Any())
                return null;
            var studentLeave = leaves.First();
            var fullName = $"{studentLeave.student.FirstName} {(string.IsNullOrEmpty(studentLeave.student.MiddelName) ? "" : studentLeave.student.MiddelName + " ")}{studentLeave.student.LastName}".Trim();
            return new Leavestudentdto
            {
                AcademicYear = $"{studentLeave.academicyear.StartDate.Year}-{studentLeave.academicyear.EndDate.Year}", // Example format
                SchoolName = studentLeave.academicyear.School.SchoolName,
                SchoolId = studentLeave.SchoolId,

                ClassId = studentLeave.student?.ClassId ?? 0,  // Check if student is null
                ClassName = studentLeave.student?.Class?.Name ?? "N/A",  // Check if Class or student is null
                DivisionId = studentLeave.student?.DivisionId ?? 0,  // Check if student is null
                DivisionName = studentLeave.student?.Division?.Name ??"N/A", 
                Leaves = leaves.Select(leave => leave.ToGetstudentleaveDTO()).ToList()
            };
        }
        public static LeaveRequestDto ToDto(LeaveRequest leave)
        {
            return new LeaveRequestDto
            {
                Id = leave.Id,
                StudentId = leave.StudentId,
                StudentName = leave.Student.FirstName + " " + (leave.Student.MiddelName ?? "") + " " + leave.Student.LastName,
                ClassName = leave.Student?.Class?.Name,          
                DivisionName = leave.Student?.Division?.Name, 
                parentId=leave.ParentId,
                CategoryLeave = leave.CategoryLeave,
                FromDate = leave.FromDate,
                ToDate = leave.ToDate,
                DaysCount = leave.DaysCount,
                Reason = leave.Reason,
                SubmittedFileName = leave.SubmittedFileName,
                Status = leave.Status
            };
        }
    }
}