using Microsoft.EntityFrameworkCore;
using SMSystem.Entity.DatabaseContext;
using SMSystem.Entity.Models;
using SMSystem.Services.Interfaces;

namespace SMSystem.Services.Repository
{
    public class TextbookRepository : TextbookInterface
    {
        private readonly ApplicationDbContext _context;
        private readonly ClassInterface _cls;
        private readonly DivisionInterface _division;

        // Constructor
        public TextbookRepository(ApplicationDbContext context, ClassInterface cls, DivisionInterface division)
        {
            _context = context;
            _cls = cls;
            _division = division;
        }



        public async Task<Textbook> CreateTextbookAsync(Textbook textbook)
        {
            var division = await _division.GetDivisionByIdAsync(textbook.DivisionId);
            var clss = await _cls.GetClassByIdAsync(textbook.ClassId);





            var lastStudent = await _context.Textbook.OrderByDescending(s => s.TextbookId).FirstOrDefaultAsync();
            await _context.Textbook.AddAsync(textbook);
            await _context.SaveChangesAsync();
            return textbook;
        }

        public async Task<List<Textbook>> GetAllAsync(int schoolId)
        {

            return await _context.Textbook.Where(c => c.SchoolId == schoolId)
                .Include(c => c.Class)
                .ThenInclude(d => d.Divisions)
                .ToListAsync();

        }

        public async Task<Textbook?> GetTextbookByIdAsync(int id)
        {
            var txtb = await _context.Textbook
                .Include(c => c.Class)
                .ThenInclude(d => d.Divisions)
                .FirstOrDefaultAsync(c => c.TextbookId == id);

            if (txtb == null) return null;

            return txtb;

        }

        public async Task<Textbook?> UpdateTextbookAsync(int Id, Textbook textbook)
        {
            var duplicate = await _context.Textbook
        .FirstOrDefaultAsync(t =>
            t.TextbookName == textbook.TextbookName &&
            t.Author == textbook.Author &&
            t.ClassId == textbook.ClassId &&
            t.DivisionId == textbook.DivisionId &&
            t.TextbookId != Id
        );

            if (duplicate != null)
            {
                // Found another record with same details → block update
                return null;
            }
            var txtk = await _context.Textbook.FirstOrDefaultAsync(s => s.TextbookId == Id);

            if (txtk is null) return null;
            txtk.TextbookName = textbook.TextbookName;
            txtk.Author = textbook.Author;
            txtk.DivisionId = textbook.DivisionId;
            txtk.ClassId = textbook.ClassId;
            txtk.SchoolId = textbook.SchoolId;
            txtk.Thumbnail = !string.IsNullOrEmpty(textbook.Thumbnail) ? textbook.Thumbnail : txtk.Thumbnail;
            txtk.File = textbook.File != null && textbook.File != "" ? textbook.File : txtk.File;
            //_context.Update(student);
            await _context.SaveChangesAsync();
            return txtk;

        }
        public async Task<Textbook?> DeleteTextbookAsync(int id)
        {
            var cls = await _context.Textbook.FirstOrDefaultAsync(c => c.TextbookId == id);
            if (cls is null) return null;

            _context.Textbook.Remove(cls);
            await _context.SaveChangesAsync();
            return cls;

        }
        public async Task<List<Textbook>> GetAllByClassAndDivisionAsync(int classId, int divisionId, int schoolId)
        {
            return await _context.Textbook
                .Where(r => r.ClassId == classId && r.DivisionId == divisionId && r.SchoolId == schoolId)
                .Include(r => r.Class)
                .Include(r => r.Division)
                .ToListAsync();
        }

        public async Task<Textbook?> FindByNameAndAuthorAsync(string textbookName, string author,int classId,int DivisionId)
        {
            return await _context.Textbook
                .FirstOrDefaultAsync(t => t.TextbookName == textbookName && t.Author == author&&t.ClassId==classId&&t.DivisionId==DivisionId);
        }
    }
}
