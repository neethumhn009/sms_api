using SMSystem.Entity.ModelDTO.LeaveDTO;
using SMSystem.Entity.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Services.Mappers
{
    public static class studentleaveMapper
    {
        public static GetleavestudentDTO ToGetleavestudentDTO(this Leave leave)
        {
            return new GetleavestudentDTO
            {
                LeaveId = leave.LeaveId,
                Leavetype = leave.Leavetype,
                LeaveCategory = leave.LeaveCategory,
                StartDate = leave.StartDate,
                EndDate = leave.EndDate,
               
                leaveStatus = leave.leaveStatus
            };
        }

        public static Studentleavedto ToStudentleavedto(List<Leave> leaves)
        {
            if (leaves == null || !leaves.Any())
                return null;

            var firstLeave = leaves.First();
            var fullName = $"{firstLeave.student.FirstName} {(string.IsNullOrEmpty(firstLeave.student.MiddelName) ? "" : firstLeave.student.MiddelName + " ")}{firstLeave.student.LastName}".Trim();
            return new Studentleavedto
            {
                StudentId = firstLeave.studentId,
                StudentName = fullName,
                RollNo = firstLeave.student.RollNo,
                Leaves = leaves.Select(leave => leave.ToGetleavestudentDTO()).ToList()
            };
        }
    }
}
