using SMSystem.Entity.ModelDTO.GradebookDTO;
using SMSystem.Entity.ModelDTO.promotiondto;
using SMSystem.Entity.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Services.Interfaces
{
    public interface promoteinterface
    {
        Task<List<Student>> GetStudentsByAcademicYearClassDivisionAsync(int academicYearId, int classId, int divisionId);
        Task<List<Student>> GetStudentsByIdsAsync(List<int> studentIds);
        Task<List<Promotion>> PromoteStudentsAsync(Addpromotiondto dto);
        Task<List<Student>> GetStudentsBySchoolAndAcademicYearWithPromotionAsync(int schoolId, int academicYearId);
    }

}