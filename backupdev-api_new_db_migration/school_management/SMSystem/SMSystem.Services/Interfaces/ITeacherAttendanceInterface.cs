using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SMSystem.Entity.Models;

namespace SMSystem.Services.Interfaces
{
    public interface ITeacherAttendanceInterface
    {
        Task<bool> MarkAttendance( TeacherAttendance attendance);
        Task<IEnumerable<TeacherAttendance>> GetAttendanceByClassDivisionAndDate(int classId, int divisionId, DateTime date);

        Task<IEnumerable<TeacherAttendance>> GetAttendanceByClassDivision(int classId, int divisionId);

    }
}
