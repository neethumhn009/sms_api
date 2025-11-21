using SMSystem.Entity.DatabaseContext;
using SMSystem.Entity.Models;
using SMSystem.Services.Interfaces;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Services.Repository
{
    public class LiveClassRepository: LiveClassInterface
    {
        private readonly ApplicationDbContext _context;
        private readonly ClassInterface _cls;
        private readonly DivisionInterface _division;

        // Constructor
        public LiveClassRepository(ApplicationDbContext context, ClassInterface cls, DivisionInterface division)
        {
            _context = context;
            _cls = cls;
            _division = division;
        }

        public async Task<LiveClass> CreateLiveClassAsync(LiveClass LiveClass)
        {
            var division = await _division.GetDivisionByIdAsync(LiveClass.DivisionId);
            var clss = await _cls.GetClassByIdAsync(LiveClass.ClassId);

            if (division is null)
            {
                return null;
            }
            if (clss is null) return null;


            var lastLiveClass = await _context.LiveClass.OrderByDescending(s => s.LiveClassId).FirstOrDefaultAsync();
            
            await _context.LiveClass.AddAsync(LiveClass);
            await _context.SaveChangesAsync();
            return LiveClass;
        }

        public async Task<List<LiveClass>> GetAllAsync()
        {

            return await _context.LiveClass
                .Include(c => c.Class)
                .ThenInclude(d => d.Divisions)
                .ToListAsync();

        }

        public async Task<LiveClass?> GetLiveClassByIdAsync(int id)
        {
            var stud = await _context.LiveClass
                .Include(c => c.Class)
                .ThenInclude(d => d.Divisions)
                .FirstOrDefaultAsync(c => c.LiveClassId == id);

            if (stud == null) return null;

            return stud;

        }

        public async Task<LiveClass?> UpdateLiveClassAsync(int Id, LiveClass LiveClass)
        {
            var stu = await _context.LiveClass.FirstOrDefaultAsync(s => s.LiveClassId == Id);

            if (stu != null)
            {
                stu.ClassId = LiveClass.ClassId;
                stu.DivisionId = LiveClass.DivisionId;
                stu.Date = LiveClass.Date;
                stu.MeetingTime = LiveClass.MeetingTime;
                stu.MeetingLink = LiveClass.MeetingLink;
                stu.Description = LiveClass.Description;

                _context.LiveClass.Update(stu);
                await _context.SaveChangesAsync();
            }
            return stu;

        }
        public async Task<LiveClass> DeleteLiveClassAsync(int id)
        {
            var LiveClasss = await _context.LiveClass.FirstOrDefaultAsync(n => n.LiveClassId == id);
            if (LiveClasss != null)
            {
                _context.LiveClass.Remove(LiveClasss);
                await _context.SaveChangesAsync();
            }
            return LiveClasss;
        }

    }
}
