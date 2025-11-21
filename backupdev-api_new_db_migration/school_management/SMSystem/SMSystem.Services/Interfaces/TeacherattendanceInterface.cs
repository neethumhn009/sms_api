using SMSystem.Entity.ModelDTO.AttendanceteacherDTO;
using SMSystem.Entity.ModelDTO.StaffattendanceDTO;
using SMSystem.Entity.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Services.Interfaces
{
   public interface TeacherattendanceInterface
    {
        Task<logattendanceteacher> GetAttendanceteacherlogAsync(teacherattendancedto log);
    }
}
