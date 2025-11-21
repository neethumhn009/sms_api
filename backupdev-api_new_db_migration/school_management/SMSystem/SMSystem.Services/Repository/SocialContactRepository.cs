using SMSystem.Entity.DatabaseContext;
using SMSystem.Entity.Models;
using SMSystem.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace SMSystem.Services.Repository
{
    public class SocialContactRepository : SocialContactInterface
    {
        private readonly ApplicationDbContext _context;

        // Constructor
        public SocialContactRepository(ApplicationDbContext context)
        {
            _context = context;
        }



        public async Task<SocialContact> CreateSocialContactAsync(SocialContact _SocialContact)
        {
            School? school = await _context.Schools.FindAsync(_SocialContact.SchoolId);
            if (school == null) throw new KeyNotFoundException("School Not found");
            // Check if the SocialContact with the same name already exists for the same school
            var SocialContactExists = await _context.SocialContact
                .AnyAsync(c => c.MobileNumber == _SocialContact.MobileNumber && c.StudentId == _SocialContact.StudentId && c.SchoolId == _SocialContact.SchoolId);


            if (SocialContactExists)
            {
                // Throw a KeyNotFoundException with a custom message
                throw new KeyNotFoundException($"SocialContact '{_SocialContact.MobileNumber}' already exists for this Student.");
            }

            await _context.SocialContact.AddAsync(_SocialContact);
            await _context.SaveChangesAsync();
            return _SocialContact;
        }

        public async Task<string?> DeleteSocialContactAsync(int id)
        {
            var cls = await _context.SocialContact
                .Include(c => c.Student)
                .Include(c => c.School)
                .FirstOrDefaultAsync(c => c.Id == id);

            if (cls is null)
            {
                return "SocialContact not found.";
            }

            // Safe to delete the SocialContact
            _context.SocialContact.Remove(cls);
            await _context.SaveChangesAsync();

            return "Secondary Contact deleted successfully.";
        }


        public async Task<List<SocialContact>> GetAllAsync(int schoolId)
        {

            return await _context.SocialContact

                                .Include(c => c.Student!)
                                .Include(c => c.School!)
                                .Where(c => c.SchoolId == schoolId)
                                .ToListAsync();

        }
        public async Task<List<SocialContact>> GetByStudentid(int studentId, int schoolId)
        {

            return await _context.SocialContact

                                .Include(c => c.Student!)
                                .Include(c => c.School!)
                                .Where(c => c.StudentId == studentId && c.SchoolId == schoolId)
                                .ToListAsync();

        }

        public async Task<SocialContact?> GetSocialContactByIdAsync(int id)
        {
            var cls = await _context.SocialContact.FirstOrDefaultAsync(c => c.Id == id);

            if (cls == null) return null;

            return cls;

        }

        public async Task<SocialContact?> UpdateSocialContactAsync(int id, SocialContact _SocialContact)
        {
            School? school = await _context.Schools.FindAsync(_SocialContact.SchoolId);
            if (school == null) throw new KeyNotFoundException("School Not found");
            var cls = await _context.SocialContact.FirstOrDefaultAsync(c => c.Id == id);
            if (cls is null) return null;
            // Check if a SocialContact with the new name already exists and is not the current SocialContact
            var existingSocialContact = await _context.SocialContact
                .AnyAsync(c => c.MobileNumber == _SocialContact.MobileNumber && c.Id != id);

            // If such a SocialContact exists, throw an exception
            if (existingSocialContact)
            {
                throw new KeyNotFoundException("A Mobile Number with this Id already exists.");
            }
            cls.MobileNumber = _SocialContact.MobileNumber;
            cls.ContactName = _SocialContact.ContactName;
            cls.Description = _SocialContact.Description;
            cls.StudentId = _SocialContact.StudentId;
            cls.SchoolId = _SocialContact.SchoolId;




            await _context.SaveChangesAsync();

            return cls;

        }
    }
}
