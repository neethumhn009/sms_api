using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SMSystem.Entity.Models;

namespace SMSystem.Services.Interfaces
{
    public interface ITeacherMarkInterface
    {
        Task<IEnumerable<TeacherMarks>> GetMarksByFilters(int classId, int divisionId, int examId, int subjectId);
        Task<IEnumerable<TeacherMarks>> GetMarksByTeacherId(string teacherId);
        Task<string> UpdateMarks(TeacherMarks studentMark);
    }
}
