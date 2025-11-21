using SMSystem.Entity.ModelDTO.LeaveTeacherDTO;
using SMSystem.Entity.ModelDTO.TeacherDTO;
using SMSystem.Entity.Models;

namespace SMSystem.Services.Mappers
{
    public static class LeaveTeachersMapper
    {
        public static GetLeaveTeacherDTO ToGetLeaveTeacherDTO(this LeaveTeacher leaveTeacherDTO)
        {
            var TeacherData = leaveTeacherDTO.Teacher != null ? new GetTeacherDTO
            {
                TeacherCodePrefix = leaveTeacherDTO.Teacher.TeacherCodePrefix,
                TeacherCodeNumber = leaveTeacherDTO.Teacher.TeacherCodeNumber,
                FirstName = leaveTeacherDTO.Teacher.FirstName,
                LastName = leaveTeacherDTO.Teacher.LastName
            } : new GetTeacherDTO { TeacherCodePrefix = "", TeacherCodeNumber = "0", FirstName = "no", LastName = "Teacher assigned" };
            return new GetLeaveTeacherDTO
            {
                LeaveTeacherId = leaveTeacherDTO.LeaveTeacherId,
                SchoolId = leaveTeacherDTO.SchoolId,
                Leavetype = leaveTeacherDTO.Leavetype,
                LeaveCategory = leaveTeacherDTO.LeaveCategory,
                StartDate = leaveTeacherDTO.StartDate,
                EndDate = leaveTeacherDTO.EndDate,
                TeacherId = leaveTeacherDTO.TeacherId,
                TeacherName = leaveTeacherDTO.Teacher != null ? leaveTeacherDTO.Teacher.FirstName + " " + leaveTeacherDTO.Teacher.LastName : "No Teacher assigned",


                Documents = leaveTeacherDTO.Documents,
                leaveStatus = leaveTeacherDTO.leaveStatus
            };
        }
        public static LeaveTeacher ToCreateLeaveTeacherDTO(this CreateLeaveTeacherDTO LeaveTeacherDTO)
        {

            return new LeaveTeacher
            {
                LeaveCategory = LeaveTeacherDTO.LeaveCategory,
                StartDate = LeaveTeacherDTO.StartDate,
                EndDate = LeaveTeacherDTO.EndDate,
                TeacherId = LeaveTeacherDTO.TeacherId,
                Leavetype = LeaveTeacherDTO.Leavetype,
                leaveStatus = LeaveTeacherDTO.leaveStatus,
                SchoolId = LeaveTeacherDTO.schoolId


            };
        }
        public static LeaveTeacher TocreateleaveTeacherstatusDTO(this CreateLeaveTeacherstatus ledto)
        {
            return new LeaveTeacher
            {
                leaveStatus = ledto.leaveStatus
            };
        }

    }
}
