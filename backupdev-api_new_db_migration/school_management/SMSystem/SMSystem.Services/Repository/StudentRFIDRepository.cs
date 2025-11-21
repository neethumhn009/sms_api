using SMSystem.Entity.DatabaseContext;
using SMSystem.Entity.Models.TransportationModels;
using SMSystem.Services.Interfaces;
using SMSystem.Entity.Models;
using Microsoft.EntityFrameworkCore;

namespace SMSystem.Services.Repository
{
    public class StudentRFIDRepository: StudentRFIDInterface
    {
       

        private readonly ApplicationDbContext _context;

        // Constructor
        public StudentRFIDRepository(ApplicationDbContext context)
        {
            _context = context;
        }



        public async Task<StudentRFID> CreateStudentRFIDAsync(StudentRFID _StudentRFID)
        {
            School? school = await _context.Schools.FindAsync(_StudentRFID.SchoolId);
            if (school == null) throw new KeyNotFoundException("School Not found");
            // Check if the StudentRFID with the same name already exists for the same school
            var StudentRFIDExists = await _context.StudentRFIDs
                .AnyAsync(c => c.StudentRFIDNumber == _StudentRFID.StudentRFIDNumber && c.SchoolId == _StudentRFID.SchoolId);


            if (StudentRFIDExists)
            {
                // Throw a KeyNotFoundException with a custom message
                throw new KeyNotFoundException($"StudentRFID '{_StudentRFID.StudentRFIDNumber}' already exists for this school.");
            }

            await _context.StudentRFIDs.AddAsync(_StudentRFID);
            await _context.SaveChangesAsync();
            return _StudentRFID;
        }

        public async Task<string?> DeleteStudentRFIDAsync(int id)
        {
            var cls = await _context.StudentRFIDs
                .Include(c => c.Student)
                .Include(c => c.School)
                .FirstOrDefaultAsync(c => c.Id == id);

            if (cls is null)
            {
                return "StudentRFID not found.";
            }

            // Safe to delete the StudentRFID
            _context.StudentRFIDs.Remove(cls);
            await _context.SaveChangesAsync();

            return "StudentRFID deleted successfully.";
        }


        public async Task<List<StudentRFID>> GetAllAsync(int schoolId)
        {

            return await _context.StudentRFIDs

                                .Include(c => c.Student!)
                                .Include(c => c.School!)
                                .Where(c => c.SchoolId == schoolId)
                                .ToListAsync();

        }

        public async Task<StudentRFID?> GetStudentRFIDByIdAsync(int id)
        {
            var cls = await _context.StudentRFIDs.FirstOrDefaultAsync(c => c.Id == id);

            if (cls == null) return null;

            return cls;

        }

        public async Task<StudentRFID?> UpdateStudentRFIDAsync(int id, StudentRFID _StudentRFID)
        {
            School? school = await _context.Schools.FindAsync(_StudentRFID.SchoolId);
            if (school == null) throw new KeyNotFoundException("School Not found");
            var cls = await _context.StudentRFIDs.FirstOrDefaultAsync(c => c.Id == id);
            if (cls is null) return null;
            // Check if a StudentRFID with the new name already exists and is not the current StudentRFID
            var existingStudentRFID = await _context.StudentRFIDs
                .AnyAsync(c => c.StudentRFIDNumber == _StudentRFID.StudentRFIDNumber && c.Id != id);

            // If such a StudentRFID exists, throw an exception
            if (existingStudentRFID)
            {
                throw new KeyNotFoundException("A StudentRFID with this Id already exists.");
            }
            cls.StudentRFIDNumber = _StudentRFID.StudentRFIDNumber;

            await _context.SaveChangesAsync();

            return cls;

        }

        public async Task<StudentRFID?> GetByStudentIdAsync(int studentId)
        {
            return await _context.StudentRFIDs
                                .Include(rfid => rfid.Student)
                                    .ThenInclude(s => s.Class)
                                .Include(rfid => rfid.Student)
                                    .ThenInclude(s => s.Division)
                                .Include(rfid => rfid.Student)
                                    .ThenInclude(s => s.ParentStudents!)
                                        .ThenInclude(ps => ps.Parent)
                                 .Include(rfid => rfid.Student)
                                     .ThenInclude(s => s.School)
                                .FirstOrDefaultAsync(rfid => rfid.StudentId == studentId);
        }


    }
}
