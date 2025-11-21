using SMSystem.Entity.Models;
using SMSystem.Services.Interfaces;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using SMSystem.Entity.DatabaseContext;
using SMSystem.Entity.ModelDTO.LiveClassTeacherDTO;
using SMSystem.Entity.Models.TransportationModels;

namespace SMSystem.Services.Repositories
{
    public class LiveClassTeacherRepository : LiveClassTeacherInterface
    {
        private readonly ApplicationDbContext _context;
        private readonly ClassInterface _cls;
        private readonly DivisionInterface _division;
        private readonly StudentInterface _students;


        // Constructor
        public LiveClassTeacherRepository(ApplicationDbContext context, ClassInterface cls, DivisionInterface division,StudentInterface students )
        {
            _context = context;
            _cls = cls;
            _division = division;
            _students = students;
            

        }

        public async Task<List<LiveClassTeacher>> GetAllAsync(string TeacherId)
        {
            return await _context.LiveClassTeacher
            .Where(lc => lc.TeacherId == TeacherId)
            .Include(lc => lc.Class)
            .Include(lc => lc.Division)
            .Include(lc => lc.LiveClassparticipants)
            .ToListAsync();
        }
        public async Task<List<LiveClassTeacher>> GetFilteredMeetingsAsync(string teacherId, int? classId, int? divisionId, int? academicYearId)
        {
            var query = _context.LiveClassTeacher
                .Include(lc => lc.Class)
                .Include(lc => lc.Division)
                .Include(lc => lc.Teacher)  // Include Teacher
                .Include(lc => lc.academicYear) // Include Academic Year
                .Include(lc => lc.LiveClassparticipants)
                .ThenInclude(lp => lp.Student) // Include Student details
                .AsQueryable();

            if (!string.IsNullOrEmpty(teacherId))
                query = query.Where(lc => lc.TeacherId == teacherId);

            if (classId.HasValue)
                query = query.Where(lc => lc.ClassId == classId);

            if (divisionId.HasValue)
                query = query.Where(lc => lc.DivisionId == divisionId);

            if (academicYearId.HasValue)
                query = query.Where(lc => lc.academicyearId == academicYearId);

            // Order by latest meeting date (descending)
            query = query.OrderByDescending(lc => lc.MeetingDate);

            return await query.ToListAsync();
        }


        public async Task<LiveClassTeacher?> GetLiveClassTeacherByIdAsync(int id)
        {
              var meet = await _context.LiveClassTeacher
                 .Include(et => et.Class).Include(et => et.Division).Include(et => et.Subject).Include(et => et.Teacher)

                 .Include(et => et.LiveClassparticipants)
                 .ThenInclude(ec => ec.Student)


                 .FirstOrDefaultAsync(et => et.LiveClassTeacherId == id);
            return meet;
        }

        public async Task<LiveClassTeacher> AddLiveClassTeacherAsync(CreateLiveClassTeacherDTO liveClassTeacher)
        {
         
            School? school = await _context.Schools.FindAsync(liveClassTeacher.schoolId);
            if (school == null) throw new KeyNotFoundException("School not found");
            AcademicYear? academicYear = await _context.AcademicYear.FindAsync(liveClassTeacher.academicyearId);
            if (academicYear == null)
            {
                throw new KeyNotFoundException("Academic year not found.");
            }
            //// Ensure MeetingDate is within the academic year
            //if (liveClassTeacher.MeetingDate < academicYear.StartDate || liveClassTeacher.MeetingDate > academicYear.EndDate)
            //{
            //    throw new KeyNotFoundException("Meeting date must be within the academic year.");
            //}

            // Check if the Meeting Link already exists in the system
            bool isMeetingLinkExists = await _context.LiveClassTeacher
                .AnyAsync(e => e.MeetingLink == liveClassTeacher.MeetingLink);

            if (isMeetingLinkExists)
            {
                throw new KeyNotFoundException("A meeting with the same link already exists. Please use a unique link.");
            }
            // Check if the teacher already has another meeting at the same time
            bool isTeacherBusy = await _context.LiveClassTeacher
                .AnyAsync(e => e.MeetTime == liveClassTeacher.MeetingsTime
                            && e.MeetingDate == liveClassTeacher.MeetingDate
                            && e.TeacherId == liveClassTeacher.TeacherId);

            if (isTeacherBusy)
            {
                throw new KeyNotFoundException("The teacher already has another meeting scheduled at the same time.");
            }
            bool isclassbusy = await _context.LiveClassTeacher.AnyAsync(e => e.MeetTime == liveClassTeacher.MeetingsTime && e.MeetingDate == liveClassTeacher.MeetingDate &&
            e.ClassId == liveClassTeacher.ClassId && e.DivisionId == liveClassTeacher.DivisionId);
            if (isclassbusy)
            {
                throw new KeyNotFoundException("The class has already another metting scheduled");
            }
            // Fetch existing meetings that match the same time, date, school, academic year, class, and division
            var existingMeetings = await _context.LiveClassTeacher
                .Where(e => e.MeetTime == liveClassTeacher.MeetingsTime
                         && e.MeetingDate == liveClassTeacher.MeetingDate
                         && e.schoolId == liveClassTeacher.schoolId
                         && e.academicyearId == liveClassTeacher.academicyearId
                         && e.ClassId == liveClassTeacher.ClassId
                         && e.DivisionId == liveClassTeacher.DivisionId)
                 // Include student participants
                .ToListAsync();

           
            var meet = new LiveClassTeacher
            {
                MeetingTitle = liveClassTeacher.MeetingTitle,
                MeetTime = liveClassTeacher.MeetingsTime,
                MeetingDate = liveClassTeacher.MeetingDate,
                schoolId = liveClassTeacher.schoolId,
                academicyearId = liveClassTeacher.academicyearId,
                ClassId = liveClassTeacher.ClassId,
                DivisionId = liveClassTeacher.DivisionId,
                MeetingLink = liveClassTeacher.MeetingLink,
                MeetingPassword = liveClassTeacher.MeetingPassword,
                MeetingPlatform = liveClassTeacher.MeetingPlatform,
                Description = liveClassTeacher.Description,
                
                TeacherId = liveClassTeacher.TeacherId,
                
              
            };

           
            await _context.LiveClassTeacher.AddAsync(meet);
            await _context.SaveChangesAsync();

            return meet;
        }

        public async Task<LiveClassTeacher?> UpdateLiveClassTeacherAsync(int id, CreateLiveClassTeacherDTO liveClassTeacher)
        {
            // Validate classId list
            

            // Retrieve the existing exam timetable
            var existingmeet = await _context.LiveClassTeacher
     .Include(e => e.LiveClassparticipants)
         .ThenInclude(ec => ec.Student) // Include Class navigation property

     .FirstOrDefaultAsync(et =>
         et.LiveClassTeacherId == id 
        
       );

            if (existingmeet == null)
            {
                throw new KeyNotFoundException($"Meetwith Id Not found.");
            }
            bool isMeetingLinkExists = await _context.LiveClassTeacher
        .AnyAsync(e => e.MeetingLink == liveClassTeacher.MeetingLink && e.LiveClassTeacherId != id);

            if (isMeetingLinkExists)
            {
                throw new KeyNotFoundException("A meeting with the same link already exists. Please use a unique link.");
            }

            // Check if the teacher already has another meeting at the same time
            bool isTeacherBusy = await _context.LiveClassTeacher
                .AnyAsync(e => e.MeetTime == liveClassTeacher.MeetingsTime
                            && e.MeetingDate == liveClassTeacher.MeetingDate
                            && e.TeacherId == liveClassTeacher.TeacherId
                            && e.LiveClassTeacherId != id);

            if (isTeacherBusy)
            {
                throw new KeyNotFoundException("The teacher already has another meeting scheduled at the same time.");
            }

            // Fetch existing meetings that match the same time, date, school, academic year, class, and division
            var existingMeetings = await _context.LiveClassTeacher
                .Where(e => e.MeetTime == liveClassTeacher.MeetingsTime
                         && e.MeetingDate == liveClassTeacher.MeetingDate
                         && e.schoolId == liveClassTeacher.schoolId
                         && e.academicyearId == liveClassTeacher.academicyearId
                         && e.ClassId == liveClassTeacher.ClassId
                         && e.DivisionId == liveClassTeacher.DivisionId
                         && e.LiveClassTeacherId != id) // Exclude the current meeting
               
                .ToListAsync();

           
            // Update exam timetable properties
            existingmeet.MeetingTitle = liveClassTeacher.MeetingTitle;
            existingmeet.MeetingDate = liveClassTeacher.MeetingDate;
            existingmeet.MeetTime = liveClassTeacher.MeetingsTime;
            existingmeet.MeetingPlatform = liveClassTeacher.MeetingPlatform;
            existingmeet.MeetingPassword = liveClassTeacher.MeetingPassword;
            existingmeet.ClassId = liveClassTeacher.ClassId;
            existingmeet.DivisionId = liveClassTeacher.DivisionId;
            
            existingmeet.Description = liveClassTeacher.Description;
            
            existingmeet.MeetingLink = liveClassTeacher.MeetingLink;

            // Save changes to the database
            _context.LiveClassTeacher.Update(existingmeet);
            await _context.SaveChangesAsync();

            return existingmeet;
        }

        public async Task<LiveClassTeacher> DeleteLiveClassTeacherAsync(int id)
        {
            var liveClassTeacher = await GetLiveClassTeacherByIdAsync(id);
            if (liveClassTeacher == null)
            {
                return null;
            }

            _context.Set<LiveClassTeacher>().Remove(liveClassTeacher);
            await _context.SaveChangesAsync();
            return liveClassTeacher;
        }
    }
}
