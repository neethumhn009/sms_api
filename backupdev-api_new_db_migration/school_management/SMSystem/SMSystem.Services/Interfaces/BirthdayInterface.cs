using SMSystem.Entity.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Services.Interfaces
{
    public interface BirthdayInterface
    {
        Task<IEnumerable<Student>> GetStudentsBydobAsync(int schoolId, DateTime dateOfBirth);
        Task<IEnumerable<Student>> GetStudentsdobByTeacherClassIdAsync(int classId, DateTime dateOfBirth);
        Task<IEnumerable<Student>> GetStudentsdobByParentIdAsync(string parentId, DateTime dateOfBirth);
        Task<IEnumerable<Student>> GetTodaysBirthdaysAsync(int schoolId);
    }
}
