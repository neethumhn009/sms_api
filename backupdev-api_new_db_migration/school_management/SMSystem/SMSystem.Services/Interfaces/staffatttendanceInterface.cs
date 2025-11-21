using SMSystem.Entity.ModelDTO.AttendanceDTO;
using SMSystem.Entity.ModelDTO.StaffattendanceDTO;
using SMSystem.Entity.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Services.Interfaces
{
  public  interface staffatttendanceInterface
    {
        Task<attendancestafflog> GetAttendancestafflogAsync(attendancestaffdto log);
    }
}
