using Microsoft.AspNetCore.Http;
using SMSystem.Entity.ModelDTO.ClassDTO;
using SMSystem.Entity.ModelDTO.SubjectDTO;
using SMSystem.Entity.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Services.Interfaces
{
    public interface SubjectInterface
    {

        Task<List<Subject>> GetAllAsync(int schoolId);
        Task<Subject?> GetSubjectByIdAsync(int id);

        Task<Subject> CreateSubjectAsync(Subject _subject, List<Createstream> streamList);

        Task<Subject?> UpdateSubjectAsync(int id, UpdateSubjectDTO dto);

        Task<Subject?> DeleteSubjectAsync(int id);

        Task<object?> AssignSubjectToTeacherAsync(int subjectId, string teacherId);
        Task<List<SubjectDTO>> GetSubjectsByAcademicStageIdAsync(int academicStageId);
        //Task<string> UpdatePracticalNameAsync(int subjectId, int schoolId, string practicalName);
        Task<byte[]> GeneratesubjectExcelAsync(int schoolId);

        Task<ExcelImportResultDto> UploadSubjectTemplateAsync(IFormFile file, int schoolId);
    }
}
