using StudentManagement.Models;
using StudentManagement.ModelsDTO;


namespace StudentManagement.IRepository
{
    public interface IStudentRepository
    {
        Task<List<Student>> GetAllStudentAsync();
        Task<Student> GetStudentByIdAsync(int id);
        Task<Student> CreateStudentAsync(Student studentModel);
        Task<Student> UpdateStudentAsync(int id,UpdateStudentDTO studentModel);
        Task<Student?> DeleteStudentAsync(int id);
    }
}
