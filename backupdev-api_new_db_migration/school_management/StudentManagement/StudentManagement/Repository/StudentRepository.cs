using Microsoft.EntityFrameworkCore;
using StudentManagement.DBContext;
using StudentManagement.IRepository;
using StudentManagement.Models;
using StudentManagement.ModelsDTO;

namespace StudentManagement.Repository
{
    public class StudentRepository : IStudentRepository
    {
        private readonly ApplicationDBContext _context;
        public StudentRepository(ApplicationDBContext context)
        {
            _context = context;
        }

        public async Task<Student> CreateStudentAsync(Student studentModel)
        {
            await _context.Students.AddAsync(studentModel);
            await _context.SaveChangesAsync();
            return studentModel;

        }

        public async Task<Student?> DeleteStudentAsync(int id)
        {
            var student = await _context.Students.FirstOrDefaultAsync(s => s.Id == id);
            if (student is null) return null;

            _context.Students.Remove(student);
            await _context.SaveChangesAsync();
            return student;
        }

        public async Task<List<Student>> GetAllStudentAsync()
        {
            return await _context.Students.ToListAsync();
        }

        public async Task<Student> GetStudentByIdAsync(int id)
        {
            return await _context.Students.FindAsync(id);
        }

        public async Task<Student> UpdateStudentAsync(int id, UpdateStudentDTO studentModel)
        {
            var student = await _context.Students.FirstOrDefaultAsync(s => s.Id == id);
            if (student is null) return null;

            student.AdmissionNumber = studentModel.AdmissionNumber;
            student.AdminssionDate = studentModel.AdminssionDate;
            student.RollNumber = studentModel.RollNumber;
            student.FirstName = studentModel.FirstName;
            student.MiddelName = studentModel.MiddelName;
            student.LastName = studentModel.LastName;
            student.DateOfBirth = studentModel.DateOfBirth;
            student.Gender = studentModel.Gender;
            student.Address = studentModel.Address;
            student.City = studentModel.City;
            student.State = studentModel.State;
            student.ZipCode = studentModel.ZipCode;
            student.MobileNumber = studentModel.MobileNumber;
            student.AlternativeMobileNumber = studentModel.AlternativeMobileNumber;
            student.PreviousSchool = studentModel.PreviousSchool;

            await _context.SaveChangesAsync();
            return student;
        }


    }
}
