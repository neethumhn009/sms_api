using SMSystem.Entity.ModelDTO.LeaveDTO;
using SMSystem.Entity.Models;
using System;
using System.Collections.Generic;
using System.Drawing.Printing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Services.Mappers
{
    public static class leaveteacherMapper
    {
        public static teacherleavedto Toteacherleavedto(List<Leave> leaves, string teacherId, string teacherName )
        {
            if (leaves == null || leaves.Count == 0) return null;

            var firstLeave = leaves.First();

            return new teacherleavedto
            {
                AcademicYear = $"{firstLeave.academicyear.StartDate.Year}-{firstLeave.academicyear.EndDate.Year}", // Example format
                SchoolName = firstLeave.academicyear.School.SchoolName,
                SchoolId = firstLeave.SchoolId,

                TeacherId = teacherId,
                TeacherName = teacherName,
                ClassId = firstLeave.student.ClassId,
                ClassName = firstLeave.student.Class.Name,
                DivisionId = firstLeave.student.DivisionId,
                DivisionName = firstLeave.student.Division.Name,
                StudentLeaveDetails = leaves.Select(leave => new GetstudentleaveDTO
                {
                    StudentId = leave.student.StudentId,
                    StudentName = $"{leave.student.FirstName} {leave.student.MiddelName} {leave.student.LastName}".Trim(),

                    RollNo = leave.student.RollNo,
                    LeaveId = leave.LeaveId,
                    Leavetype = leave.Leavetype,
                    LeaveCategory = leave.LeaveCategory,
                    StartDate = leave.StartDate,
                    EndDate = leave.EndDate,
                    other = leave.other,

                    leaveStatus = leave.leaveStatus,
                }).ToList(),
                       };
            
        }
    }
}