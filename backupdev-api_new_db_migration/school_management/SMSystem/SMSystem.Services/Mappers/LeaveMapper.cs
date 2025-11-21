using SMSystem.Entity.ModelDTO.LeaveDTO;
using SMSystem.Entity.ModelDTO.vehicleDTO;
using SMSystem.Entity.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Permissions;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Services.Mappers
{
    public static class LeaveMapper
    {
        public static GetleaveDTO ToGetleaveDTO(this Leave leavedto)
        {
            return new GetleaveDTO
            {   schoolId=leavedto.SchoolId,
            academicyearId=leavedto.academicyearId,
                Leavetype = leavedto.Leavetype,
                LeaveCategory=leavedto.LeaveCategory,
                StartDate = leavedto.StartDate,
                EndDate = leavedto.EndDate,
                studentId=leavedto.studentId,
                LeaveId=leavedto.LeaveId,
                
                Other=leavedto.other,
                Documents=leavedto.Documents

                

            };
        }
        public static Leave ToCreateleaveDTO(this CreateleaveDTO leavesdto)
        {
            return new Leave
            {   SchoolId=leavesdto.schoolId,
            academicyearId=leavesdto.academicyearId,
                Leavetype = leavesdto.Leavetype,
                LeaveCategory = leavesdto.LeaveCategory,
                StartDate = leavesdto.StartDate,
                EndDate = leavesdto.EndDate,
                studentId = leavesdto.studentId,
            
                other=leavesdto.Other,
                



            };
            
        }
        public static Leave TocreateleavestatusDTO(this CreateLeavestatus ledto)
        {
            return new Leave
            {
                leaveStatus = ledto.leaveStatus
            };
        }
        public static Leave ToUpateLeaveDTO(this UpdateLeaveDTO updateleavesDTO)
        {
            return new Leave
            {
                academicyearId=updateleavesDTO.AcademicYearId,
                LeaveCategory=updateleavesDTO.LeaveCategory,
                Leavetype=updateleavesDTO.LeaveType,
                other=updateleavesDTO.Other,
                StartDate=updateleavesDTO.StartDate,
                EndDate=updateleavesDTO.EndDate,



              
            };
        }

    }
}
