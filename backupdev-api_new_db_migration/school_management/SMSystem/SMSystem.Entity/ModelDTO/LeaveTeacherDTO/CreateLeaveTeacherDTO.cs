using Microsoft.AspNetCore.Http;
using SMSystem.Entity.Models.Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Entity.ModelDTO.LeaveTeacherDTO
{
    public class CreateLeaveTeacherDTO
    {
        public string? LeaveCategory { get; set; }
       
        public DateOnly StartDate { get; set; }
       
        public DateOnly EndDate { get; set; }

        public IFormFile? Documents { get; set; }
        public string TeacherId { get; set; }
        public Leavetype Leavetype { get; set; }
        public LeaveStatus leaveStatus { get; set; }
        public int schoolId { get; set; }

    }
}
