using SMSystem.Entity.ModelDTO.GradebookDTO;
using SMSystem.Entity.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Services.Interfaces
{
    public interface GradebookInterface
    {
        Task<List<Gradebook>> GetAllAsync(int schoolId);
        Task<Gradebook?> GetGradebookByIdAsync(int id);

        Task<Gradebook> CreateGradebookAsync(Gradebook _gradebook);

        Task<Gradebook?> UpdateGradebookAsync(int id, Gradebook _gradebook);

        Task<Gradebook?> DeleteGradebookAsync(int id);

        Task<Gradebook?> GetGradebookbyexamidAsync(int examid);

        Task<bool> UpdatePublishGradebookAsync(int gradebookId, Gradebook.PublishGradebook publishStatus);
        Task<ParentGradebookDTO?> GetParentGradebookViewAsync(int studentId);
        Task<StudentResultGradeBook?> GetStudentGradeBook(int studentId, int examId);
        Task<List<StudentDetailsDTO>> GetStudentsWithExamDetailsAsync(int gradebookId);
        Task<Gradebook?> GetGradebookByStudentIdAsync(int studentId);

    }
}
