using DocumentFormat.OpenXml.Bibliography;
using DocumentFormat.OpenXml.Office2010.Excel;
using DocumentFormat.OpenXml.VariantTypes;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SMSystem.Entity.DatabaseContext;
using SMSystem.Entity.ModelDTO.caretakerdto;
using SMSystem.Entity.ModelDTO.NoticeDTO;
using SMSystem.Entity.Models;
using SMSystem.Entity.Security;
using SMSystem.Services.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace SMSystem.Services.Repository
{
    public class Caretakerrepository : CaretakerInterface
    {
        private readonly ApplicationDbContext _context;

        // Constructor
        public Caretakerrepository(ApplicationDbContext context)
        {
            _context = context;
        }

        // Fix: Use Applicationuser properties for uniqueness checks and add to Users DbSet
        public async Task<Applicationuser> Createcaretakerforvehicles(Applicationuser _care)
        {
            School? school = await _context.Schools.FindAsync(_care.SchoolId);
            if (school == null) throw new KeyNotFoundException("School Not found");

            var phoneExists = await _context.Users
                .AnyAsync(c => c.PhoneNumber == _care.PhoneNumber && c.SchoolId == _care.SchoolId);

            if (phoneExists)
            {
                throw new KeyNotFoundException($"Mobile number already exists.");
            }

            // VoterId uniqueness check (if property exists)
            //if (!string.IsNullOrWhiteSpace(_care.VoterIdNumber))
            //{
            //    var voteridExists = await _context.Users
            //        .AnyAsync(c => c.VoterIdNumber == _care.VoterIdNumber && c.SchoolId == _care.SchoolId);

            //    if (voteridExists)
            //    {
            //        throw new KeyNotFoundException($"Voter ID already exists.");
            //    }
            //}

            await _context.Users.AddAsync(_care);
            await _context.SaveChangesAsync();

            return _care;
        }

        // Fix: Query Users DbSet for caretakers by SchoolId
        public async Task<List<Applicationuser>?> GetCaretakersBySchoolIdAsync(int schoolId)
        {
            var care = await _context.Users
                .Include(c => c.School)
                .Include(c => c.DriverAssignFleets)
                .Include(c => c.CaretakerAssignFleets)
                    .ThenInclude(af => af.Bus)
                .Include(c => c.BusRoutes)
                .Where(c => c.SchoolId == schoolId )
                .ToListAsync();
            if (care == null) return null;
            return care;
        }

        // Fix: Query Users DbSet for caretakers by SchoolId and Status
        public async Task<List<Applicationuser>?> GetCaretakersbyStatusSchoolId(int schoolId)
        {
            var care = await _context.Users
                .Where(c => c.SchoolId == schoolId && c.Status == SMSystem.Entity.Models.Shared.UserStatus.Active )
                .ToListAsync();
            if (care == null) return null;
            return care;
        }

        //public async Task<Applicationuser?> GetcaretakerbyId(string Id)
        //{
        //    var careid = await _context.Users
        //        .Include(c => c.CaretakerAssignFleets)
        //        .Include(c => c.DriverAssignFleets)
        //            .ThenInclude(af => af.Bus)
        //        .Include(af => af.BusRoutes)
        //        .Where(c => c.Id == Id)
        //        .FirstOrDefaultAsync();
        //    if (careid == null) return null;
        //    return careid;
        //}

        public async Task<Applicationuser?> GetcaretakerbyId(string Id)
        {
            var caretaker = await _context.Users
                .Include(c => c.CaretakerAssignFleets)
                    .ThenInclude(af => af.Bus)
                        .ThenInclude(b => b.BusRoutes)
                .Include(c => c.DriverAssignFleets)
                .FirstOrDefaultAsync(c => c.Id == Id);

            return caretaker;
        }


        // Remove this duplicate method to resolve CS0111 and CS0121 errors
        //        public async Task<Applicationuser?> GetcaretakerbyId(string id)
        //        {
        //            var careid = await _context.Users
        //                .Include(c => c.AssignBuses)
        //                    .ThenInclude(af => af.Bus)
        //                .Include(af => af.BusRoutes)
        //                .Where(c => c.Id == id )
        //                .FirstOrDefaultAsync();
        //            if (careid == null) return null;
        //            return careid;
        //        }

        public async Task<Applicationuser?> UpdatecaretakerbyIdAsync(string Id, Applicationuser _care)
        {
            var phoneExists = await _context.Users
                .AnyAsync(c => c.PhoneNumber == _care.PhoneNumber && c.SchoolId == _care.SchoolId && c.Id != Id);

            if (phoneExists)
                throw new KeyNotFoundException($"Mobile number already exists.");

            var existingCaretaker = await _context.Users
                .Include(c => c.School)
                .FirstOrDefaultAsync(c => c.Id == Id );

            if (existingCaretaker == null) throw new Exception("CaretakerId not found.");

            // VoterId uniqueness check (if property exists and changed)
            //if (!string.IsNullOrWhiteSpace(_care.VoterIdNumber) && _care.VoterIdNumber != existingCaretaker.VoterIdNumber)
            //{
            //    var votenumberExists = await _context.Users
            //        .AnyAsync(c => c.VoterIdNumber == _care.VoterIdNumber && c.SchoolId == _care.SchoolId && c.Id != Id);

            //    if (votenumberExists)
            //        throw new KeyNotFoundException($"VoterId number already exists.");
            //}

            if (_care.Id != existingCaretaker.Id)
            {
                var careIdExists = await _context.Users
                    .AnyAsync(c => c.Id == _care.Id && c.SchoolId == _care.SchoolId && c.Id != Id);

                if (careIdExists)
                    throw new KeyNotFoundException($"CaretakerId already exists.");
            }
                
            existingCaretaker.Id = _care.Id ?? existingCaretaker.Id;
            existingCaretaker.FirstName = _care.FirstName ?? existingCaretaker.FirstName;
            existingCaretaker.MiddleName = _care.MiddleName ?? existingCaretaker.MiddleName;
            existingCaretaker.LastName = _care.LastName ?? existingCaretaker.LastName;
            existingCaretaker.DOB = _care.DOB ?? existingCaretaker.DOB;
            existingCaretaker.Address = _care.Address ?? existingCaretaker.Address;
            existingCaretaker.Gender = _care.Gender != default ? _care.Gender : existingCaretaker.Gender;
            existingCaretaker.Status = _care.Status != default ? _care.Status : existingCaretaker.Status;

            //if (!string.IsNullOrWhiteSpace(_care.ProfileImageName))
            //{
            //    existingCaretaker.ProfileImageName = _care.ProfileImageName;
            //}

            //if (!string.IsNullOrWhiteSpace(_care.VoterIdNumber))
            //{
            //    existingCaretaker.VoterIdNumber = _care.VoterIdNumber;
            //}

            await _context.SaveChangesAsync();
            return existingCaretaker;
        }

        // Implement interface method: UpdatecaretakerbyIdAsync(int, Applicationuser)
        //public async Task<Applicationuser?> UpdatecaretakerbyIdAsync(string id, Applicationuser _care)
        //{
        //    var caretaker = await _context.Users
        //        .FirstOrDefaultAsync(c => c.Id == id);
        //    if (caretaker == null) return null;
        //    return await UpdatecaretakerbyIdAsync(caretaker.Id, _care);
        //}

        public async Task<Applicationuser?> DeleteCaretakerAsync(string id)
        {
            var care = await _context.Users.FirstOrDefaultAsync(c => c.Id == id);
            if (care is null) return null;

            var assignedBus = await _context.AssignFleet
                .AnyAsync(af => af.CaretakerId == id);

            if (assignedBus)
            {
                throw new KeyNotFoundException("Caretaker cannot be deleted because they are assigned to a bus.");
            }

            _context.Users.Remove(care);
            await _context.SaveChangesAsync();

            return care;
        }

        // Remove this duplicate method to resolve CS0111 and CS0121 errors
        //        public async Task<Applicationuser?> DeleteCaretakerAsync(string id)
        //        {
        //            var caretaker = await _context.Users.FirstOrDefaultAsync(c => c.Id == id);
        //            if (caretaker == null) return null;
        //            return await DeleteCaretakerAsync(caretaker.Id);
        //        }
    }
}
