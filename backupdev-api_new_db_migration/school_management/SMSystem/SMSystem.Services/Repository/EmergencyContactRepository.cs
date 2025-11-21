using Microsoft.EntityFrameworkCore;
using SMSystem.Entity.DatabaseContext;
using SMSystem.Entity.Models;
using SMSystem.Services.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Services.Repository
{
    public class EmergencyContactRepository : IEmergencyContact
    {
        private ApplicationDbContext _context;
        public EmergencyContactRepository(ApplicationDbContext context)
        {
            this._context = context;
        }

        public async Task<EmergencyContact?> CreateEmergencyContactAsync(EmergencyContact emergencyContact)
        {
            var stu = await _context.Students.FirstOrDefaultAsync(s => s.StudentId == emergencyContact.StudentId);
            if (stu is null) return null;
            await _context.EmergencyContacts.AddAsync(emergencyContact);
            await _context.SaveChangesAsync();
            return emergencyContact;
        }

        public async Task<EmergencyContact?> DeleteEmergencyContactAsync(int Id)
        {
            var stu = await _context.EmergencyContacts.FirstOrDefaultAsync(s => s.StudentId == Id);
            if (stu is null) return null;

            _context.EmergencyContacts.Remove(stu);
            await _context.SaveChangesAsync();
            return stu;
        }

        public async Task<EmergencyContact?> DeleteEmergencyContactByIdAsync(int Id)
        {
            var stu = await _context.EmergencyContacts.FirstOrDefaultAsync(s => s.EmergId == Id);
            if (stu is null) return null;

            _context.EmergencyContacts.Remove(stu);
            await _context.SaveChangesAsync();
            return stu;
        }

        public async Task<List<EmergencyContact>> GetAllEmergencyContactAsync()
        {
            return await _context.EmergencyContacts.ToListAsync();
        }

        public async Task <List<EmergencyContact>> GetEmergencyContactAsyncIdAsync(int studentId)
        {

            var stud = await _context.EmergencyContacts.Where(e=>e.StudentId==studentId).ToListAsync();

            if (stud == null) return null;

            return stud;

        }

        public async Task<EmergencyContact?> UpdateEmergencyContactAsync(int Id, EmergencyContact emergencyContact)
        {

            var dbEmergency = await _context.EmergencyContacts.FirstOrDefaultAsync(s => s.StudentId == emergencyContact.StudentId && s.EmergId == Id);

            if (dbEmergency is null) return null;

            dbEmergency.Name = emergencyContact.Name;
            dbEmergency.Relationship = emergencyContact.Relationship;
            dbEmergency.Address = emergencyContact.Address;
            dbEmergency.Mobile = emergencyContact.Mobile;
            dbEmergency.Email = emergencyContact.Email;

            await _context.SaveChangesAsync();
            return dbEmergency;
        }
    }
}
