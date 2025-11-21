using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DocumentFormat.OpenXml.Office2010.Excel;
using SMSystem.Entity.ModelDTO.AssignTeacherDTO;
using SMSystem.Entity.Models;
using SMSystem.Entity.Security;

namespace SMSystem.Services.Interfaces
{
    public interface AssignteacherInterface
    {
        Task<List<GetAssignedTeachersDTO>> GetAssignedClassTeachersBySchoolAsync(int schoolId);
        Task<GetAssignTeacherDTO?> GetAssignTeacherByAssignTeacherIdAsync(int assignTeacherId);
        Task<List<AssignTeacher>> CreateAssignTeacherAsync(CreateAssignDTO assignDTO);
        Task<List<AssignTeacher>> UpdateAssignTeacherAsync(UpdateAssignDTO assignDTO);
        Task<AssignTeacher> DeleteAssignteacherAsync(int id);
        Task<Applicationuser> GetClassTeacher(int? classId, int? divisionId);
        Task<List<Class>> GetClassesWithDivisionsBySchoolIdAsync(int schoolId);
        Task<List<AssignedClassDivisionDTO>> GetAssignedClassesByTeacherAsync(string teacherId,int academicyearId);


    }
}
