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
    public class OtherReferenceRepository:OtherReferenceInterface
    {
        private readonly ApplicationDbContext _context;
        private readonly ClassInterface _cls;
        private readonly SubjectInterface _sub;
        private readonly DivisionInterface _division;

        // Constructor
        public OtherReferenceRepository(ApplicationDbContext context, ClassInterface cls, DivisionInterface division, SubjectInterface sub)
        {
            _context = context;
            _cls = cls;
            _division = division;
            _sub = sub;
        }



        public async Task<OtherReference> CreateOtherReferenceAsync(OtherReference reference)
        {
            var division = await _division.GetDivisionByIdAsync(reference.DivisionId);
            var clss = await _cls.GetClassByIdAsync(reference.ClassId);





            var lastStudent = await _context.OtherReference.OrderByDescending(s => s.ReferenceId).FirstOrDefaultAsync();
            await _context.OtherReference.AddAsync(reference);
            await _context.SaveChangesAsync();
            return reference;
        }

        public async Task<List<OtherReference>> GetAllAsync(int schoolId)
        {

            return await _context.OtherReference.Where(c => c.SchoolId == schoolId)
                .Include(c => c.Class)
                .ThenInclude(d => d.Divisions)
                .Include(d => d.Subject)
                .ToListAsync();

        }

        public async Task<OtherReference?> GetOtherReferenceByIdAsync(int id)
        {
            var txtb = await _context.OtherReference
                .Include(c => c.Class)
                .ThenInclude(d => d.Divisions)
                .Include(e => e.Subject)
                .FirstOrDefaultAsync(c => c.ReferenceId == id);

            if (txtb == null) return null;

            return txtb;

        }

        public async Task<OtherReference?> UpdateOtherReferenceAsync(int Id, OtherReference textbook)
        {
            var txtk = await _context.OtherReference.FirstOrDefaultAsync(s => s.ReferenceId == Id);

            if (txtk is null) return null;
            txtk.ReferenceTitle = textbook.ReferenceTitle;
            txtk.Author = textbook.Author;
            txtk.DivisionId = textbook.DivisionId;
            txtk.ClassId = textbook.ClassId;
            txtk.SubjectId = textbook.SubjectId;
            txtk.SchoolId = textbook.SchoolId;
            txtk.FileType = textbook.FileType;
            txtk.Thumbnail = textbook.Thumbnail != null && textbook.Thumbnail != "" ? textbook.Thumbnail: txtk.Thumbnail;
            txtk.File = textbook.File != null && textbook.File != "" ? textbook.File : txtk.File;
            txtk.Link = textbook.Link;
            //_context.Update(student);
            await _context.SaveChangesAsync();
            return txtk;

        }
        public async Task<OtherReference?> DeleteOtherReferenceAsync(int id)
        {
            var cls = await _context.OtherReference.FirstOrDefaultAsync(c => c.ReferenceId == id);
            if (cls is null) return null;

            _context.OtherReference.Remove(cls);
            await _context.SaveChangesAsync();
            return cls;

        }

        public async Task<List<OtherReference>> GetByClassAndDivisionAsync(int classId, int divisionId, int schoolId)
        {
            return await _context.OtherReference
                .Where(r => r.ClassId == classId && r.DivisionId == divisionId && r.SchoolId == schoolId)
                .Include(r => r.Class)
                .Include(r => r.Division)
                .Include(r => r.Subject)
                .ToListAsync();
        }
    }
}
