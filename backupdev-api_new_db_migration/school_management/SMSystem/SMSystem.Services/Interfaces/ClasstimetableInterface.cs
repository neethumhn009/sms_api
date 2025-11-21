using SMSystem.Entity.ModelDTO.ClasstimetableDTO;
using SMSystem.Entity.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Services.Interfaces
{
    public interface ClasstimetableInterface
    {
        Task<List<ClassTimetable>> GetAllTimetablesAsync();
        Task<IEnumerable<ClassTimetable>> GetTimetablesAsync(int classId,int divisionId, int schoolId, int academicYearId);
        Task<ClassTimetable> CreateTimetablesAsync(ClassTimetable timetable);
        Task<ClassTimetable?> UpdateTimetableAsync(int Id, ClassTimetable timetable);
        Task<IEnumerable<ClassTimetable>> GetAllTimetablesByTeacherIdAsync(string teacherId);
        Task<IEnumerable<ClassTimetable>> GetTimetablesByTeacherClassDivisionAsync(string teacherId, int classId, int divisionId);
        //Task<IEnumerable<Teacher>> GetTeachersBySubjectIdAsync(int subjectId);
        Task<List<TeacherSubject>> GetTeachersBySubjectIdAsync(int subjectId);
        Task<List<ClassTimetable>> GetTimetablesByStudentIdAsync(int studentId);

        Task<ClassTimetable?> ClasstimetabledeleteAsync(int id);
        Task<ClassTimetable?> GetTimetableByIdAsync(int id);





    }
}
