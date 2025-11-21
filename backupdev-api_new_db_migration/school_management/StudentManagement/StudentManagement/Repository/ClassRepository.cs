using Microsoft.EntityFrameworkCore;
using StudentManagement.DBContext;
using StudentManagement.IRepository;
using StudentManagement.Models;
using StudentManagement.ModelsDTO.Class;

namespace StudentManagement.Repository
{
    public class ClassRepository : IClassRepositroy
    {
        private readonly ApplicationDBContext _context;

        public ClassRepository(ApplicationDBContext context)
        {
            _context = context;
        }

        public async Task<Class> CreateClassAsync(Class classModel)
        {
            await _context.Class.AddAsync(classModel);
            await _context.SaveChangesAsync();
            return classModel;
        }

        public async Task<Class?> DeleteClassAsync(int id)
        {
            var _class = await _context.Class.FindAsync(id);

            if (_class == null) return null;
            _context.Class.Remove(_class);
            return _class;
        }

        public  async Task<List<Class>> GetAllClassAync()
        {
            return await _context.Class.ToListAsync();
        }

        public async Task<Class?> GetClassById(int id)
        {
            return await _context.Class.FindAsync(id);
        }

        public async Task<Class> UpdateClassAsync(int id, Class classModel)
        {
            var _class = await _context.Class.FirstOrDefaultAsync(c => c.Id == id);

            if (_class == null) return null;

            _class.Title = classModel.Title;

            await _context.SaveChangesAsync();

            return _class;
        }

        
    }
}
