using StudentManagement.Models;
using StudentManagement.ModelsDTO.Class;

namespace StudentManagement.IRepository
{
    public interface IClassRepositroy
    {
        Task<List<Class>> GetAllClassAync();
        Task<Class?> GetClassById(int id);
        Task<Class> CreateClassAsync(Class classModel);

        Task<Class?> UpdateClassAsync(int id , Class classModel);
        Task<Class?> DeleteClassAsync(int id);
    }
}
