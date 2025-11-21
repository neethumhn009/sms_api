using StudentManagement.Models;

namespace StudentManagement.IRepository
{
    public interface IDivisionRepository
    {
        Task<List<Division>> GetAllDivisionAsync();
    }
}
