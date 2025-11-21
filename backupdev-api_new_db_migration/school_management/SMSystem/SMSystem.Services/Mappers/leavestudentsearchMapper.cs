using SMSystem.Entity.ModelDTO.LeaveDTO;
using SMSystem.Entity.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Services.Mappers
{
    public static class leavestudentsearchMapper
    {
        public static GetstudentsearchleaveDTO ToGetstudentsearchleaveDTO(this Leave leave)
        {
            var fullName = $"{leave.student.FirstName} {(string.IsNullOrEmpty(leave.student.MiddelName) ? "" : leave.student.MiddelName + " ")}{leave.student.LastName}".Trim();
            return new GetstudentsearchleaveDTO
            {
                StudentId = leave.student.StudentId,
                StudentName = fullName,
                RollNo = leave.student.RollNo,
                LeaveId = leave.LeaveId,
                Leavetype = leave.Leavetype,
                LeaveCategory = leave.LeaveCategory,
                StartDate = leave.StartDate,
                EndDate = leave.EndDate,
                other = leave.other,

                leaveStatus = leave.leaveStatus,

            };
        }
        public static leavesearchdto ToLeavestudentsearchdto(List<Leave> leaves)
        {
            if (leaves == null || !leaves.Any())
                return null;
            var studentLeave = leaves.First();
            var fullName = $"{studentLeave.student.FirstName} {(string.IsNullOrEmpty(studentLeave.student.MiddelName) ? "" : studentLeave.student.MiddelName + " ")}{studentLeave.student.LastName}".Trim();
            return new leavesearchdto
            {
                
                ClassId = studentLeave.student?.ClassId ?? 0,  // Check if student is null
                ClassName = studentLeave.student?.Class?.Name ?? "N/A",  // Check if Class or student is null
                DivisionId = studentLeave.student?.DivisionId ?? 0,  // Check if student is null
                DivisionName = studentLeave.student?.Division?.Name ?? "N/A",
                Leaves = leaves.Select(leave => leave.ToGetstudentsearchleaveDTO()).ToList()
            };
        }
    }
}
